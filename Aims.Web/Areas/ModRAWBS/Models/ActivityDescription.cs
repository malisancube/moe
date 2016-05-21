using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModRAWB.Models
{
    public class ActivityDescription
    {
        [Key]
        public Guid activityDescriptionId { get; set; }

        [Display(Name="Activity Description")]
        [Required(ErrorMessage="Activity Description is a mandatory field")]
        public String activityDescriptionName { get; set; }

        [Display(Name="Activity Costed/Check if costed")]
        public bool actvityCosted { get; set; }
    }
}