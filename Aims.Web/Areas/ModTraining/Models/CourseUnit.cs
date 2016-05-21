using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class CourseUnit
    {
        [Key]
        public Guid courseUnitId { get; set; }

        [Display(Name="Course")]
        [Required(ErrorMessage="Course is a required field")]
        public Guid courseId { get; set; }

        [Display(Name = "Unit Name")]
        [Required(ErrorMessage = "Unit Name is a required field")]
        public Guid unitId { get; set; } 

        
        public virtual Course Courses { get; set; }
        public virtual Unit Units { get; set; }
    }
}