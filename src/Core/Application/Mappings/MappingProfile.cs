using Application.Features.Commands.Orders.CheckoutOrder;
using Application.Features.Commands.Orders.UpdateOrder;
using Application.Features.Queries.Orders.GetOrderList;
using AutoMapper;
using Domain.Entities.Orders;

namespace Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<OrderEntity, OrderVm>().ReverseMap();
            CreateMap<OrderEntity, CheckoutOrderCommand>().ReverseMap();
            CreateMap<OrderEntity, UpdateOrderCommand>().ReverseMap();

        }
    }
}
