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
    using Aims.Utility;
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
        public TimeSpan CacheExpiresIn { get; set; }

        /// <summary>
        ///     The entities context.
        /// </summary>
        public readonly DbContext entitiesContext;

        /// <summary>
        ///     The cache client.
        /// </summary>
        private readonly ICacheClient CacheClient;

        public Database Database
        {
            get { return entitiesContext.Database; }
        }

        public DbContext DbContext
        {
            get { return entitiesContext; }
        }

        public bool Audit { get; set; }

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
            this.CacheExpiresIn = TimeSpan.FromMinutes(5);
            CacheClient = cacheClient;
        }

        /// <summary>
        ///     The get all.
        /// </summary>
        /// <returns>
        ///     The <see cref="IQueryable" />.
        /// </returns>
        public virtual IQueryable<T> GetAll(bool useCache = false)
        {
            IQueryable<T> all = null;
            if (useCache)
            {
                var key = string.Format("list<{0}>", typeof(T).Name).ToLowerInvariant();
                var items = CacheClient.Get<List<T>>(GetScopedCacheKey(key)) ?? new List<T>();
                if (!items.Any())
                {
                    Debug.WriteLine(string.Format("Cache Miss - {0}", key));
                    all = entitiesContext.Set<T>();

                    var data = all.ForEach(t => new KeyValuePair<string, T>(GetScopedCacheKey(t.Id), t)).ToDictionary(pair => pair.Key, pair => pair.Value);
                    CacheClient.SetAll(data);
                    CacheClient.Set(GetScopedCacheKey(key), all.ToList(), this.CacheExpiresIn);
                    return all;
                }
                else
                {
                    Debug.WriteLine(string.Format("Cache Hit - {0}({1})", key, items.Count));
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
            return GetAll(false).FirstOrDefault(x => x.Id == id);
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
            return GetAll(false).Any(x => x.Id == id);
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
            return await GetAll(false).AnyAsync(x => x.Id == id);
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
            if (CacheClient != null)
            {
                var key = string.Format("list<{0}>", typeof(T).Name).ToLowerInvariant();
                var items = CacheClient.Get<List<T>>(GetScopedCacheKey(key)) ?? new List<T>();
                items.Add(entity);
                CacheClient.Replace(GetScopedCacheKey(key), items, this.CacheExpiresIn);
            }
        }

        public virtual void Add(IEnumerable<T> entities, bool addToCache = false)
        {
            var list = entities.ToList();
            var key = string.Format("list<{0}>", typeof(T).Name).ToLowerInvariant();
            var items = CacheClient.Get<List<T>>(GetScopedCacheKey(key)) ?? new List<T>();

            foreach (var entity in list)
            {
                entitiesContext.Set<T>().Add(entity);
                if (CacheClient != null)
                {
                    items.Add(entity);
                    CacheClient.Replace(GetScopedCacheKey(key), items, this.CacheExpiresIn);
                }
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
            T attachedEntity = default(T);
            if (entry.State == EntityState.Detached)
            {
                var set = includeProperties.Aggregate(entitiesContext.Set<T>().Where(predicate),
                    (current, includeProperty) => current.Include(includeProperty));
                     attachedEntity = set.SingleOrDefault(predicate); // You need to have access to key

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

            if (CacheClient != null)
            {
                var key = string.Format("list<{0}>", typeof(T).Name).ToLowerInvariant();
                var items = CacheClient.Get<List<T>>(GetScopedCacheKey(key)) ?? new List<T>();
                var index = items.IndexOf(predicate.Compile());
                if(index > -1)
                    items[index] = entity;
                CacheClient.Replace(GetScopedCacheKey(key), items, this.CacheExpiresIn);
            }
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

            if (CacheClient != null)
            {
                var key = string.Format("list<{0}>", typeof(T).Name).ToLowerInvariant();
                var items = CacheClient.Get<List<T>>(GetScopedCacheKey(key)) ?? new List<T>();
                var index = items.IndexOf(i => i.Id == entity.Id);
                if (index > -1)
                    items.RemoveAt(index);
                items.Remove(entity);
                CacheClient.Replace(GetScopedCacheKey(key), items, this.CacheExpiresIn);
            }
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
            if (CacheClient != null)
            {
                var key = string.Format("list<{0}>", typeof(T).Name).ToLowerInvariant();
                CacheClient.Remove(GetScopedCacheKey(key));
            }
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
        }

        /// <summary>
        ///     The save.
        /// </summary>
        public void Save()
        {
            entitiesContext.SaveChanges();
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
        public T GetById(Guid id)
        {
            var key = string.Format("list<{0}>", typeof(T).Name).ToLowerInvariant();
            var item = GetAll(true).FirstOrDefault(i => i.Id == id);
            if (item != null)
            {
                Debug.WriteLine(string.Format("Cache Hit: {0}", key));
                return item;
            }
            else
            {
                Debug.WriteLine(string.Format("Cache Miss: {0}", key));
                return GetAll().FirstOrDefault(i => i.Id == id);
            }
        }

        /// <summary>
        ///     The get by id cached async.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        public async Task<T> GetByIdAsync(Guid id)
        {
            var key = string.Format("list<{0}>", typeof(T).Name).ToLowerInvariant();
            var item = GetAll(true).FirstOrDefault(i => i.Id == id);
            if (item != null)
            {
                Debug.WriteLine(string.Format("Cache Hit: {0}", key));
                return item;
            }
            else
            {
                Debug.WriteLine(string.Format("Cache Miss: {0}", key));
                return await Task.FromResult(GetAll().FirstOrDefault(i => i.Id == id));
            }
        }

        /// <summary>
        ///     The invalidate cache.
        /// </summary>
        /// <param name="entity">
        ///     The entity.
        /// </param>
        public void InvalidateCache(T entity)
        {
            if (CacheClient == null)
            {
                return;
            }
            var key = string.Format("list<{0}>", typeof(T).Name).ToLowerInvariant();

            CacheClient.Remove(GetScopedCacheKey(key));
            if (entity != null)
            {
                Debug.WriteLine(string.Format("Cache Add: {0}", key));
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

    }
}