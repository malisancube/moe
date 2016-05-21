namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectResearchQuestion : IEntity
    {
        [Key]
        [Column("projectResearchQuestionId")]
        public Guid Id { get; set; }

        [Display(Name = "Project Name")]
        [Required(ErrorMessage = "Project Title is required")]
        public Guid projectId { get; set; }

        public String researchQuestionTitle { get; set; }

        [Display(Name = "Project Research Question Name")]
        [Required(ErrorMessage = "Project Research Question is a mandatory field")]
        public String researchQuestionDescription { get; set; }

        public virtual Project Projects { get; set; }
    }
}