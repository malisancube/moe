using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModTraining.Models
{
    public class CourseIntake
    {
        [Key]
        public Guid courseIntakeId { get; set; }

        [Display(Name = "Intake Name")]
        [Required(ErrorMessage = "Intake Name is a required field")]
        public String courseIntakeName { get; set; }

        [Display(Name = "Course Name")]
        [Required(ErrorMessage = "Course is a required field")]
        public Guid courseId { get; set; }

        

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Commencement Date")]
        [Required(ErrorMessage = "Commencement Date is a mandatory field")]
        public DateTime startDate { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Completion Date")]
        [Required(ErrorMessage = "Completion Date is a mandatory field")]
        public DateTime endDate { get; set; }

        [Display(Name="Closed?(Check if closed)")]
        public bool closed { get; set; }
        public virtual Course Courses { get; set; }
    }
}