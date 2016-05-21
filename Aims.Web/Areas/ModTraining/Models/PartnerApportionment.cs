using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class PartnerApportionment
    {
        [Key]
        public Guid partnerApportionmentId { get; set; }

        [Display(Name = "Partner Name")]
        [Required(ErrorMessage = "Partner Name is a mandatory field")]
        public Guid partnerId { get; set; }

        [Display(Name = "Apportionment Percetage")]
        [Required(ErrorMessage = "Apportionment Percetage is a mandatory field")]
        public float apportionmentPercentage { get; set; }

        public virtual Partner Partners { get; set; }
    }
}