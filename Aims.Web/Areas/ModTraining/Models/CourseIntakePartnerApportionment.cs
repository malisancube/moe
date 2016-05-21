using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class CourseIntakePartnerApportionment
    {
        [Key]
        public Guid courseIntakePartnerApportionmentId { get; set; }

        [Display(Name="Course Intake")]
        [Required(ErrorMessage="Course Intake is a mandatory field")]
        public Guid courseIntakeId { get; set; }

        [Display(Name = "Partner Name")]
        [Required(ErrorMessage = "Partner Name is a mandatory field")]
        public Guid partnerId { get; set; }

        [Display(Name = "Partner Apportionment(USD)")]
        [Required(ErrorMessage = "Apportionment Apportionment is a mandatory field")]
        public float amountPartner { get; set; }

        [Display(Name = "AMREF Apportionment(USD)")]
        [Required(ErrorMessage = "AMREF Apportionment is a mandatory field")]
        public float amountAmref { get; set; }

      
        public virtual Partner Partners { get; set; }
        public virtual CourseIntake CourseIntakes { get; set; }
    }
}