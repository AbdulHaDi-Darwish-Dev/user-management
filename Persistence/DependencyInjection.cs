using Persistence.UnitOfWork;
using Persistence.Repositories;
using Application.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using BuildingBlocks.Logging.Abstractions;
using BuildingBlocks.Auditing.Interceptors;
using Microsoft.Extensions.DependencyInjection;

namespace Persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration config)
        {
            var connectionString = config.GetConnectionString("DefaultConnection");

            services.AddDbContext<AppDbContext>((serviceProvider, options) =>
            {
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                });

                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);

                // 1. جلب IRequestContext من حاوية الخدمات
                var requestContext = serviceProvider.GetRequiredService<IRequestContext>();

                // 2. إضافة الـ Interceptor وتمرير الاعتمادية إليه
                options.AddInterceptors(new AuditableInterceptor(requestContext));
            });

            services.AddScoped<IUserRepository, EfUserRepository>();
            services.AddScoped<IRoleRepository, EfRoleRepository>();
            services.AddScoped<IPermissionRepository, EfPermissionRepository>();
            services.AddScoped<IRefreshTokenRepository, EfRefreshTokenRepository>();
            services.AddScoped<IRolePermissionsRepository, EfRolePermissionsRepository>();

            services.AddScoped<IUnitOfWork, EfUnitOfWork>();

            return services;
        }
    }
}