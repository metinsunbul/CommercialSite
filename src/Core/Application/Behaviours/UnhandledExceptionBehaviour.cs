using MediatR;
using Microsoft.Extensions.Logging;

/*Bu kod bloğu, MediatR kütüphanesi ile Clean Architecture (Temiz Mimari) projelerinde sıkça kullanılan bir Pipeline Behavior (Boru Hattı Davranışı) sınıfıdır. Görevi, uygulama katmanındaki tüm istekleri (Command ve Query) merkezi bir noktadan izleyerek yakalanmayan hataları (Unhandled Exceptions) loglamaktır.*/

namespace Application.Behaviours
{
    //public class UnhandledExceptionBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse> /*Note: yalnızca IRequest<TResponse> türündeki MediatR istekleri için çalışır*/
    public class UnhandledExceptionBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> 
    {
        private readonly ILogger<TRequest> _logger;

        public UnhandledExceptionBehaviour(ILogger<TRequest> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            try
            {
                return await next();
            }
            catch (Exception ex)
            {
                var requestName = typeof(TRequest).Name;
                _logger.LogError(ex, "Application Request: Unhandled Exception for Request {Name} {@Request}", requestName, request);
                throw;
            }

        }
    }
}
