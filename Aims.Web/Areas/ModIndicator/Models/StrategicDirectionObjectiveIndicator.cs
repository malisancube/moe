namespace Aims.Areas.ModIndicator.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using ModBusinessPlan.Models;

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