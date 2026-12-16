using Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence
{
    public class ApplicationContextSeed
    {
        public static async Task SeedAsync(
            ApplicationDbContext context,
            ILogger<ApplicationContextSeed> logger,
            CancellationToken cancellationToken = default)
        {
            if (!await context.Orders.AnyAsync(cancellationToken))
            {
                await context.Orders.AddRangeAsync(GetPreconfiguredOrders(), cancellationToken);
                await context.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Seed database associated with context {DbContextName}", typeof(ApplicationDbContext).Name);
            }
        }

        private static IEnumerable<OrderEntity> GetPreconfiguredOrders()
        {
            return new List<OrderEntity>
            {
                new OrderEntity
                {
                    UserName = "metin",
                    FirstName = "Metin",
                    LastName = "Sunbul",
                    EmailAddress = "metinsunbul@gmail.com",
                    AddressLine = "Çekmece",
                    Country = "Turkiye",
                    //State = "Istanbul",
                    //ZipCode = "34000",
                    TotalPrice = 350,


                    CardName = "Test User", 
                    CardNumber = "1234567890123456", 
                    Expiration = "12/28"
                }
            };
        }
    }
}

/*Tek tek hata almamak için ApplicationContextSeed.cs dosyasındaki örnek OrderEntity nesnesine kalan tüm alanları ekleyin:
• State = "Istanbul" (veya "Turkey")
• Country = "Turkey"
• ZipCode = "34000"
• AddressLine = "Test Mahallesi"
• FirstName = "Test", LastName = "User", EmailAddress = "test@test.com"
Eğer bu alanların boş bırakılabilmesini istiyorsanız, OrderEntity.cs dosyasındaki ilgili string özelliklerini 
-- string? yapıp 
-- yeni bir migration (Add-Migration UpdateNullableFields) 
oluşturun.

 Not namespace Domain.Entities.Orders deki OrderEntity de 
public string? ZipCode { get; set; }
public string? ZipCode { get; set; }
public string? CVV { get; set; }

fieldlere ? eklenerek nullable olmasına izin verildi. TODO: zorunlu olmasını istersen fieldeki ? kaldır ve
Package Manager Console da  Add-Migration UpdateNullableFields çalıştır
yeni bir migration (Add-Migration UpdateNullableFields) oluşturun.
*/