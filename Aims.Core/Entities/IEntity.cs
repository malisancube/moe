namespace Aims.Models
{
    using System;

    /// <summary>
    ///     The Entity interface.
    /// </summary>
    public interface IEntity
    {
        /// <summary>
        ///     Gets or sets the id.
        /// </summary>
        long Id { get; set; }

        bool IsDeleted { get; set; }
    }

    public interface IBigTable
    {
        /// <summary>
        ///     Gets or sets the id.
        /// </summary>
        string Id { get; set; }
    }

    public interface IBigDataEntity
    {
        /// <summary>
        ///     Gets or sets the id.
        /// </summary>
        Guid Id { get; set; }
    }
}