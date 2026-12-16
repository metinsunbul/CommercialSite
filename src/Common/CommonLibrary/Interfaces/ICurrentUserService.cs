namespace CommonLibrary.Interfaces
{
    /* 
    1. ICurrentUserService Arayüzü ve Uygulaması
    CommonLibrary projenizin HTTP bağımlılığı (ASP.NET Core) olmaması için arayüzü CommonLibrary içinde, implementasyonu ise API/Web katmanında tutmalısınız.
    CommonLibrary/Interfaces/ICurrentUserService.cs:
    WebAPI/Services/CurrentUserService.cs:
    */
    public interface ICurrentUserService
    {
        string? UserId { get; }
    }
}