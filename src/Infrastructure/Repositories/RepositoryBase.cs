//using CommonLibrary.Interfaces;
//using CommonLibrary.Models;
//using Infrastructure.Persistence;
//using Microsoft.EntityFrameworkCore;
//using System.Linq.Expressions;

//namespace Infrastructure.Repositories
//{
//    public class RepositoryBase<T, TId> : IAsyncRepository<T, TId> where T : EntityBase<TId>
//    {
//        private readonly OrderContext _dbContext;

//        public RepositoryBase(OrderContext dbContext)
//        {
//            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
//        }


//        public Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
//        {
//            throw new NotImplementedException();
//        }

//        public Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
//        {
//            throw new NotImplementedException();
//        }

//        public async Task<T?> FirstOrDefaultAsync
//            (
//                Expression<Func<T, bool>> predicate,
//                //List<Expression<Func<T, object>>>? includes = null,
//                bool disableTracking = true,
//                CancellationToken cancellationToken = default
//            )
//        {
//            IQueryable<T> query = _dbContext.Set<T>();

//            if (disableTracking)
//                query = query.AsNoTracking();

//            //if (includes != null)
//            //    query = includes.Aggregate(query, (current, include) => current.Include(include));

//            return await query.FirstOrDefaultAsync(predicate, cancellationToken);
//        }

//        //public async Task<IReadOnlyList<T>> GetAllAsync
//        //    (
//        //        CancellationToken cancellationToken = default
//        //    )
//        //{
//        //    return await _dbContext.Set<T>()
//        //        .AsNoTracking()
//        //        .ToListAsync(cancellationToken);
//        //}

//        //public async Task<IReadOnlyList<T>> GetAsync
//        //    (
//        //        Expression<Func<T, bool>>? predicate = null, 
//        //        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, 
//        //        string? includeString = null, bool disableTracking = true, 
//        //        CancellationToken cancellationToken = default
//        //    )
//        //{
//        //    IQueryable<T> query = _dbContext.Set<T>();

//        //    if (disableTracking)
//        //        query = query.AsNoTracking();
//        //    if(predicate != null)
//        //        query = query.Where(predicate);
//        //    if (orderBy != null)
//        //        query = orderBy(query);

//        //    return await query.ToListAsync(cancellationToken);
//        //}

//        /*Yukardali Diğer GetAsync metodunu kod tekrarını önlemek için bu metoda(aşağıdaki) yönlendirecek (overload) şekilde düzenleyebilirim
//         Kod tekrarını önlemek için kısa olan GetAsync metodunu, includes parametresine null göndererek kapsamlı olan diğer GetAsync metoduna yönlendirebilirsiniz.
//         Kısa GetAsync Metodunun Düzenlenmiş Hali

//         Bu metot doğrudan asıl işi yapan geniş imzalı metodu çağırır (async/await kullanmadan doğrudan Task döndürmek performans açısından daha iyidir):
//        */

//        public Task<IReadOnlyList<T>> GetAsync
//            (
//                Expression<Func<T, bool>>? predicate = null,
//                Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
//                string? includeString = null,
//                bool disableTracking = true,
//                CancellationToken cancellationToken = default
//            )
//        {
//            return GetAsync(predicate, orderBy, includes: null, disableTracking, cancellationToken);
//        }

//        /*2. Hatta GetAllAsync Metodunu da Yönlendirebilirsiniz
//          Sınıftaki tüm okuma mantığının tek bir merkezden yönetilmesi için GetAllAsync metodunu da aynı şekilde bağlayabilirsiniz:

//          Bu Yapının Avantajları
//          • Tek Merkezli Bakım: İleride tüm okuma sorgularına ortak bir kural (örneğin global bir loglama veya AsSplitQuery() eklemesi) eklemek istediğinizde yalnızca ana GetAsync metodunu güncellemeniz yeterli olur.
//          • State Machine Maliyeti Yok: Alt metotlarda async/await anahtar kelimelerini kullanmadan doğrudan return GetAsync(...) döndürmek, derleyicinin gereksiz asenkron durum makinesi (state machine) üretmesini engeller.
//        */
//        public Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
//        {
//            return GetAsync(
//                predicate: null,
//                orderBy: null,
//                includes: null,
//                disableTracking: true,
//                cancellationToken: cancellationToken);
//        }
//        public async Task<IReadOnlyList<T>> GetAsync
//            (
//                Expression<Func<T, bool>>? predicate = null, 
//                Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, 
//                List<Expression<Func<T, object>>>? includes = null, bool disableTracking = true, 
//                CancellationToken cancellationToken = default
//            )
//        {
//            IQueryable<T> query = _dbContext.Set<T>();

