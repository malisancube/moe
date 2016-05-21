using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace Aims.Areas.ModTraining.Models
{
    public class CourseAttributeType
    {
        [Key]
        public Guid courseAttributeTypeId { get; set; }

        [Display(Name="Attribute Name")]
        [Required(ErrorMessage="Attribute Name is a mandatory field")]
        public String attributeName { get; set; }
    }
}