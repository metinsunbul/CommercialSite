using Application.Behaviours;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());//For AutoMapper
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly()); //For FluentValidation


            //services.AddMediatR(Assembly.GetExecutingAssembly());
            /*Bu hata, MediatR'ın 12.0.0 ve üzeri sürümlerinde AddMediatR metodunun doğrudan Assembly parametresi almayı bırakıp bir yapılandırma delegesi (Action<MediatRServiceConfiguration>) beklemesinden kaynaklanmaktadır.*/
            
            //services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            //services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
            //services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));


            /*MediatR 12.0.0 ve sonrasında AddTransient(typeof(IPipelineBehavior<,>), ...) kullanmaya devam edebilirsiniz, ancak yeni yapıda davranışları doğrudan MediatR konfigürasyonu içine gömmek daha okunaklı bir yaklaşımdır:*/
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
            });

            return services;
        }
    }
}
