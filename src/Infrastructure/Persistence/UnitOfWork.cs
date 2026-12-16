using Application.Contracts.Persistence;
using CommonLibrary.Interfaces;
using CommonLibrary.Models;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Storage;
using System.Collections;

namespace Infrastructure.Persistence
{

    /*3. UnitOfWork Sınıfı Implementasyonu
        İstenen entity için repository örneğini önbellekte (ConcurrentDictionary veya Hashtable) tutarak aynı scope içinde tekrar tekrar nesne üretilmesini engeller.*/
    public class UnitOfWork : IUnitOfWork, IApplicationUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;
        private Hashtable? _repositories;
        private IDbContextTransaction? _currentTransaction;
        private IOrderRepository? _orders; // Özel repository alanı

        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        // Eksik olan arayüz üyesi:
        public IOrderRepository Orders => _orders ??= new OrderRepository(_dbContext);

        public IAsyncRepository<T, TId> Repository<T, TId>() where T : EntityBase<TId>
        {
            _repositories ??= new Hashtable();

            var type = typeof(T).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(RepositoryBase<,>);
                var repositoryInstance = Activator.CreateInstance(
                    repositoryType.MakeGenericType(typeof(T), typeof(TId)),
                    _dbContext);

                _repositories.Add(type, repositoryInstance);
            }

            return (IAsyncRepository<T, TId>)_repositories[type]!;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction != null)
                return;

            _currentTransaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await SaveChangesAsync(cancellationToken);

                if (_currentTransaction != null)
                    await _currentTransaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await RollbackTransactionAsync(cancellationToken);
                throw;
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.DisposeAsync();
                    _currentTransaction = null;
                }
            }
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.RollbackAsync(cancellationToken);
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_currentTransaction != null)
                await _currentTransaction.DisposeAsync();

            await _dbContext.DisposeAsync();
        }
    }
}