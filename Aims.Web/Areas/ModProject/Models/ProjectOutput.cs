namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectOutput : IEntity
    {
        [Key]
        [Column("projectOutputId")]
        public Guid Id { get; set; }

        [Display(Name = "Project Title")]
        [Required(ErrorMessage = "Project Title is required")]
        public Guid projectId { get; set; }

        public String outputTitle { get; set; }

        [Display(Name = "Project Output Name")]
        [Required(ErrorMessage = "Project Output is a mandatory field")]
        public String outputDescription { get; set; }

        public virtual Project Projects { get; set; }
    }
}