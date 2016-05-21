namespace Aims.Models
{
    #region References

    using System;

    #endregion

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