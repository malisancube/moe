using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Aims.Models;

namespace Aims.Areas.ModTraining.Models
{
    public class StudentCourseAdmission
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        public Guid studentCourseAdmissionId { get; set; }

        [Display(Name="Student Name")]
        [Required(ErrorMessage = "Student Intake is a mandatory field")]
        public Guid studentId { get; set; }
        
        [Display(Name = "Intake Name")]
        [Required(ErrorMessage = "Intake Name is a mandatory field")]
        public Guid courseIntakeId { get; set; }
       
        [Display(Name = "Admission Number")]
        [Required(ErrorMessage = "Admission Number is a mandatory field")]
        public String admissionNo { get; set; }

        //Add boolean to tell whether the student has completed or not
        [Display(Name="Course Completed")]
        public bool courseComplete { get; set; }

        public virtual Student Students { get; set; }
        public virtual CourseIntake CourseIntakes { get; set; }

       
       


    }
}