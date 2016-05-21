using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModProject.Models
{
    public class ProjectAttributeType
    {
        public Guid  projectAttributeTypeId { get; set; }
        
        [Display(Name="Attribute Name")]
        [Required(ErrorMessage="Attribute Name is a mandatory field")]
        public String  attributeName  { get; set; }

        [Display(Name="Attribute Status(Check if active)")]
        public bool attributeStatus { get; set; }
    }
}