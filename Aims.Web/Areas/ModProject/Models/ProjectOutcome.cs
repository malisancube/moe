using System;
using System.Collections.Generic;
using System.ComponentMusing System;
    using System.ComponentModel.DataAnnotations;
namespace Aims.Areas.ModProject.Models
{
    public class ProjectOutcome
    {
        [Key]
        public Guid projectOutcomeId { get; set; }

        [Display(Name="Project Title")]
        [Required(ErrorMessage="Project Title is required")]
        public Guid projectId { get; set; }

        public String outcomeTitle { get; set; }

        [Display(Name="Project Outcome Name")]
        [Required(ErrorMessage="Project Outcome is a mandatory field")]
        public String outcomeDescription { get; set; }

        public virtual Project Projects { get; set; }
    }
}