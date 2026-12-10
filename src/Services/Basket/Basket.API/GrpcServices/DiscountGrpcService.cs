using Discount.GRPC.Protos;

namespace Basket.API.GrpcServices
{
    public class DiscountGrpcService 
    {
        private readonly DiscountProtoService.DiscountProtoServiceClient _discountProtoClient;

        public DiscountGrpcService(DiscountProtoService.DiscountProtoServiceClient client)
        {
            _discountProtoClient = client ?? throw new ArgumentNullException(nameof(client));
        }

        public async Task<ProductdiscountModel> GetDiscount(string productName)
        {
            var discountRequest = new GetDiscountRequest { ProductName = productName };

            return await _discountProtoClient.GetDiscountAsync(discountRequest);
        }
    }
}
