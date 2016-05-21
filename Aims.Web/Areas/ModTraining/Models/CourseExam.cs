using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class CourseExam
    {
        [Key]
        public Guid courseExamId { get; set; }
        [Display(Name="Course Name")]

        [Required(ErrorMessage="Course Name is a mandatory field")]
        public Guid courseId { get; set; }

        [Display(Name = "Exam Name")]
        [Required(ErrorMessage = "Exam Name is a mandatory field")]
        public Guid examId { get; set; }

        public virtual Course Courses { get; set; }
        public virtual Exam Exams { get; set; }
    }
}