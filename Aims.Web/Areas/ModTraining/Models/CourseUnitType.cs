namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class CourseUnitType
    {
        [Key]
        public Guid courseUnitTypeId { get; set; }

        [Display(Name = "Course Unit Type Name")]
        [Required(ErrorMessage = "Course Unit Type Name is a mandatory field")]
        public String courseUnitTypeName { get; set; }
    }
}