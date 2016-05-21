using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class CourseType
    {
        [Key]
        public Guid courseTypeId { get; set; }

        [Display(Name="Course Type Name")]
        [Required(ErrorMessage="Course Type Name is a mandatory field")]
        public String courseTypeName { get; set; }

    }
}