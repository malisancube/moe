namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectObjective : IEntity
    {
        [Key]
        [Column("projectObjectiveId")]
        public Guid Id { get; set; }

        [Display(Name = "Project Name")]
        [Required(ErrorMessage = "Project Title is required")]
        public Guid projectId { get; set; }

        [Display(Name = "Project Objective Name")]
        [Required(ErrorMessage = "Project Objective is a mandatory field")]
        public String projectObjectiveName { get; set; }

        public virtual Project Projects { get; set; }
    }
}