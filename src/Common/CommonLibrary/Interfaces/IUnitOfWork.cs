using CommonLibrary.Models;

namespace CommonLibrary.Interfaces
{
    /*Unit of Work desenine geçiş için SaveChangesAsync sorumluluğunu repository katmanından çıkarıp tek bir yönetim merkezine (IUnitOfWork) alabilirsiniz. Bu sayede birden fazla repository üzerinde yapılan işlemler tek bir transaction (işlem bütünlüğü) altında veritabanına yansıtılır.*/
    public interface IUnitOfWork : IAsyncDisposable
    {         
        
        IAsyncRepository<T, TId> Repository<T, TId>() where T : EntityBase<TId>;
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        // İsteğe bağlı: Manuel transaction yönetimi gerekirse
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);

        
    }
}