using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class CourseAttribute
    {
        [Key]
        public Guid courseAttributeId { get; set; }

        [Display(Name=" Course")]
        [Required(ErrorMessage="Course is a mandatory field")]
        public Guid courseId { get; set; }

        [Display(Name = " Course Attribute Type")]
        [Required(ErrorMessage = "Course Attribute Type is a mandatory field")]
        public Guid courseAttributeTypeId { get; set; }

        [Display(Name = "Attribute Value")]
        [Required(ErrorMessage = "Attribute Value is a mandatory field")]
        public String attributeValue { get; set; }

        public virtual Course Courses { get; set; }
        public virtual CourseAttributeType CourseAttributeTypes { get; set; }

    }
}