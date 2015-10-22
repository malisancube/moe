namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class StudentAttributeType
    {
        [Key]
        public Guid studentAttributeTypeId { get; set; }

        [Display(Name = "Attribute Name")]
        [Required(ErrorMessage = "Attribute Name is a mandatory field")]
        public String attributeName { get; set; }
    }
}