using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Infrastructure.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        //public string? UserId =>
        //    _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)
        //    ?? _httpContextAccessor.HttpContext?.User?.Identity?.Name;

        /*
         * Bu CS1061 hatası, ClaimsPrincipal sınıfı için bir extension (genişletme) metodu olan FindFirstValue metodunun projenizdeki mevcut using direktifleri veya referans verilen paketler içinde bulunamamasından kaynaklanıyor.
            FindFirstValue metodu System.Security.Claims altında değil, Microsoft.AspNetCore.Identity veya System.Security.Claims (ASP.NET Core ek paketleri) içerisinde yer alır; ancak katmanlı mimaride (Infrastructure projesi) ekstra kütüphane eklemeden bu hatayı çözmek çok daha temizdir.

            Çözüm Yolları


            1. En Temiz Çözüm: Standart FindFirst Metodunu Kullanmak (Önerilen)

            Projenize yeni bir NuGet paketi eklemeden, doğrudan System.Security.Claims içinde yerleşik olarak bulunan FindFirst metodunu kullanabilirsiniz:
            csharp
            public string? UserId =>
                _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? _httpContextAccessor.HttpContext?.User?.FindFirst("sub")?.Value;
            Kodu dikkatli kullanın.
            (Not: JWT token kullanıyorsanız 18. satırda muhtemelen "sub" veya "id" gibi bir claim kontrol ediyorsunuz; orayı da aynı şekilde .FindFirst("...")?.Value olarak güncelleyebilirsiniz.)

            2. Alternatif Çözüm: Kendi Extension Metodunuzu Yazmak

            Projenin başka yerlerinde de FindFirstValue kullanıyorsanız, CommonLibrary veya Infrastructure katmanına ufak bir extension metodu ekleyebilirsiniz:
            csharp
            using System.Security.Claims;

            public static class ClaimsPrincipalExtensions
            {
                public static string? FindFirstValue(this ClaimsPrincipal principal, string claimType)
                {
                    return principal?.FindFirst(claimType)?.Value;
                }
            }
            Kodu dikkatli kullanın.

            3. Paket Referansı Eklemek

            Eğer mutlaka yerleşik FindFirstValue extension metodunu kullanmak isterseniz, Infrastructure projesine NuGet üzerinden Microsoft.Extensions.Identity.Core veya Microsoft.AspNetCore.App framework referansını eklemeniz gerekir. Ancak altyapı katmanını gereksiz bağımlılıklardan uzak tutmak için 1. yöntem en doğru yaklaşımdır.
          */

        public string? UserId =>
            _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? _httpContextAccessor.HttpContext?.User?.FindFirst("sub")?.Value;
    }
}
