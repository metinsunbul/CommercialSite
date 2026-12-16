using CommonLibrary.Interfaces;
using Domain.Entities.Orders;

namespace Application.Contracts.Persistence
{
    public interface IOrderRepository : IAsyncRepository<OrderEntity, Guid>
    {
        Task<IEnumerable<OrderEntity>> GetOrdersByUserName(string userName, CancellationToken cancellationToken = default);
    }
}