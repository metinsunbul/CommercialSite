using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence
{
    public static class HostExtensions
    {
        public static async Task MigrateAndSeedDatabaseAsync(this IHost host)
        {
            using var scope = host.Services.CreateScope();
            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILogger<ApplicationContextSeed>>();

            try
            {
                var context = services.GetRequiredService<ApplicationDbContext>();

                // 1. Bekleyen migration varsa veritabanına uygular (veritabanı yoksa oluşturur)
                await context.Database.MigrateAsync();

                // 2. Başlangıç verilerini ekler
                await ApplicationContextSeed.SeedAsync(context, logger);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while migrating or seeding the database.");
                throw; // Veritabanı hazır değilse uygulamanın hatalı ayakta kalmasını engeller
            }
        }
    }
}
