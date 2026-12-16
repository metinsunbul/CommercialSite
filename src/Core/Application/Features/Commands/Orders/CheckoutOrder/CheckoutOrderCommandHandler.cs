//using Application.Contracts.Persistence;
//using AutoMapper;
//using CommonLibrary.Interfaces;
//using Domain.Entities.Orders;
//using MediatR;
//using Microsoft.Extensions.Logging;

//namespace Application.Features.Commands.Orders.CheckoutOrder;

//public class CheckoutOrderCommandHandler : IRequestHandler<CheckoutOrderCommand, Guid>
//{

//    private readonly IOrderRepository _orderRepository;
//    private readonly IMapper _mapper;
//    private readonly IEmailNotificationService _emailNotificationService;
//    private readonly ILogger<CheckoutOrderCommandHandler> _logger;

//    public CheckoutOrderCommandHandler(IOrderRepository orderRepository, IMapper mapper, IEmailNotificationService emailNotificationService, ILogger<CheckoutOrderCommandHandler> logger)
//    {
//        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
//        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
//        _emailNotificationService = emailNotificationService ?? throw new ArgumentNullException(nameof(emailNotificationService));
//        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//    }

//    public async Task<Guid> Handle(CheckoutOrderCommand request, CancellationToken cancellationToken)
//    {
//        var orderEntity = _mapper.Map<OrderEntity>(request);
//        var newOrder = await _orderRepository.AddAsync(orderEntity, cancellationToken);

//        _logger.LogInformation("Order {OrderId} is successfully created.", newOrder.Id);

//        await _emailNotificationService.SendEmailSafeAsync(
//            to: newOrder.EmailAddress,
//            subject: $"Order Confirmation - #{newOrder.Id}",
//            body: $"Hello {newOrder.FirstName} {newOrder.LastName}, your order totaling {newOrder.TotalPrice:N2} has been created successfully.",
//            cancellationToken: cancellationToken);

//        return newOrder.Id;
//    }
//}

using AutoMapper;
using CommonLibrary.Interfaces;
using CommonLibrary.Models;
using Domain.Entities.Orders;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Commands.Orders.CheckoutOrder;

public class CheckoutOrderCommandHandler : IRequestHandler<CheckoutOrderCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IEmailNotificationService _emailNotificationService;
    private readonly ILogger<CheckoutOrderCommandHandler> _logger;

    public CheckoutOrderCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IEmailNotificationService emailNotificationService,
        ILogger<CheckoutOrderCommandHandler> logger)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _emailNotificationService = emailNotificationService ?? throw new ArgumentNullException(nameof(emailNotificationService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Guid> Handle(CheckoutOrderCommand request, CancellationToken cancellationToken)
    {
        var orderRepository = _unitOfWork.Repository<OrderEntity, Guid>();

        var orderEntity = _mapper.Map<OrderEntity>(request);
        var newOrder = await orderRepository.AddAsync(orderEntity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Order {OrderId} is successfully created.", newOrder.Id);

        Email email = new Email() 
        { 
            To = newOrder.EmailAddress,
            Subject = $"Order Confirmation - #{newOrder.Id}",
            Body =  $"Hello {newOrder.FirstName} {newOrder.LastName}, your order totaling {newOrder.TotalPrice:N2} has been created successfully."
        };

        await _emailNotificationService.SendEmailSafeAsync(
            email,
            cancellationToken: cancellationToken);

        return newOrder.Id;
    }
}



//using Application.Contracts.Persistence;
//using AutoMapper;
//using CommonLibrary.Interfaces;
//using CommonLibrary.Models;
//using Domain.Entities.Orders;
//using MediatR;
//using Microsoft.Extensions.Logging;

//namespace Application.Features.Commands.Orders.CheckoutOrder;

//public class CheckoutOrderCommandHandler : IRequestHandler<CheckoutOrderCommand, Guid>
//{
//    private readonly IOrderRepository _orderRepository;
//    private readonly IMapper _mapper;
//    private readonly IEmailService _emailService;
//    private readonly ILogger<CheckoutOrderCommandHandler> _logger;

//    public CheckoutOrderCommandHandler(IOrderRepository orderRepository, IMapper mapper, IEmailService emailService, ILogger<CheckoutOrderCommandHandler> logger)
//    {
//        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
//        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
//        _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
//        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//    }

//    public async Task<Guid> Handle(CheckoutOrderCommand request, CancellationToken cancellationToken)
//    {
//        var orderEntity = _mapper.Map<OrderEntity>(request);
//        var newOrder = await _orderRepository.AddAsync(orderEntity, cancellationToken);

//        _logger.LogInformation("Order {OrderId} is successfully created.", newOrder.Id);

//        await SendMailAsync(newOrder, cancellationToken);

//        return newOrder.Id;
//    }

//    private async Task SendMailAsync(OrderEntity order, CancellationToken cancellationToken)
//    {
//        var email = new Email
//        {
//            To = order.EmailAddress,
//            Subject = $"Order Confirmation - #{order.Id}",
//            Body = $"Hello {order.FirstName} {order.LastName}, your order totaling {order.TotalPrice:N2} has been created successfully."
//        };

//        try
//        {
//            var isSent = await _emailService.SendEmailAsync(email, cancellationToken);
//            if (!isSent)
//            {
//                _logger.LogWarning("Order {OrderId} email could not be sent.", order.Id);
//            }
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "Order {OrderId} failed due to an error with the mail service: {Message}", order.Id, ex.Message);
//        }
//    }
//}