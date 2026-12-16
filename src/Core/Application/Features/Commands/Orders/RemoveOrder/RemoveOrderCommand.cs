using MediatR;

namespace Application.Features.Commands.Orders.RemoveOrder
{
    public class RemoveOrderCommand : IRequest
    {
        public Guid Id { get; set; }
    }
}
