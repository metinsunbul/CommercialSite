using Application.Contracts.Persistence;
using Domain.Entities.Orders;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class OrderRepository : RepositoryBase<OrderEntity, Guid>, IOrderRepository
    {
        public OrderRepository(ApplicationDbContext dbContext) : base(dbContext) 
        {            
        }

        /*Dikkat Edilmesi Gereken Nokta (OrderRepository.cs)
        Eğer bu yapıya geçerseniz ve request.UserName boş/null geldiğinde yine tüm siparişlerin dönmesini istiyorsanız, OrderRepository içindeki GetOrdersByUserName metodunu da dinamik filtreleyecek şekilde güncellemelisiniz:*/
        //async Task<IEnumerable<OrderEntity>> IOrderRepository.GetOrdersByUserName(string userName, CancellationToken cancellationToken)
        //{
        //    var orders = await ((ApplicationDbContext)_dbContext).Orders
        //        .Where(o => o.UserName == userName)
        //        .ToListAsync(cancellationToken);

        //    return orders;
        //}
        public async Task<IEnumerable<OrderEntity>> GetOrdersByUserName(string? userName, CancellationToken cancellationToken = default)
        {
            var query = ((ApplicationDbContext)_dbContext).Orders.AsNoTracking();

            //request.UserName boş/null geldiğinde yine tüm siparişlerin dönmesini istiyorsanız, OrderRepository içindeki GetOrdersByUserName metodunu da dinamik filtreleyecek şekilde güncellemelisiniz
            if (!string.IsNullOrWhiteSpace(userName))
            {
                query = query.Where(o => o.UserName == userName);
            }

            return await query
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync(cancellationToken);
        }
    }
}
