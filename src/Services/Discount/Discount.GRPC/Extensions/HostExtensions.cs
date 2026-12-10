using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Discount.GRPC.Extensions
{
    public static class HostExtensions
    {
        public static IHost MigratePostgreDatabase<TContext>(this IHost host, int? retry = 0)
        {
            int retryForAvailability = retry.Value;
            using (var scope = host.Services.CreateScope())
            {
                var service = scope.ServiceProvider;
                var configuration = service.GetRequiredService<IConfiguration>();
                var logger  = service.GetRequiredService<ILogger<TContext>>();
                try
                {
                    logger.LogInformation("Migration postgresql database.");
                    using var connection = new NpgsqlConnection
                        (configuration.GetValue<string>("DatabaseSettings:ConnectionString"));
                    connection.Open();

                    using var command = new NpgsqlCommand
                    {
                        Connection = connection
                    };

                    command.CommandText = "drop table if exists productdiscount";
                    command.ExecuteNonQuery();

                    command.CommandText = @"Create Table Productdiscount(Id serial primary key,
                                                                 ProductName varchar(24) not null,
                                                                 Description text,
                                                                 Amount int)";
                    command.ExecuteNonQuery();


                    command.CommandText = "insert into productdiscount(ProductName, Description, Amount) Values('Hp', '', 200);";
                    command.ExecuteNonQuery();
                    command.CommandText = "insert into productdiscount(ProductName, Description, Amount) Values('IOT', '', 100);";
                    command.ExecuteNonQuery();




                }
                catch (NpgsqlException ex)
                {
                    logger.LogError(ex, "An Error occured while migrating the product discount postgre sql database!");

                    if (retryForAvailability < 50)
                    {
                        retryForAvailability++;
                        System.Threading.Thread.Sleep(2000);
                        MigratePostgreDatabase<TContext>(host, retryForAvailability);   
                    }
                }
            }
            return host;
        }
    }
}
