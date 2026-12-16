using Application.Contracts.Persistence;
using CommonLibrary.Interfaces;
using CommonLibrary.Settings;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SendGrid.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services, IConfiguration configuration)
        {
            // 1. ApplicationDbContext Kaydı
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("OrderingConnectionString")));

            // 2. Temel DbContext taleplerini mevcut ApplicationDbContext örneğine yönlendirme
            services.AddScoped<DbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

            // 3. Unit of Work ve Generic Repository Kayıtları (Aynı scope içinde tek instance garantisi)
            services.AddScoped<IApplicationUnitOfWork, UnitOfWork>();
            services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<IApplicationUnitOfWork>());
            services.AddScoped(typeof(IAsyncRepository<,>), typeof(RepositoryBase<,>));
            services.AddScoped<IOrderRepository, OrderRepository>();

            // 4. CurrentUserService Kaydı
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            //Email Notification Service record
            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));

            services.AddSendGrid(options =>
            {
                options.ApiKey = configuration["EmailSettings:ApiKey"];
            });

            services.AddScoped<IEmailNotificationService, EmailNotificationService>();

            return services;
        }
    }
}