using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModProject.Models
{
    public class ProjectResearchQuestion
    {
        [Key]
        public Guid projectResearchQuestionId { get; set; }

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