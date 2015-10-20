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
        Guid Id { get; set; }
    }
}