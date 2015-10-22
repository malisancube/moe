namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class SubjectTutor
    {
        [Key]
        public Guid subjectTutorId { get; set; }

        [Display(Name = "Tutor")]
        [Required(ErrorMessage = "Tutor is a mandatory field")]
        public Guid tutorId { get; set; }

        [Display(Name = "Subject")]
        [Required(ErrorMessage = "Subject is a mandatory field")]
        public Guid subjectId { get; set; }

        public virtual Tutor Tutors { get; set; }
        public virtual Subject Subjects { get; set; }
    }
}