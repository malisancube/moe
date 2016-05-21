using Aims.Areas.ModBusinessPlan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModIndicator.Models
{
    public class StrategicDirectionObjectiveIndicator
    {
        public Guid strategicDirectionObjectiveIndicatorId { get; set; }

        [Display(Name = "Main Business area objective")]
        [Required(ErrorMessage = "Main Busines area objective is a mandatory field")]
        public Guid strategicDirectionObjectiveId { get; set; }

        public Guid indicatorId { get; set; }
        
        public virtual StrategicDirectionObjective StrategicDirectionObjectives { get; set; }
        public virtual Indicator Indicators { get; set; }

    }
}