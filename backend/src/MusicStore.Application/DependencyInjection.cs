
using Microsoft.Extensions.DependencyInjection;
using MusicStore.Application.Interface.Auth.Services;
using MusicStore.Application.Interface.Categories.Services;
using MusicStore.Application.Interface.Courses.Services;
using MusicStore.Application.Interface.Products.Services.admin;
using MusicStore.Application.Interface.Users.Services;
using MusicStore.Application.Services;
using MusicStore.Application.Services.AuthServices;
using MusicStore.Application.Services.CategoryServices;
using MusicStore.Application.Services.Products.Admin;
using MusicStore.Application.Services.Users;

namespace MusicStore.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            // Course Services
            services.AddScoped<ICourseService, CourseService>();

            // Authentication Services
            services.AddScoped<IAuthServices, AuthService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IPasswordHasherService, PasswordHasherService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IUserService, UserServices>();
            // Product Services
            services.AddScoped<IAdminProductService, AdminProductService>();
            return services;
        }
    }
}
