using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModTraining.Models
{
    public class Course
    {
        [Key]
        public Guid courseId { get; set; }

        [Display(Name = "Course Name")]
        [Required(ErrorMessage = "Course Name is a mandatory field.")]
        [MaxLength(50)]
        public String courseName { get; set; }

        [Display(Name="Course Code")]
        [Required(ErrorMessage = "Course Code is a mandatory field.")]
        [MaxLength(50)]
        public String courseCode { get; set; }

        [Display(Name = "Course Type")]
        [Required(ErrorMessage = "Course Type is a mandatory field.")]
        public Guid courseTypeId { get; set; }

        [Display(Name = "Managing Unit")]
        [Required(ErrorMessage = "Management Unit is a mandatory field.")]
        public Guid managingUnitId { get; set; }

        [Display(Name = "Currency Type")]
        [Required(ErrorMessage = "The Currency Type is a mandatory field")]
        public String currencyType { get; set; }

        [Display(Name = "Course Cost")]
        [Required(ErrorMessage = "Course Cost is a mandatory field.")]
        public float courseCost { get; set; }

        public virtual ManagingUnit ManagingUnits { get; set; }
        public virtual CourseType CourseTypes { get; set; }


    }
}