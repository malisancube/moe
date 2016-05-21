using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class TutorAttribute
    {
        [Key]
        public Guid tutorAttributeId { get; set; }

        [Display(Name = "Tutor")]
        [Required(ErrorMessage = "Tutor is a mandatory field")]
        public Guid tutorId { get; set; }

        [Display(Name = "Attribut Type")]
        [Required(ErrorMessage = "Attribute Type is a mandatory field")]
        public Guid tutorAttributeTypeId { get; set; }

        [Display(Name = "Attribute Value")]
        [Required(ErrorMessage = "Attribute Value is a mandatory field")]
        public String attrributeValue { get; set; }

        public virtual Tutor Tutors { get; set; }
        public virtual TutorAttributeType TutorAttributeTypes { get; set; }
    }
}