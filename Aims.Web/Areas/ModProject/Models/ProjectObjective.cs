using System;
using System.Collections.Generic;
using System.ComponentMusing System;
    using System.ComponentModel.DataAnnotations;
namespace Aims.Areas.ModProject.Models
{
    public class ProjectObjective
    {
        [Key]
        public Guid projectObjectiveId { get; set; }

        [Display(Name = "Project Name")]
        [Required(ErrorMessage = "Project Title is required")]
        public Guid projectId { get; set; }

        [Display(Name = "Project Objective Name")]
        [Required(ErrorMessage = "Project Objective is a mandatory field")]
        public String projectObjectiveName { get; set; }

        public virtual Project Projects { get; set; }
    }
}