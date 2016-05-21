using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class StudentAttribute
    {

        [Key]
        public Guid studentAttributeId { get; set; }

        [Display(Name = "Student")]
        [Required(ErrorMessage = "Student is a mandatory field")]
        public Guid studentId { get; set; }

        [Display(Name = "Attribute Type")]
        [Required(ErrorMessage = "Attribute Type is a mandatory field")]
        public Guid studentAttributeTypeId { get; set; }

        [Display(Name = "Attribute Value")]
        [Required(ErrorMessage = "Attribute Value is a mandatory field")]
        public String attributeValue { get; set; }

        public virtual Student Students { get; set; }
        public virtual StudentAttributeType StudentAttributeTypes { get; set; }
    }
}