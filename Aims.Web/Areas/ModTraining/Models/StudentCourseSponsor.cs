using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class StudentCourseSponsor
    {
        [Key]
        public Guid studentCourseSponsorId { get; set; }


        [Display(Name = "Sponsor Name")]
        [Required(ErrorMessage = "Sponsor Name is a mandatory field")]
        public Guid sponsorId { get; set; }

        [Display(Name = "Student Admission Number")]
        [Required(ErrorMessage = "Student Admission Number is a mandatory field")]
        public String admissionNo { get; set; }

       
        [Display(Name = "Sponsor Amount(USD)")]
        [Required(ErrorMessage = "Sponsor Amount is a mandatory field")]
        public float sponsorAmount { get; set; }

        public virtual Sponsor Sponsors { get; set; }
    }
}