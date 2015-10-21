namespace Aims.Core
{
    #region References

    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Diagnostics;
    using System.Globalization;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Threading;
    using System.Threading.Tasks;
    using Models;

    #endregion

    /// <summary>
    ///     The entity repository.
    /// </summary>
    /// <typeparam name="T">
    /// </typeparam>
    public class EntityRepository<T> : IEntityRepository<T>
        where T : class, IEntity, new()
    {
        /// <summary>
        ///     The entities context.
        /// </summary>
        public readonly DbContext entitiesContext;

        /// <summary>
        ///     The cache client.
        /// </summary>
        private readonly ICacheClient CacheClient;

        /// <summary>
        ///     The enable caching.
        /// </summary>
        private bool enableCaching = true;

        public Database Database
        {
            get { return entitiesContext.Database; }
        }

        public DbContext DbContext
        {
            get { return entitiesContext; }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="EntityRepository{T}" /> class.
        /// </summary>
        /// <param name="entitiesContext">
        ///     The entities context.
        /// </param>
        /// <param name="cacheClient">
        ///     The simple Memory CacheClient.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public EntityRepository(DbContext entitiesContext, ICacheClient cacheClient)
        {
            if (entitiesContext == null)
            {
                throw new ArgumentNullException("entitiesContext");
            }

            if (cacheClient == null)
            {
                throw new ArgumentNullException("cacheClient");
            }

            this.entitiesContext = entitiesContext;
            CacheClient = cacheClient;
        }

        /// <summary>
        ///     The get all.
        /// </summary>
        /// <returns>
        ///     The <see cref="IQueryable" />.
        /// </returns>
        public virtual IQueryable<T> GetAll()
        {
            IQueryable<T> all = null;
            if (enableCaching)
            {
                var items = CacheClient.Get<List<T>>(GetScopedCacheKey(typeof (List<T>).Name));
                if (items == null)
                {
                    all = entitiesContext.Set<T>();
                    CacheClient.Set(GetScopedCacheKey(typeof (List<T>).Name), all.ToList());
                    return all;
                }

                return items.AsQueryable();
            }

            all = entitiesContext.Set<T>();
            return all;
        }

        /// <summary>
        ///     The all including.
        /// </summary>
        /// <param name="includeProperties">
        ///     The include properties.
        /// </param>
        /// <returns>
        ///     The <see cref="IQueryable" />.
        /// </returns>
        public virtual IQueryable<T> AllIncluding(params Expression<Func<T, object>>[] includeProperties)
        {
            var query = GetAll();
            return includeProperties.Aggregate(query, (current, includeProperty) => current.Include(includeProperty));
        }

        /// <summary>
        ///     The get single.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="T" />.
        /// </returns>
        public T GetSingle(Guid id)
        {
            return GetAll().FirstOrDefault(x => x.Id == id);
        }

        /// <summary>
        ///     The get single async.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        public async Task<T> GetSingleAsync(Guid id)
        {
            return await GetAll().FirstOrDefaultAsync(x => x.Id == id);
        }

        /// <summary>
        ///     The find by.
        /// </summary>
        /// <param name="predicate">
        ///     The predicate.
        /// </param>
        /// <returns>
        ///     The <see cref="IQueryable" />.
        /// </returns>
        public virtual IQueryable<T> FindBy(Expression<Func<T, bool>> predicate)
        {
            return GetAll().Where(predicate);
        }

        /// <summary>
        ///     The exists.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool Exists(Guid id)
        {
            return GetAll().Any(x => x.Id == id);
        }

        /// <summary>
        ///     The exists async.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await GetAll().AnyAsync(x => x.Id == id);
        }

        /// <summary>
        ///     The paginate.
        /// </summary>
        /// <param name="pageIndex">
        ///     The page index.
        /// </param>
        /// <param name="pageSize">
        ///     The page size.
        /// </param>
        /// <param name="keySelector">
        ///     The id selector.
        /// </param>
        /// <typeparam name="TKey">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        public virtual async Task<PaginatedList<T>> Paginate<TKey>(int pageIndex, int pageSize,
            Expression<Func<T, TKey>> keySelector)
        {
            return await Paginate(pageIndex, pageSize, keySelector, null);
        }

        /// <summary>
        ///     The paginate.
        /// </summary>
        /// <param name="pageIndex">
        ///     The page index.
        /// </param>
        /// <param name="pageSize">
        ///     The page size.
        /// </param>
        /// <param name="keySelector">
        ///     The id selector.
        /// </param>
        /// <param name="predicate">
        ///     The predicate.
        /// </param>
        /// <param name="includeProperties">
        ///     The include properties.
        /// </param>
        /// <typeparam name="TKey">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        public virtual async Task<PaginatedList<T>> Paginate<TKey>(
            int pageIndex,
            int pageSize,
            Expression<Func<T, TKey>> keySelector,
            Expression<Func<T, bool>> predicate,
            params Expression<Func<T, object>>[] includeProperties)
        {
            IQueryable<T> query = AllIncluding(includeProperties).OrderBy(keySelector);

            query = (predicate == null) ? query : query.Where(predicate);

            return await query.ToPaginatedList(pageIndex, pageSize);
        }

        /// <summary>
        ///     The add.
        /// </summary>
        /// <param name="entity">
        ///     The entity.
        /// </param>
        /// <param name="addToCache"></param>
        public virtual void Add(T entity, bool addToCache = false)
        {
            entitiesContext.Set<T>().Add(entity);
            InvalidateCache(entity);
            if (addToCache && CacheClient != null)
                CacheClient.Set(GetScopedCacheKey(GetId(entity)), entity);
        }

        public virtual void Add(IEnumerable<T> entities, bool addToCache = false)
        {
            var list = entities.ToList();
            foreach (var entity in list)
            {
                entitiesContext.Set<T>().Add(entity);
                InvalidateCache(entity);
                if (addToCache && CacheClient != null)
                    CacheClient.Set(GetScopedCacheKey(GetId(entity)), entity);
            }
        }

        private Guid GetId(T entity)
        {
            return entity.Id;
        }

        /// <summary>
        ///     The edit.
        /// </summary>
        /// <param name="entity">
        ///     The entity.
        /// </param>
        /// <param name="locatorMap">
        ///     The locator map.
        /// </param>
        public virtual void Edit(T entity, Expression<Func<T, bool>> predicate,
            params Expression<Func<T, object>>[] includeProperties)
        {
            var entry = entitiesContext.Entry(entity);
            if (entry.State == EntityState.Detached)
            {
                var set = includeProperties.Aggregate(entitiesContext.Set<T>().Where(predicate),
                    (current, includeProperty) => current.Include(includeProperty));
                var attachedEntity = set.SingleOrDefault(predicate); // You need to have access to key

                if (set != null)
                {
                    var attachedEntry = entitiesContext.Entry(attachedEntity);
                    attachedEntry.CurrentValues.SetValues(entity);
                }
                else
                {
                    entry.State = EntityState.Modified; // This should attach entity
                }

                entitiesContext.SaveChanges();
            }

            InvalidateCache(entity);
            if (enableCaching && CacheClient != null)
                CacheClient.Set(GetScopedCacheKey(GetId(entity)), entity);
        }

        /// <summary>
        ///     The delete.
        /// </summary>
        /// <param name="entity">
        ///     The entity.
        /// </param>
        public virtual void Delete(T entity)
        {
            var entry = entitiesContext.Entry(entity);
            entry.State = EntityState.Deleted;
            if (enableCaching && CacheClient != null)
                InvalidateCache(entity);
        }

        /// <summary>
        ///     The delete graph.
        /// </summary>
        /// <param name="entity">
        ///     The entity.
        /// </param>
        public virtual void DeleteGraph(T entity)
        {
            var dbSet = entitiesContext.Set<T>();
            dbSet.Attach(entity);
            dbSet.Remove(entity);
            if (enableCaching && CacheClient != null)
                InvalidateCache(entity);
        }

        /// <summary>
        ///     The save async.
        /// </summary>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        public virtual async Task SaveAsync()
        {
            await entitiesContext.SaveChangesAsync();
        }

        /// <summary>
        ///     The save async.
        /// </summary>
        /// <param name="cancellationToken">
        ///     The cancellation token.
        /// </param>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        public virtual async Task SaveAsync(CancellationToken cancellationToken)
        {
            await entitiesContext.SaveChangesAsync(cancellationToken);
            if (enableCaching && CacheClient != null)
                InvalidateCache(null);
        }

        /// <summary>
        ///     The save.
        /// </summary>
        public void Save()
        {
            entitiesContext.SaveChanges();
            if (enableCaching && CacheClient != null)
                InvalidateCache(null);
        }

        /// <summary>
        ///     The get by id cached.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <param name="usePrimary">
        ///     The use primary.
        /// </param>
        /// <returns>
        ///     The <see cref="T" />.
        /// </returns>
        public T GetByIdCached(Guid id, bool usePrimary = false)
        {
            var key = GetScopedCacheKey(id);
            var item = CacheClient.Get<T>(key);
            if (item == null)
            {
                item = GetSingle(id);
                Debug.WriteLine(string.Format("Cache Miss: {0}", key));
                CacheClient.Set(GetScopedCacheKey(id), item);
            }

            Debug.WriteLine(string.Format("Cache Hit: {0}", key));
            return item;
        }

        /// <summary>
        ///     The get by id cached async.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <param name="usePrimary">
        ///     The use primary.
        /// </param>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        public async Task<T> GetByIdCachedAsync(Guid id, bool usePrimary = false)
        {
            var key = GetScopedCacheKey(id);
            var item = CacheClient.Get<T>(key);
            if (item == null)
            {
                item = await GetSingleAsync(id);
                Debug.WriteLine(string.Format("Cache Miss: {0}", key));
                CacheClient.Set(GetScopedCacheKey(id), item);
            }
            Debug.WriteLine(string.Format("Cache Hit: {0}", key));
            return item;
        }

        /// <summary>
        ///     The invalidate cache.
        /// </summary>
        /// <param name="entity">
        ///     The entity.
        /// </param>
        public void InvalidateCache(T entity)
        {
            if (!enableCaching)
            {
                return;
            }

            if (CacheClient == null)
            {
                return;
            }

            CacheClient.Remove(GetScopedCacheKey(typeof (List<T>).Name));
            if (entity != null)
            {
                CacheClient.Remove(GetScopedCacheKey(entity.Id));
            }
        }

        /// <summary>
        ///     The get scoped cache key.
        /// </summary>
        /// <param name="cacheKey">
        ///     The cache key.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public string GetScopedCacheKey(object cacheKey)
        {
            return string.Concat(typeof (T).Name.ToLower(CultureInfo.InvariantCulture), "-", cacheKey.ToString());
        }

        public void UseCaching(bool enabled)
        {
            enableCaching = enabled;
        }
    }
}