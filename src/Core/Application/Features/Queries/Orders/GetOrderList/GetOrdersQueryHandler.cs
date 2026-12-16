//using Application.Contracts.Persistence; // Repository arayüzünün bulunduğu namespace
//using AutoMapper;
//using MediatR;

//namespace Application.Features.Queries.Orders.GetOrderList
//{
//    public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, List<OrderVm>>
//    {
//        private readonly IOrderRepository _orderRepository;
//        private readonly IMapper _mapper;

//        public GetOrdersQueryHandler(IOrderRepository orderRepository, IMapper mapper)
//        {
//            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
//            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
//        }

//        public async Task<List<OrderVm>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
//        {
//            // 1. Veritabanından siparişleri çek (Örn: Kullanıcı adına veya genel listeye göre)
//            var orderList = await _orderRepository.GetOrdersByUserName(request.UserName);

//            // 2. Çekilen Entity listesini ViewModel (OrderVm) listesine dönüştür ve döndür
//            return _mapper.Map<List<OrderVm>>(orderList);
//        }
//    }
//}



//using AutoMapper;
//using CommonLibrary.Interfaces;
//using Domain.Entities.Orders;
//using MediatR;
//using System.Linq.Expressions;

//namespace Application.Features.Queries.Orders.GetOrderList
//{
//    public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, List<OrderVm>>
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;

//        public GetOrdersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
//        {
//            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
//            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
//        }

//        public async Task<List<OrderVm>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
//        {
//            var orderRepository = _unitOfWork.Repository<OrderEntity, Guid>();

//            var orderList = await orderRepository.GetAsync(
//                predicate: o => o.UserName == request.UserName,
//                includeString: null, // Bu satır 1. aşırı yüklemeyi seçtirir
//                disableTracking: true,
//                cancellationToken: cancellationToken);

//            return _mapper.Map<List<OrderVm>>(orderList);
//        }
//    }
//}



/*Yukardaki koda: GetOrdersQueryHandler içinde request.UserName boş veya null geldiğinde filtreyi devre dışı bırakıp tüm siparişleri getiren dinamik predicate yapısı aşağıdadır:*/

//using System.Linq.Expressions;
//using AutoMapper;
//using CommonLibrary.Interfaces;
//using Domain.Entities.Orders;
//using MediatR;

//namespace Application.Features.Queries.Orders.GetOrderList
//{
//    public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, List<OrderVm>>
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;

//        public GetOrdersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
//        {
//            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
//            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
//        }

//        public async Task<List<OrderVm>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
//        {
//            var orderRepository = _unitOfWork.Repository<OrderEntity, Guid>();

//            Expression<Func<OrderEntity, bool>>? predicate = !string.IsNullOrWhiteSpace(request.UserName)
//                ? o => o.UserName == request.UserName
//                : null;

//            var orderList = await orderRepository.GetAsync(
//                predicate: predicate,
//                 includeString: null, // Bu satır 1. aşırı yüklemeyi seçtirir
//                orderBy: q => q.OrderByDescending(o => o.CreatedDate),
//                disableTracking: true,
//                cancellationToken: cancellationToken);

//            return _mapper.Map<List<OrderVm>>(orderList);
//        }
//    }
//}



using Application.Contracts.Persistence;
using AutoMapper;
using MediatR;

namespace Application.Features.Queries.Orders.GetOrderList
{
    public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, List<OrderVm>>
    {
        private readonly IApplicationUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetOrdersQueryHandler(IApplicationUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<List<OrderVm>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
        {
            //Generic base UOW repository
            //var orderRepository = _unitOfWork.Repository<OrderEntity, Guid>();
            //Expression<Func<OrderEntity, bool>>? predicate = !string.IsNullOrWhiteSpace(request.UserName)
            //    ? o => o.UserName == request.UserName
            //    : null;

            //var orderList2 = await orderRepository.GetAsync(
            //    predicate: predicate,
            //     includeString: null, // Bu satır 1. aşırı yüklemeyi seçtirir
            //    orderBy: q => q.OrderByDescending(o => o.CreatedDate),
            //    disableTracking: true,
            //    cancellationToken: cancellationToken);

            /*Mevcut aktif kodunuz çalışır durumda; ancak az önce oluşturduğumuz IApplicationUnitOfWork ve özel OrderRepository yapısını kullanmak isterseniz, 
             * sorgu mantığını Handler içerisinden çıkarıp Repository katmanına taşımanız Clean Architecture açısından daha temiz olur.İki 
             * Yaklaşımın Karşılaştırması
                Özellik	Mevcut Kod (IUnitOfWork + Generic GetAsync)	                                Önerilen Yapı (IApplicationUnitOfWork + Orders)
                Sorgu Sorumluluğu	Sorgu ve sıralama kuralları Handler içinde yer alır.	        Sorgu kuralları OrderRepository içinde kapsüllenir.
                Tekrar Kullanılabilirlik	Aynı sorgu başka bir yerde gerekirse tekrar yazılır.	GetOrdersByUserName metodu farklı handler'lardan çağrılabilir.
                Test Edilebilirlik	Expression/Predicate mocklamak zor olabilir.	I               OrderRepository doğrudan kolayca mocklanabilir.
                Özel IApplicationUnitOfWork Kullanımına Geçiş
                Az önce tanımladığınız Orders özelliğini kullanmak için GetOrdersQueryHandler.cs dosyasını şu şekilde sadeleştirebilirsiniz:*/
            
            
            //special UOW Respository(OrderRepository)
            var orderList = await _unitOfWork.Orders.GetOrdersByUserName(request.UserName, cancellationToken);

            return _mapper.Map<List<OrderVm>>(orderList);
        }
    }
}
