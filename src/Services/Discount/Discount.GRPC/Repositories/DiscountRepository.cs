using Dapper;
using Discount.GRPC.Entities;
using Microsoft.AspNetCore.Identity;
using Npgsql;

namespace Discount.GRPC.Repositories
{
    public class DiscountRepository : IDiscountRepository
    {
        private readonly IConfiguration _configuration;

        public DiscountRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        public async Task<bool> CreateDiscount(ProductDiscount productDiscount)
        {
            using var connection = new NpgsqlConnection
                (_configuration.GetValue<string>("DatabaseSettings:ConnectionString"));

            var inserted =
                await connection.ExecuteAsync
                    ("INSERT INTO public.productdiscount(productname, description, amount) VALUES (@productname, @description, @ammount);",
                        new { productname = productDiscount.ProductName, description = productDiscount.Description, ammount = productDiscount.Amount});

            if (inserted == 0)
                return false;
            return true;
        }

        public async Task<bool> DeleteDiscount(string productCode)
        {
            using var connection = new NpgsqlConnection
                (_configuration.GetValue<string>("DatabaseSettings:ConnectionString"));

            var deleted = await connection.ExecuteAsync("DELETE FROM public.productdiscount WHERE productname = @productname",
                new { productname = productCode});
            
            if (deleted == 0) 
                return false;
            return true;
        }

        public async Task<ProductDiscount> GetDiscount(string productCode)
        {
            using var connection = new NpgsqlConnection
                (_configuration.GetValue<string>("DatabaseSettings:ConnectionString"));

            var productDiscount = await connection.QueryFirstOrDefaultAsync<ProductDiscount>
                ("select * from ProductDiscount where ProductName=@ProductCode", new { ProductCode = productCode});

            if (productDiscount == null)
            {
                return new ProductDiscount
                { ProductName="No Discount", Amount=0 , Description="No Discount applied"};
            }
            return productDiscount;
        }

        public async Task<bool> UpdateDiscount(ProductDiscount productDiscount)
        {
            using var connection = new NpgsqlConnection
                (_configuration.GetValue<string>("DatabaseSettings:ConnectionString"));

            var affected = await connection.ExecuteAsync
                ("UPDATE public.productdiscount SET productname=@productname, description=@description, amount=@amount WHERE Id = @id;",
                    new { productName = productDiscount.ProductName, description  = productDiscount.Description, amount = productDiscount.Amount, id = productDiscount.Id});
            
            if (affected == 0) 
                return false;

            return true;
        }
    }
}
