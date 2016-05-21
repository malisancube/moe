namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using ModBusinessPlan.Models;

    public class ProjectHeathSystemBlock : IEntity
    {
        private AimsDataContext db = new AimsDataContext();

        [Key]
        [Column("projectHealthSystemBlockId")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        public Guid projectId { get; set; }

        [Display(Name = "Health System Block")]
        [Required(ErrorMessage = "Health system block is a mandatory field")]
        public Guid healthSystemBlockId { get; set; }

        public virtual Project Project { get; set; }

        public virtual HealthSystemBlock HealthSystemBlock { get; set; }
    }
}