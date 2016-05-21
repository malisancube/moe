using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class CoursePartner
    {
        [Key]
        public Guid coursePartnerId { get; set; }

        [Display(Name = "Course Name")]
        [Required(ErrorMessage = "Course Name is a mandatory field")]
        public Guid courseId { get; set; }

        [Display(Name = "Partner Name")]
        [Required(ErrorMessage = "Partner Name is a mandatory field")]
        public Guid partnerId { get; set; }

        public virtual Course Courses { get; set; }
        public virtual Partner Partners { get; set; }
    }
}