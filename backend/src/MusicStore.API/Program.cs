
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using MusicStore.Application;
using MusicStore.Application.Exrensions;
using MusicStore.Application.Interface.Users.Repository;
using MusicStore.Application.Setting;
using MusicStore.Infrastructure;
using MusicStore.Infrastructure.Persistence;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("MusicStorePolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Dependency Injection
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);



builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings"));


var jwtSettings = builder.Configuration
    .GetSection("JwtSettings")
    .Get<JwtSettings>()!;

// JWT Settings
var jwtSecretKey = jwtSettings.SecretKey;
var jwtIssuer = jwtSettings.Issuer;
var jwtAudience = jwtSettings.Audience;

if (string.IsNullOrWhiteSpace(jwtSecretKey))
    throw new InvalidOperationException("JWT SecretKey is not configured.");

if (string.IsNullOrWhiteSpace(jwtIssuer))
    throw new InvalidOperationException("JWT Issuer is not configured.");

if (string.IsNullOrWhiteSpace(jwtAudience))
    throw new InvalidOperationException("JWT Audience is not configured.");

var keyBytes = Convert.FromBase64String(jwtSecretKey);
var securityKey = new SymmetricSecurityKey(keyBytes);

// Authentication
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.UseSecurityTokenValidators = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = securityKey,

            ValidAlgorithms = new[]
            {
                SecurityAlgorithms.HmacSha256
            },

            ClockSkew = TimeSpan.Zero
        };

        // دریافت JWT از HttpOnly Cookie
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                context.Request.Cookies.TryGetValue("accessToken", out var token);

                if (!string.IsNullOrWhiteSpace(token))
                {
                    context.Token = token;
                }

                return Task.CompletedTask;
            },

            OnAuthenticationFailed = context =>
            {
                Console.WriteLine(
                    $"JWT Error: {context.Exception.GetType().Name}: {context.Exception.Message}"
                );

                return Task.CompletedTask;
            },

            // بررسی اعتبار کاربر پس از اعتبارسنجی JWT
            OnTokenValidated = async context =>
            {
                var userId = context.Principal?
                    .FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(userId))
                {
                    context.Fail("User ID is missing.");
                    return;
                }


                var userRepository = context.HttpContext.RequestServices
                    .GetRequiredService<IUserRepository>();

                var user = await userRepository.GetByIdAsync(userId);

                if (user == null)
                {
                    context.Fail("User does not exist.");
                    return;
                }

                if (!user.IsActive)
                {
                    context.Fail("User account is inactive.");
                    return;
                }

                var tokenRole = context.Principal?.FindFirstValue(ClaimTypes.Role);

                if (tokenRole != user.Role.ToString())
                {
                    context.Fail("User role has changed. Please login again.");
                    return;
                }
            }
        };
    });

// Controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Problem Details
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        var exception = context.HttpContext.Features
            .Get<IExceptionHandlerFeature>()?.Error;

        if (exception is UnauthorizedAccessException)
        {
            context.ProblemDetails.Title = "Unauthorized";
            context.ProblemDetails.Detail = exception.Message;
        }
        else if (exception is ForbiddenException)
        {
            context.ProblemDetails.Title = "Forbidden";
            context.ProblemDetails.Detail = exception.Message;
        }
        else if (exception is NotFoundException)
        {
            context.ProblemDetails.Title = "Not Found";
            context.ProblemDetails.Detail = exception.Message;
        }
        else if (exception is ConflictException)
        {
            context.ProblemDetails.Title = "Conflict";
            context.ProblemDetails.Detail = exception.Message;
        }
        else if (exception is InvalidObjectIdException)
        {
            context.ProblemDetails.Title = "Bad Request";
            context.ProblemDetails.Detail = exception.Message;
        }
        else if (exception is ArgumentException)
        {
            context.ProblemDetails.Title = "Bad Request";
            context.ProblemDetails.Detail = exception.Message;
        }
    };
});

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var mongoDbContext = scope.ServiceProvider
        .GetRequiredService<MongoDbContext>();

    await mongoDbContext.EnsureIndexesAsync();
}

// Exception Handler
app.UseExceptionHandler(new ExceptionHandlerOptions
{
    StatusCodeSelector = ex =>
        ex is UnauthorizedAccessException
            ? StatusCodes.Status401Unauthorized
        : ex is ForbiddenException
            ? StatusCodes.Status403Forbidden
        : ex is NotFoundException
            ? StatusCodes.Status404NotFound
        : ex is ConflictException
            ? StatusCodes.Status409Conflict
        : ex is InvalidObjectIdException
            ? StatusCodes.Status400BadRequest
        : ex is ArgumentException
            ? StatusCodes.Status400BadRequest
        : StatusCodes.Status500InternalServerError
});

// MongoDB Connection Check
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var mongoContext = scope.ServiceProvider
        .GetRequiredService<MongoDbContext>();

    var isConnected = await mongoContext.PingAsync();

    Console.WriteLine(
        $"MongoDB Connection: {(isConnected ? "Connected" : "Failed")}");
}

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware
app.UseHttpsRedirection();

app.UseRouting();

// ترتیب صحیح Middlewareها
app.UseCors("MusicStorePolicy");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
