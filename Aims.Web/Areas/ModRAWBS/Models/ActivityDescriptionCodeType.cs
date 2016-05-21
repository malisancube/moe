using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModRAWB.Models
{
    public class ActivityDescriptionCodeType
    {
        [Key]
        public Guid activityDescriptionCodeTypeId { get; set; }
        [Display(Name="Activity Description Code Type Name")]
        [Required(ErrorMessage="Activity Description Code Type Name is a mandatory field")]
        public String activityDescriptionCodeTypeName { get; set; }

    }
}