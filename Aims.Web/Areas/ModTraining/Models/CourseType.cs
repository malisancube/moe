namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class CourseType
    {
        [Key]
        public Guid courseTypeId { get; set; }

        [Display(Name = "Course Type Name")]
        [Required(ErrorMessage = "Course Type Name is a mandatory field")]
        public String courseTypeName { get; set; }
    }
}