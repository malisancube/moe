namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectChallenge : IEntity
    {
        [Key]
        [Column("projectChallengeId")]
        public Guid Id { get; set; }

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