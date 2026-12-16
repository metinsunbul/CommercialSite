using Application;
using Infrastructure;
using Infrastructure.Persistence;
using Infrastructure.Extensions;


var builder = WebApplication.CreateBuilder(args);

// 1. Altyapı ve Uygulama Servisleri
// IHttpContextAccessor servisini kaydeder
builder.Services.AddHttpContextAccessor();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// 2. API ve Swagger Servisleri
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2. Veritabanı Migration ve Seed İşlemi
//await app.MigrateAndSeedDatabaseAsync();
app.MigrateAndSeedDatabase<ApplicationDbContext>((context, services) =>
{
    var logger = services.GetService<ILogger<ApplicationContextSeed>>();
    ApplicationContextSeed.SeedAsync(context, logger).Wait();

});

// 3. HTTP Request Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
/*
2. Kimlik Doğrulama (UseAuthentication()) Eksikliği

CurrentUserService içinde HttpContext.User üzerinden kullanıcı kimliğini (ClaimTypes.NameIdentifier veya Identity.Name) okuyabilmeniz için HTTP pipeline'da app.UseAuthorization() satırından hemen önce app.UseAuthentication(); çağrısının bulunması gerekir. Aksi takdirde JWT veya Cookie ile gelen isteklerde User nesnesi dolmaz ve CreatedBy her zaman "System" olarak kaydedilir.*/
app.UseAuthentication(); // Kullanıcı bilgisini okumak için Authorization'dan önce olmalı
app.UseAuthorization();

app.MapControllers();

app.Run();