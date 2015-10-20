namespace Aims.Core
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;
    using System.Diagnostics;
    using System.Globalization;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Threading;
    using System.Threading.Tasks;
    using Aims.Models;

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
            get
            {
                return this.entitiesContext.Database;
            }
        }

        public DbContext DbContext
        {
            get
            {
                return this.entitiesContext;
            }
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
            this.CacheClient = cacheClient;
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
            if (this.enableCaching)
            {
                var items = this.CacheClient.Get<List<T>>(this.GetScopedCacheKey(typeof(List<T>).Name)); 
                if (items == null)
                {
                    all = this.entitiesContext.Set<T>();
                    this.CacheClient.Set<List<T>>(this.GetScopedCacheKey(typeof(List<T>).Name), all.ToList());
                    return all;
                }

                return items.AsQueryable();
            }

            all = this.entitiesContext.Set<T>();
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
            IQueryable<T> query = this.GetAll();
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
            return this.GetAll().FirstOrDefault(x => x.Id == id);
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
            return await this.GetAll().FirstOrDefaultAsync(x => x.Id == id);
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
            return this.GetAll().Where(predicate);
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
            return this.GetAll().Any(x => x.Id == id);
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
            return await this.GetAll().AnyAsync(x => x.Id == id);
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
        public virtual async Task<PaginatedList<T>> Paginate<TKey>(int pageIndex, int pageSize, Expression<Func<T, TKey>> keySelector)
        {
            return await this.Paginate(pageIndex, pageSize, keySelector, null);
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
            IQueryable<T> query = this.AllIncluding(includeProperties).OrderBy(keySelector);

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
            this.entitiesContext.Set<T>().Add(entity);
            InvalidateCache(entity);
            if (addToCache && CacheClient != null)
                CacheClient.Set(GetScopedCacheKey(GetId(entity)), entity);
        }

        public virtual void Add(IEnumerable<T> entities, bool addToCache = false)
        {
            var list = entities.ToList();
            foreach (var entity in list)
            {
                this.entitiesContext.Set<T>().Add(entity);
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
        public virtual void Edit(T entity, Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includeProperties)
        {
            DbEntityEntry<T> entry = this.entitiesContext.Entry(entity);
            if (entry.State == EntityState.Detached)
            {
                IQueryable<T> set = includeProperties.Aggregate(this.entitiesContext.Set<T>().Where(predicate), (current, includeProperty) => current.Include(includeProperty));
                T attachedEntity = set.SingleOrDefault(predicate); // You need to have access to key

                if (set != null)
                {
                    DbEntityEntry<T> attachedEntry = this.entitiesContext.Entry(attachedEntity);
                    attachedEntry.CurrentValues.SetValues(entity);
                }
                else
                {
                    entry.State = EntityState.Modified; // This should attach entity
                }

                this.entitiesContext.SaveChanges();
            }

            this.InvalidateCache(entity);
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
            DbEntityEntry<T> entry = this.entitiesContext.Entry(entity);
            entry.State = EntityState.Deleted;
            if (enableCaching && CacheClient != null)
                this.InvalidateCache(entity);
        }

        /// <summary>
        ///     The delete graph.
        /// </summary>
        /// <param name="entity">
        ///     The entity.
        /// </param>
        public virtual void DeleteGraph(T entity)
        {
            DbSet<T> dbSet = this.entitiesContext.Set<T>();
            dbSet.Attach(entity);
            dbSet.Remove(entity);
            if (enableCaching && CacheClient != null)
                this.InvalidateCache(entity);
        }

        /// <summary>
        ///     The save async.
        /// </summary>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        public virtual async Task SaveAsync()
        {
            await this.entitiesContext.SaveChangesAsync();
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
            await this.entitiesContext.SaveChangesAsync(cancellationToken);
            if (enableCaching && CacheClient != null)
                this.InvalidateCache(null);
        }

        /// <summary>
        ///     The save.
        /// </summary>
        public void Save()
        {
            this.entitiesContext.SaveChanges();
            if (enableCaching && CacheClient != null)
                this.InvalidateCache(null);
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
            string key = this.GetScopedCacheKey(id);
            var item = (T)this.CacheClient.Get<T>(key);
            if (item == null)
            {
                item = this.GetSingle(id);
                Debug.WriteLine(string.Format("Cache Miss: {0}", key));
                this.CacheClient.Set(GetScopedCacheKey(id), item);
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
            string key = this.GetScopedCacheKey(id);
            var item = (T)this.CacheClient.Get<T>(key);
            if (item == null)
            {
                item = await this.GetSingleAsync(id);
                Debug.WriteLine(string.Format("Cache Miss: {0}", key));
                this.CacheClient.Set(GetScopedCacheKey(id), item);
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
            if (!this.enableCaching)
            {
                return;
            }

            if (this.CacheClient == null)
            {
                return;
            }

            this.CacheClient.Remove(this.GetScopedCacheKey(typeof(List<T>).Name));
            if (entity != null)
            {
                this.CacheClient.Remove(this.GetScopedCacheKey(entity.Id));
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
            return string.Concat(typeof(T).Name.ToLower(CultureInfo.InvariantCulture), "-", cacheKey.ToString());
        }

        public void UseCaching(bool enabled)
        {
            this.enableCaching = enabled;
        }
    }
}
