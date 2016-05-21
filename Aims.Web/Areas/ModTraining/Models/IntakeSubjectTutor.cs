using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class IntakeSubjectTutor
    {
        [Key]
        public Guid intakeSubjectTutorId { get; set; }

        [Display(Name = "Subject Tutor")]
        [Required(ErrorMessage = "Subject Tutor is a mandatory field")]
        public Guid subjectTutorId { get; set; }
        
        [Display(Name = "Course Unit")]
        [Required(ErrorMessage = "Course Unit is a mandatory field")]
        public Guid courseUnitId { get; set; }

        public virtual SubjectTutor SubjectTutors { get; set; }
        public virtual CourseUnit CourseUnits { get; set; }
    }
}