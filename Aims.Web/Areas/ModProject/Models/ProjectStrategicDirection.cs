namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using ModBusinessPlan.Models;

    public class ProjectStrategicDirection : IEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("projectStrategicDirectionId")]
        public Guid Id { get; set; }

        public Guid projectId { get; set; }

        [Display(Name = "Strategic Direction Name")]
        public Guid strategicDirectionId { get; set; }

        public virtual StrategicDirection StrategicDirections { get; set; }

        public virtual Project Project { get; set; }
    }
}