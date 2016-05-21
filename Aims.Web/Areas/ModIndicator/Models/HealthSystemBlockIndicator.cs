using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Areas.ModIndicator.Models
{
    public class HealthSystemBlockIndicator
    {
        public Guid healthSystemBlockIndicatorId { get; set; }
        
        [Display(Name="Health System Block")]
        [Required(ErrorMessage="Health System Block is a mandatory field")]
        public Guid healthSystemBlockId { get; set; }

        [Display(Name="Indicator")]
        [Required(ErrorMessage="Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        [Display(Name = "Indicator Type")]
        [Required(ErrorMessage = "Indicator Type is a mandatory field")]
        public Guid indicatorTypeId { get; set; }

        public virtual Indicator Indicators { get; set; }
        public virtual HealthSystemBlock HealthSystemBlocks { get; set; }
        public virtual IndicatorType IndicatorTypes { get; set; }
    }
}