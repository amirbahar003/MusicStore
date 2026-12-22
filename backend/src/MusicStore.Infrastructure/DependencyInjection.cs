
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using MusicStore.Application.Interface.Auth.Repositories;
using MusicStore.Application.Interface.Auth.Services;
using MusicStore.Application.Interface.Categories.Repositories;
using MusicStore.Application.Interface.Courses.Repositories;
using MusicStore.Application.Interface.Courses.Repositories.Lessons;
using MusicStore.Application.Interface.Courses.Repositories.Sections;
using MusicStore.Application.Interface.Courses.Repositories.Stages;
using MusicStore.Application.Interface.File;
using MusicStore.Application.Interface.Products.Repositories;
using MusicStore.Application.Interface.Users.Repository;
using MusicStore.Infrastructure.Persistence;
using MusicStore.Infrastructure.Persistence.Repositories;
using MusicStore.Infrastructure.Persistence.Repositories.Courses;
using MusicStore.Infrastructure.Persistence.Repositories.Products;
using MusicStore.Infrastructure.Services;
using MusicStore.Infrastructure.Services.File;

namespace MusicStore.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // MongoDB Settings
            services.Configure<MongoDbSetting>(
                configuration.GetSection("MongoDbSettings"));

            services.AddSingleton<MongoDbContext>(serviceProvider =>
            {
                var settings = serviceProvider
                    .GetRequiredService<IOptions<MongoDbSetting>>()
                    .Value;

                return new MongoDbContext(settings);
            });

            // Repositories
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<IOtpRepository, OtpRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            // SMS Service
            services.AddScoped<ISmsService, FakeSmsService>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IFileStorageService, GridFsFileStorageService>();
            services.AddScoped<ICourseStageRepository, CourseStageRepository>();
            services.AddScoped<ICourseSectionRepository, CourseSectionRepository>();
            services.AddScoped<ICourseLessonRepository, CourseLessonRepository>();

            return services;
        }
    }
}
