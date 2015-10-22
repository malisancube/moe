using System;
using System.Collections.Generic;
using System.ComponentMusing System;
    using System.ComponentModel.DataAnnotations;
namespace Aims.Areas.ModProject.Models
{
    public class ProjectOutput
    {
        [Key]
        public Guid projectOutputId { get; set; }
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