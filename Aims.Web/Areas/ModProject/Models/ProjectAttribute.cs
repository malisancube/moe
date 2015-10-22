using System;
using System.Collections.Generic;
using System.ComponentMusing System;
    using System.ComponentModel.DataAnnotations;
namespace Aims.Areas.ModProject.Models
{
    public class ProjectAttribute
    {
        [Key]
        public Guid projectAttributeId { get; set; }

        [Display(Name = "Project Name")]
        [Required(ErrorMessage = "Project Name is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Project Attribute Type")]
        [Required(ErrorMessage = "Project Attribute Type is a mandatory field")]
        public Guid projectAttributeTypeId { get; set; }

        [Display(Name = "Attribute Value")]
        [Required(ErrorMessage = "Attribute Value is a mandatory field")]
        public String attributeValue { get; set; }

        public virtual Project Projects { get; set; }
        public virtual ProjectAttributeType ProjectAttributeTypes { get; set; }
    }
}