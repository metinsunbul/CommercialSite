using CommonLibrary.Interfaces;

namespace Application.Contracts.Persistence
{
    public interface IApplicationUnitOfWork : IUnitOfWork
    {
        IOrderRepository Orders { get; } // Özel repository
    }
}