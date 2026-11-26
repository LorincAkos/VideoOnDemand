using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDatabase(
       this IServiceCollection services,
       IConfiguration configuration,
       IHostEnvironment environment)
        {
            // Database
            string relativeDbPath = configuration["Database:Path"]
                ?? throw new InvalidOperationException(
                    "Database path is not configured.");

            string dbPath = Path.GetFullPath(
                Path.Combine(
                    environment.ContentRootPath,
                    relativeDbPath));

            Directory.CreateDirectory(
                Path.GetDirectoryName(dbPath)!);

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            return services;
        }
    }
}
