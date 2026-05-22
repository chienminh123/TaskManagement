using Microsoft.EntityFrameworkCore;
using TaskManagement.Data;
using TaskManagement.Repositoties;

namespace TaskManagement.Extensions
{
    public static class DatabaseExtension
    {
        public static IServiceCollection AddPostgresInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddScoped<ITaskRepository, TaskRepository>();

            return services;
        }
    }
}
