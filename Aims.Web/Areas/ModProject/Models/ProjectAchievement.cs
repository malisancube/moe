using System;
using System.Collections.Generic;
using System.ComponentMusing System;
    using System.ComponentModel.DataAnnotations;
namespace Aims.Areas.ModProject.Models
{
    public class ProjectAchievement
    {
        [Key]
        public Guid projectAchievementId { get; set; }

        [Required(ErrorMessage = "Project Title is required")]
        public Guid projectId { get; set; }

        public String achievementTitle { get; set; }

        [Display(Name = "Project Achievement Name")]
        [Required(ErrorMessage = "Project Achievement is a mandatory field")]
        public String achievementDescription { get; set; }

        public virtual Project Projects { get; set; }
    }
}