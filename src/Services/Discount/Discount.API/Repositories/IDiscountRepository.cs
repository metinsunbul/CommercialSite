using Discount.API.Entities;

namespace Discount.API.Repositories
{
    public interface IDiscountRepository
    {
        Task<ProductDiscount> GetDiscount(string productCode);
        Task<bool> CreateDiscount(ProductDiscount  productDiscount);
        Task<bool> UpdateDiscount(ProductDiscount productDiscount);
        Task<bool> DeleteDiscount(string productCode);


    }
}
