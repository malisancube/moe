using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class StudentContactType
    {
        [Key]
        public Guid studentContactTypeId { get; set; }

        [Display(Name="Student Contact Type Name")]
        [Required(ErrorMessage = "Student Contact Type Name is a mandatory field")]
        public String studentContactTypeName { get; set; }

        [Display(Name="Student Contat Type Status(Check if active)")]
        public bool studentContactTypeStatus { get; set; }
    }
}