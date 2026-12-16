//using Application.Contracts.Persistence;
//using Application.Features.Commands.Orders.RemoveOrder;
//using CommonLibrary.Exceptions;
//using Domain.Entities.Orders;
//using MediatR;
//using Microsoft.Extensions.Logging;

//public class RemoveOrderCommandHandler : IRequestHandler<RemoveOrderCommand>
//{
//    private readonly IOrderRepository _orderRepository;
//    private readonly ILogger<RemoveOrderCommandHandler> _logger;

//    public RemoveOrderCommandHandler(
//        IOrderRepository orderRepository,
//        ILogger<RemoveOrderCommandHandler> logger)
//    {
//        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
//        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//    }

//    public async Task Handle(RemoveOrderCommand request, CancellationToken cancellationToken)
//    {
//        var orderToRemove = await _orderRepository.GetByIdAsync(request.Id, cancellationToken);

//        if (orderToRemove is null)
//        {
//            _logger.LogWarning("Order with ID {OrderId} does not exist in the database.", request.Id);
//            //throw new KeyNotFoundException($"Order with ID {request.Id} was not found.");
//            throw new NotFoundException(nameof(OrderEntity), request.Id);
//        }

//        await _orderRepository.DeleteAsync(orderToRemove, cancellationToken);

//        _logger.LogInformation("Order {OrderId} is successfully removed.", orderToRemove.Id);
//    }
//}

using CommonLibrary.Exceptions;
using CommonLibrary.Interfaces;
using Domain.Entities.Orders;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Commands.Orders.RemoveOrder
{
    public class RemoveOrderCommandHandler : IRequestHandler<RemoveOrderCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RemoveOrderCommandHandler> _logger;

        public RemoveOrderCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<RemoveOrderCommandHandler> logger)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task Handle(RemoveOrderCommand request, CancellationToken cancellationToken)
        {
            var orderRepository = _unitOfWork.Repository<OrderEntity, Guid>();

            var orderToRemove = await orderRepository.GetByIdAsync(request.Id, cancellationToken);

            if (orderToRemove is null)
            {
                _logger.LogWarning("Order with ID {OrderId} does not exist in the database.", request.Id);
                throw new NotFoundException(nameof(OrderEntity), request.Id);
            }

            await orderRepository.DeleteAsync(orderToRemove, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Order {OrderId} is successfully removed.", orderToRemove.Id);
        }
    }
}