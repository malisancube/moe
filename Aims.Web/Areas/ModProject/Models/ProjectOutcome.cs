namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectOutcome : IEntity
    {
        [Key]
        [Column("projectOutcomeId")]
        public Guid Id { get; set; }

        [Display(Name = "Project Title")]
        [Required(ErrorMessage = "Project Title is required")]
        public Guid projectId { get; set; }

        public String outcomeTitle { get; set; }

        [Display(Name = "Project Outcome Name")]
        [Required(ErrorMessage = "Project Outcome is a mandatory field")]
        public String outcomeDescription { get; set; }

        public virtual Project Projects { get; set; }
    }
}