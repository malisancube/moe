using System;
using System.Collections.Generic;
using System.ComponentMusing System;
    using System.ComponentModel.DataAnnotations;
namespace Aims.Areas.ModProject.Models
{
    public class ProjectInnovation
    {
        [Key]
        public Guid projectInnovationId { get; set; }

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