using System;
using System.Collections.Generic;
using System.ComponentMusing System;
    using System.ComponentModel.DataAnnotations;
namespace Aims.Areas.ModProject.Models
{
    public class ProjectLesson
    {
        [Key]
        public Guid projectLessonId { get; set; }

        [Display(Name="Project Title")]
        public Guid projectId { get; set; }

        [Display(Name="Lesson Name")]
        public String projectLessonName { get; set; }

        public virtual Project Projects { get; set; }
    }
}