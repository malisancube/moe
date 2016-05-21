using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class StudentAttributeType
    {
        [Key]
        public Guid studentAttributeTypeId { get; set; }

        [Display(Name="Attribute Name")]
        [Required(ErrorMessage="Attribute Name is a mandatory field")]
        public String attributeName { get; set; }

    }
}