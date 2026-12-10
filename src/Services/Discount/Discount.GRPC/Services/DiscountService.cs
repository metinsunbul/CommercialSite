using AutoMapper;
using Discount.GRPC.Entities;
using Discount.GRPC.Protos;
using Discount.GRPC.Repositories;
using Grpc.Core;
using System.Reflection.Metadata.Ecma335;

namespace Discount.GRPC.Services
{
    public class DiscountService : DiscountProtoService.DiscountProtoServiceBase
    {
        private readonly IDiscountRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<DiscountService> _logger;

        public DiscountService(IDiscountRepository repository, IMapper mapper, ILogger<DiscountService> logger)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }


        public override async Task<ProductdiscountModel> GetDiscount(GetDiscountRequest request, ServerCallContext context)
        {
            var productDiscount = await _repository.GetDiscount(request.ProductName);
            if (productDiscount == null) 
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"Discount with ProductName={request.ProductName} is not found."));
            }

            _logger.LogInformation("Discount is retrieved for ProductName: {productName}, Amount: {amount}", productDiscount.ProductName, productDiscount.Amount);

            var productdiscountModel = _mapper.Map<ProductdiscountModel>(productDiscount);

            return productdiscountModel;
        }

        public override async Task<ProductdiscountModel> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
        {
            var productdiscount = _mapper.Map<ProductDiscount>(request.Productdiscount);
            await _repository.CreateDiscount(productdiscount);
            _logger.LogInformation("Discount is successfully created. ProductName: {ProductName}", productdiscount.ProductName);

            var productDiscountModel = _mapper.Map<ProductdiscountModel>(productdiscount);
            return productDiscountModel;
        }

        public override async Task<ProductdiscountModel> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
        {
            var productDiscount = _mapper.Map<ProductDiscount>(request.Productdiscount);

            await _repository.UpdateDiscount(productDiscount);
            _logger.LogInformation("Discount is successfully updated. ProductName: {ProductName}", productDiscount?.ProductName);

            var productDiscountModel = _mapper.Map<ProductdiscountModel>(productDiscount);
            return productDiscountModel;
        }

        public override async Task<DeletediscountResponse> DeleteDiscount(DeleteDiscountRequest request, ServerCallContext context)
        {
            var deleted = await _repository.DeleteDiscount(request.ProductName);
            var response = new DeletediscountResponse
            {
                Success = deleted
            };
            return response;
        }

    }
}
