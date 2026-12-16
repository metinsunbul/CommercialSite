using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Extensions
{
    public static class DatabaseInitializerHostExtensions
    {
        public static IHost MigrateAndSeedDatabase<TContext>(this IHost host,
                                                             Action<TContext, IServiceProvider> seeder,
                                                             int? retry = 0) where TContext : DbContext
        {
            int retryForAvailability = retry.Value;

            using (var scope = host.Services.CreateAsyncScope())
            {
                var services = scope.ServiceProvider;
                var logger = services.GetRequiredService<ILogger<TContext>>();
                var context = services.GetService<TContext>();

                //Once DBContext is obtained, it is time to migrate operations
                try
                {
                    //Connect to SqlServer, if it is not ready to establish a connection or its container has not yet started up and ready to accept request, We'll make a few attempts with retry circut breaker mechanism 
                    logger.LogInformation("Migrating to database associated with context {DbContextName}", typeof(TContext).Name);
                    //Handle the migration and call the seeder method
                    InvokeSeeder(seeder, context, services);
                    
                    logger.LogInformation("Migrated to database associated with context {DbContextName}", typeof(TContext).Name);
                }
                catch (SqlException ex)
                {
                    logger.LogError(ex, "An error occurred while migrating the database used on context {DbContextName}", typeof(TContext).Name);

                    //With using poly retry there is no need to manually apply retry pattern
                    if (retryForAvailability < 50)
                    {
                        retryForAvailability++;
                        Thread.Sleep(2000);
                        MigrateAndSeedDatabase<TContext>(host, seeder, retryForAvailability);
                    }
                }
            }
            return host;
        }

        private static void InvokeSeeder<TContext>(Action<TContext, IServiceProvider> seeder, 
                                                   TContext? context, 
                                                   IServiceProvider services) 
                                                   where TContext : DbContext
        {
            context.Database.Migrate();
            seeder(context, services);
        }
    }
}
