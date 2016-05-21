namespace Aims.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class HQAdmin : IEntity
    {
        [Key]
        [Column("hQAdminId")]
        public Guid Id { get; set; }

        [Display(Name = "Person Name")]
        public Guid personId { get; set; }

        public virtual Person Persons { get; set; }
    }
}