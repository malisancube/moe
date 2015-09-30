using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModProject.Models
{
    public class ProjectChallenge
    {
        [Key]
        public Guid projectChallengeId { get; set; }

        [Display(Name = "Project Name")]
        [Required(ErrorMessage = "Project Title is required")]
        public Guid projectId { get; set; }

        public String challengeTitle { get; set; }

        [Display(Name = "Project Challenge Name")]
        [Required(ErrorMessage = "Project Challenge is a mandatory field")]
        public String challengeDescription { get; set; }

        public virtual Project Projects { get; set; }
    }
}