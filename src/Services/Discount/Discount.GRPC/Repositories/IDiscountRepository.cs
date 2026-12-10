using Discount.GRPC.Entities;

namespace Discount.GRPC.Repositories
{
    public interface IDiscountRepository
    {
        Task<ProductDiscount> GetDiscount(string productCode);
        Task<bool> CreateDiscount(ProductDiscount  productDiscount);
        Task<bool> UpdateDiscount(ProductDiscount productDiscount);
        Task<bool> DeleteDiscount(string productCode);


    }
}
