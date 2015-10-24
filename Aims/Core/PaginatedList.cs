namespace Aims.Core
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    ///     The paginated list.
    /// </summary>
    /// <typeparam name="T">
    /// </typeparam>
    public class PaginatedList<T> : List<T>
    {
        /// <summary>
        ///     Gets the page index.
        /// </summary>
        public int PageIndex { get; private set; }

        /// <summary>
        ///     Gets the page size.
        /// </summary>
        public int PageSize { get; private set; }

        /// <summary>
        ///     Gets the total count.
        /// </summary>
        public int TotalCount { get; private set; }

        /// <summary>
        ///     Gets the total page count.
        /// </summary>
        public int TotalPageCount { get; private set; }

        /// <summary>
        ///     Initializes a new instance of the <see cref="PaginatedList{T}" /> class.
        /// </summary>
        /// <param name="pageIndex">
        ///     The page index.
        /// </param>
        /// <param name="pageSize">
        ///     The page size.
        /// </param>
        /// <param name="totalCount">
        ///     The total count.
        /// </param>
        /// <param name="source">
        ///     The source.
        /// </param>
        public PaginatedList(int pageIndex, int pageSize, int totalCount, IQueryable<T> source)
        {
            this.AddRange(source);

            this.PageIndex = pageIndex;
            this.PageSize = pageSize;
            this.TotalCount = totalCount;
            this.TotalPageCount = (int)Math.Ceiling(totalCount / (double)pageSize);
        }

        /// <summary>
        ///     Gets a value indicating whether has previous page.
        /// </summary>
        public bool HasPreviousPage
        {
            get
            {
                return this.PageIndex > 1;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether has next page.
        /// </summary>
        public bool HasNextPage
        {
            get
            {
                return this.PageIndex < this.TotalPageCount;
            }
        }
    }
}