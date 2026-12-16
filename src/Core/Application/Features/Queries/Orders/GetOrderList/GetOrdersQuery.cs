

//using MediatR;

//namespace Application.Features.Queries.Orders.GetOrderList;

//public record GetOrdersQuery(string UserName) : IRequest<List<OrderVm>>;


using MediatR;

namespace Application.Features.Queries.Orders.GetOrderList
{
    // TResponse olarak dönecek DTO/ViewModel listesini belirtmelisiniz
    public class GetOrdersQuery : IRequest<List<OrderVm>>
    {
        public string UserName { get; init; }

        public GetOrdersQuery(string userName)
        {
            UserName = userName ?? throw new ArgumentNullException(nameof(userName));
        }
    }
}

