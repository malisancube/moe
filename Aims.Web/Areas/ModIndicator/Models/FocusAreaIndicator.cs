using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Areas.ModIndicator.Models
{
    public class FocusAreaIndicator
    {
        public Guid focusAreaindicatorId { get; set; }

        [Display(Name = "Key Result")]
        [Required(ErrorMessage = "Key Result is a mandatory field")]
        public Guid focusAreaId { get; set; }

        [Display(Name ="Indicator Code")]
        [Required(ErrorMessage ="Indicator Code is a mandatory field")]
        public String indicatorCode { get; set; }

        [Display(Name = "Indicator")]
        [Required(ErrorMessage = "Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        public virtual FocusArea FocusAreas { get; set; }
        public virtual Indicator Indicators { get; set; }
    }
}