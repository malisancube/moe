namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectAchievement : IEntity
    {
        [Key]
        [Column("projectAchievementId")]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Project Title is required")]
        public Guid projectId { get; set; }

        public String achievementTitle { get; set; }

        [Display(Name = "Project Achievement Name")]
        [Required(ErrorMessage = "Project Achievement is a mandatory field")]
        public String achievementDescription { get; set; }

        public virtual Project Projects { get; set; }
    }
}