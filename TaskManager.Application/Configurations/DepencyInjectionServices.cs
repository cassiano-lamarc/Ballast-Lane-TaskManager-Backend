using Microsoft.Extensions.DependencyInjection;
using TaskManager.Application.Services;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Domain.Configurations
{
    public static class DepencyInjectionServices
    {
        public static IServiceCollection AddApplications(this IServiceCollection services)
        {
            services.AddSingleton<IAuthService, AuthService>();
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<ITaskService, TaskService>();

            return services;
        }
    }
}
