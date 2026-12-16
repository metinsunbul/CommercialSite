//using Application.Contracts.Persistence;
//using AutoMapper;
//using CommonLibrary.Exceptions;
//using Domain.Entities.Orders;
//using MediatR;
//using Microsoft.Extensions.Logging;

//namespace Application.Features.Commands.Orders.UpdateOrder
//{
//    public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand>
//    {
//        private readonly IOrderRepository _orderRepository;
//        private readonly IMapper _mapper;
//        private readonly ILogger<UpdateOrderCommandHandler> _logger;

//        public UpdateOrderCommandHandler(IOrderRepository orderRepository, IMapper mapper, ILogger<UpdateOrderCommandHandler> logger)
//        {
//            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
//            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
//            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//        }

//        public async Task Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
//        {
//            //Get the order with the given id 
//            var orderToUpdate = await _orderRepository.GetByIdAsync(request.Id, cancellationToken); 
//            if (orderToUpdate == null)
//            {
//                _logger.LogError("Order does not exist on db.");
//                //TODO --when come to cross-cutting concern topic
//                //throw new NotFoundException(nameof(orderToUpdate), request.Id);

//                //throw new KeyNotFoundException($"Order ({request.Id}) was not found."); // İleride NotFoundException ile değiştirilebilir
//                throw new NotFoundException(nameof(OrderEntity), request.Id);
//            }

//            //Map the request obj to OrderEntity
//            //_mapper.Map(request, orderToUpdate, typeof(UpdateOrderCommand), typeof(OrderEntity));
//            _mapper.Map(request, orderToUpdate);

//            //update order with the given request Id
//            await _orderRepository.UpdateAsync(orderToUpdate, cancellationToken);

//            //• Structured Logging(Yapısal Loglama): Log mesajlarında string interpolation($"...") yerine mesaj şablonu("Order {OrderId}...") kullanmak, Serilog veya Seq gibi loglama araçlarında arama ve filtreleme yapmayı çok kolaylaştırır.
//            //_logger.LogInformation($"Order {orderToUpdate.Id} is successfully update.");
//            _logger.LogInformation("Order {OrderId} is successfully update.", orderToUpdate.Id);

//        }


//    }
//}

using AutoMapper;
using CommonLibrary.Exceptions;
using CommonLibrary.Interfaces;
using Domain.Entities.Orders;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Commands.Orders.UpdateOrder
{
    public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateOrderCommandHandler> _logger;

        public UpdateOrderCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<UpdateOrderCommandHandler> logger)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        //public async Task Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
        //{
        //    var orderToUpdate = await _unitOfWork.Orders.GetByIdAsync(request.Id, cancellationToken);
        //    if (orderToUpdate == null)
        //    {
        //        _logger.LogError("Order {OrderId} does not exist on db.", request.Id);
        //        throw new NotFoundException(nameof(OrderEntity), request.Id);
        //    }

        //    _mapper.Map(request, orderToUpdate);

        //    await _unitOfWork.Orders.UpdateAsync(orderToUpdate, cancellationToken);
        //    await _unitOfWork.SaveChangesAsync(cancellationToken);

        //    _logger.LogInformation("Order {OrderId} is successfully updated.", orderToUpdate.Id);
        //}
        public async Task Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
        {
            var orderRepository = _unitOfWork.Repository<OrderEntity, Guid>();

            var orderToUpdate = await orderRepository.GetByIdAsync(request.Id, cancellationToken);
            if (orderToUpdate == null)
            {
                _logger.LogError("Order {OrderId} does not exist on db.", request.Id);
                throw new NotFoundException(nameof(OrderEntity), request.Id);
            }

            _mapper.Map(request, orderToUpdate);

            await orderRepository.UpdateAsync(orderToUpdate, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Order {OrderId} is successfully updated.", orderToUpdate.Id);
        }
    }
}
