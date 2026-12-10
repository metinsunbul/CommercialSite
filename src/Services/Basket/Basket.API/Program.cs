using Basket.API.GrpcServices;
using Basket.API.Repositories;
using Discount.GRPC.Protos;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//redis connection
builder.Services.AddStackExchangeRedisCache(opt =>
{
    opt.Configuration = builder.Configuration.GetValue<string>("CacheSettings:ConnectionString");
});



builder.Services.AddScoped<IBasketRepository, BasketRepository>();

//register proto class(DiscountProtoServiceClient) used in DiscountGrpcService
builder.Services.AddGrpcClient<DiscountProtoService.DiscountProtoServiceClient>
    (a => a.Address = new Uri(builder.Configuration["GrpcSettigs:DiscountUrl"]));//set address info to addres gRPC server(Discount.GRPC)

//register this gRPC client service(DiscountGrpcService)
builder.Services.AddScoped<DiscountGrpcService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
