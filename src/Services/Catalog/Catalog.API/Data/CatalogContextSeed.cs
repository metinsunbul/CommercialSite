using Catalog.API.Entities;
using MongoDB.Driver;

namespace Catalog.API.Data
{
    public class CatalogContextSeed
    {
        public static void SeedData(IMongoCollection<Product> productCollection)
        {
            bool existProduct = productCollection.Find(p=> true).Any();
            if (!existProduct)
            {
                productCollection.InsertManyAsync(GetPreconfiguredProducts());
            }
        }

        private static IEnumerable<Product> GetPreconfiguredProducts()
        {
            return new List<Product>()
            {
                new Product()
                {
                    Id = "100000000000000000001234",
                    Name = "Hp",
                    Summary = "It is well known brand so don't wait and buy it",
                    Description = "It is well known brand so don't wait and buy it",
                    ImageFile = "hp.jpeg",
                    Price = 600M,
                    Category = "Computer"

                },
                new Product()
                {
                    Id = "100000000000000000002345",
                    Name = "iphone-20",
                    Summary = "with new feature it is fast and safe. You can buy it.",
                    Description = "with new feature it is fast and safe. You can buy it.",
                    ImageFile = "phone.jpeg",
                    Price = 400M,
                    Category = "Smart Phone"
                },
                new Product()
                {
                    Id = "100000000000000000003456",
                    Name = "Dell Monitor",
                    Summary = "Absolutely suggestable",
                    Description = "Absolutely suggestable",
                    ImageFile = "monitor.jpeg",
                    Price = 300M,
                    Category = "IOT"
                },
                 new Product()
                {
                    Id = "100000000000000000003457",
                    Name = "Excalibur Monitor",
                    Summary = "Absolutely suggestable",
                    Description = "Absolutely suggestable",
                    ImageFile = "monitor2.jpeg",
                    Price = 500M,
                    Category = "IOT"
                }

            };
        }
    }
}
