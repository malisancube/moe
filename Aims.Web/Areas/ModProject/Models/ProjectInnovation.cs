namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectInnovation : IEntity
    {
        [Key]
        [Column("projectInnovationId")]
        public Guid Id { get; set; }

        [Display(Name = "Project Name")]
        [Required(ErrorMessage = "Project Title is required")]
        public Guid projectId { get; set; }

        public String innovationTitle { get; set; }

        [Display(Name = "Project Innovation Name")]
        [Required(ErrorMessage = "Project Innovation is a mandatory field")]
        public String innovationDescription { get; set; }

        public virtual Project Projects { get; set; }
    }
}