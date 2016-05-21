namespace Aims.Core
{
    #region References

    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Threading;
    using System.Threading.Tasks;
    using Models;

    #endregion

    /// <summary>
    ///     The EntityRepository interface.
    /// </summary>
    /// <typeparam name="T">
    /// </typeparam>
    public interface IEntityRepository<T>
        where T : class, IEntity, new()
    {

        TimeSpan CacheExpiresIn { get; set; }

        Database Database { get; }

        DbContext DbContext { get; }
        bool Audit { get; set; }

        /// <summary>
        ///     The all including.
        /// </summary>
        /// <param name="includeProperties">
        ///     The include properties.
        /// </param>
        /// <returns>
        ///     The <see cref="IQueryable" />.
        /// </returns>
        IQueryable<T> AllIncluding(params Expression<Func<T, object>>[] includeProperties);

        /// <summary>
        ///     The get all.
        /// </summary>
        /// <returns>
        ///     The <see cref="IQueryable" />.
        /// </returns>
        IQueryable<T> GetAll(bool useCache = false);

        /// <summary>
        ///     The get single.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="T" />.
        /// </returns>
        T GetSingle(Guid id);

        /// <summary>
        ///     The get single async.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        Task<T> GetSingleAsync(Guid id);

        /// <summary>
        ///     The find by.
        /// </summary>
        /// <param name="predicate">
        ///     The predicate.
        /// </param>
        /// <returns>
        ///     The <see cref="IQueryable" />.
        /// </returns>
        IQueryable<T> FindBy(Expression<Func<T, bool>> predicate);

        /// <summary>
        ///     The exists.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        bool Exists(Guid id);

        /// <summary>
        ///     The exists async.
        /// </summary>
        /// <param name="key">
        ///     The key.
        /// </param>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        Task<bool> ExistsAsync(Guid key);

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
        Task<PaginatedList<T>> Paginate<TKey>(int pageIndex, int pageSize, Expression<Func<T, TKey>> keySelector);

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
        Task<PaginatedList<T>> Paginate<TKey>(int pageIndex, int pageSize, Expression<Func<T, TKey>> keySelector,
            Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includeProperties);

        /// <summary>
        ///     The add.
        /// </summary>
        /// <param name="entity">
        ///     The entity.
        /// </param>
        void Add(T entity, bool addToCache = false);

        /// <summary>
        ///     The edit.
        /// </summary>
        /// <param name="entity">
        ///     The entity.
        /// </param>
        /// <param name="locatorMap">
        ///     The locator map.
        /// </param>
        void Edit(T entity, Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includeProperties);

        /// <summary>
        ///     The delete.
        /// </summary>
        /// <param name="entity">
        ///     The entity.
        /// </param>
        void Delete(T entity);

        /// <summary>
        ///     The delete graph.
        /// </summary>
        /// <param name="entity">
        ///     The entity.
        /// </param>
        void DeleteGraph(T entity);

        /// <summary>
        ///     The save async.
        /// </summary>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        Task SaveAsync();

        /// <summary>
        ///     The save async.
        /// </summary>
        /// <param name="cancelationToken">
        ///     The cancelation token.
        /// </param>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        Task SaveAsync(CancellationToken cancelationToken);

        /// <summary>
        ///     The save.
        /// </summary>
        void Save();

        /// <summary>
        ///     The get by id cached.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="T" />.
        /// </returns>
        T GetById(Guid id);

        /// <summary>
        ///     The get by id cached.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="T" />.
        /// </returns>
        Task<T> GetByIdAsync(Guid id);

        /// <summary>
        ///     The invalidate cache.
        /// </summary>
        /// <param name="entity">
        ///     The entity.
        /// </param>
        void InvalidateCache(T entity);

        /// <summary>
        ///     The get scoped cache key.
        /// </summary>
        /// <param name="cacheKey">
        ///     The cache key.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        string GetScopedCacheKey(object cacheKey);

    }
}