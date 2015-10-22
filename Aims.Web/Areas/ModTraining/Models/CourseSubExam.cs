namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class CourseSubExam
    {
        [Key]
        public Guid courseSubExamId { get; set; }

        [Display(Name = "Course")]
        [Required(ErrorMessage = "Course is a mandatory field")]
        public Guid courseExamId { get; set; }

        [Display(Name = "Sub Exam Name")]
        [Required(ErrorMessage = "Sub Exam Name")]
        public String subExamName { get; set; }

        public virtual CourseExam CourseExams { get; set; }
    }
}