namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectLesson : IEntity
    {
        [Key]
        [Column("projectLessonId")]
        public Guid Id { get; set; }

        [Display(Name = "Project Title")]
        public Guid projectId { get; set; }

        [Display(Name = "Lesson Name")]
        public String projectLessonName { get; set; }

        public virtual Project Projects { get; set; }
    }
}