//            if (disableTracking)
//                query = query.AsNoTracking();

//            if (includes != null)
//                query = includes.Aggregate(query, (current, include) => current.Include(include));

//            if (predicate != null)
//                query = query.Where(predicate);

//            if (orderBy != null)
//                query = orderBy(query);

//            return await query.ToListAsync(cancellationToken);
//        }

//        public async Task<T?> GetByIdAsync(TId id, CancellationToken cancellationToken = default)
//        {
//            return await _dbContext.Set<T>().FindAsync(new object[] { id }, cancellationToken);
//        }

//        public Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
//        {
//            throw new NotImplementedException();
//        }


//    }
//}


using System.Linq.Expressions;
using CommonLibrary.Interfaces;
using CommonLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RepositoryBase<T, TId> : IAsyncRepository<T, TId> where T : EntityBase<TId>
    {
        protected readonly DbContext _dbContext;

        public RepositoryBase(DbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return GetAsync(
                predicate: null,
                orderBy: null,
                includes: null,
                disableTracking: true,
                cancellationToken: cancellationToken);
        }

        public async Task<IReadOnlyList<T>> GetAsync(
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            string? includeString = null,
            bool disableTracking = true,
            CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbContext.Set<T>();

            if (disableTracking)
                query = query.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(includeString))
                query = query.Include(includeString);

            if (predicate != null)
                query = query.Where(predicate);

            if (orderBy != null)
                query = orderBy(query);

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<T>> GetAsync(
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            List<Expression<Func<T, object>>>? includes = null,
            bool disableTracking = true,
            CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbContext.Set<T>();

            if (disableTracking)
                query = query.AsNoTracking();

            if (includes != null)
                query = includes.Aggregate(query, (current, include) => current.Include(include));

            if (predicate != null)
                query = query.Where(predicate);

            if (orderBy != null)
                query = orderBy(query);

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<T?> GetByIdAsync(TId id, CancellationToken cancellationToken = default)
        {
            if (id == null)
                return null;

            return await _dbContext.Set<T>().FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<T?> FirstOrDefaultAsync(
            Expression<Func<T, bool>> predicate,
            bool disableTracking = true,
            CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbContext.Set<T>();

            if (disableTracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(predicate, cancellationToken);
        }

        public async Task<bool> AnyAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<T>()
                .AsNoTracking()
                .AnyAsync(predicate, cancellationToken);
        }


        /*
         CreatedBy, CreatedDate, LastModifiedBy ve LastModifiedDate alanlarını merkezi olarak yönetmek için ICurrentUserService arayüzü ve DbContext içinde override edilmiş SaveChangesAsync yapısı en temiz mimari çözümdür.
        Bu sayede hem repository içindeki tekrarları kaldırırsınız hem de arka plan işlerinde (BackgroundService, Hangfire vb.) HTTP isteği olmadığında bile sistem hatasız çalışır.
        */
        //public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
        //{
        //    //entity.CreatedDate = DateTime.UtcNow;

        //    await _dbContext.Set<T>().AddAsync(entity, cancellationToken);
        //    await _dbContext.SaveChangesAsync(cancellationToken);
        //    return entity;
        //}

        //public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
        //{
        //    //entity.LastModifiedDate = DateTime.UtcNow;

        //    _dbContext.Entry(entity).State = EntityState.Modified;
        //    //_dbContext.Entry(entity).Property(x => x.CreatedDate).IsModified = false;
        //    //_dbContext.Entry(entity).Property(x => x.CreatedBy).IsModified = false;

        //    await _dbContext.SaveChangesAsync(cancellationToken);
        //}

        //public async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
        //{
        //    _dbContext.Set<T>().Remove(entity);
        //    await _dbContext.SaveChangesAsync(cancellationToken);
        //}

        //The above code(AddAsync,UpdateAsync,DeleteAsync) commented out to refactor it for UOW
        public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _dbContext.Set<T>().AddAsync(entity, cancellationToken);
            return entity;
        }

        public Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
        {
            _dbContext.Entry(entity).State = EntityState.Modified;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
        {
            _dbContext.Set<T>().Remove(entity);
            return Task.CompletedTask;
        }
    }
}
