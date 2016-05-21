namespace Aims.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class SuperAdmin : IEntity
    {
        [Key]
        [Column("superAdminId")]
        public Guid Id { get; set; }

        public Guid personId { get; set; }

        public virtual Person Persons { get; set; }
    }
}