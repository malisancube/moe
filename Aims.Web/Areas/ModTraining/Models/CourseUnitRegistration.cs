using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Aims.Models;

namespace Aims.Areas.ModTraining.Models
{
    public class CourseUnitRegistration
    {

        public Guid courseUnitRegistrationId { get; set; }

        [Display(Name = "Student Admission No")]
        [Required(ErrorMessage = "Student Admission No is mandatory field")]
        public String admissionNo { get; set; }
            
        [Display(Name="Course Unit Intake")]
        [Required(ErrorMessage = "Course Unit Intake is a mandatory field")]
        public Guid courseIntakeId { get; set; }

        [Display(Name = "Unit Name")]
        [Required(ErrorMessage = "Unit Name is a mandatory field")]
        public Guid unitId { get; set; }

        public bool unitComplete { get; set; }

        public virtual Unit Units { get; set; }
        public virtual CourseIntake CourseIntakes { get; set; }

       

    }
}