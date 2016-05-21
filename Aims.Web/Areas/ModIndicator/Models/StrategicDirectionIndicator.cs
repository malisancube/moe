using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Areas.ModIndicator.Models
{
    public class StrategicDirectionIndicator
    {
        public Guid strategicDirectionIndicatorId { get; set; }
        
        [Display(Name="Strategic Direction")]
        [Required(ErrorMessage="StrategicDirection is a mandatory field")]
        public Guid strategicDirectionId { get; set; }

        [Display(Name="Indicator")]
        [Required(ErrorMessage="Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        [Display(Name = "Indicator Type")]
        [Required(ErrorMessage = "Indicator Type is a mandatory field")]
        public Guid indicatorTypeId { get; set; }

        public virtual Indicator Indicators { get; set; }
        public virtual  StrategicDirection StrategicDirections { get; set; }
        public virtual IndicatorType IndicatorTypes { get; set; }

    }
}