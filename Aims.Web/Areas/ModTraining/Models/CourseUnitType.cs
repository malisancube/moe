using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class CourseUnitType
    {
        [Key]
        public Guid courseUnitTypeId { get; set; }

        [Display(Name = "Course Unit Type Name")]
        [Required(ErrorMessage = "Course Unit Type Name is a mandatory field")]
        public String courseUnitTypeName { get; set; }

    }
}