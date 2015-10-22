namespace Aims.Areas.ModIndicator.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class FocusAreaIndicator
    {
        public Guid focusAreaindicatorId { get; set; }

        [Display(Name = "Key business Objective")]
        [Required(ErrorMessage = "Key Business Objective is a mandatory field")]
        public Guid strategicObjectiveIndicatorId { get; set; }

        [Display(Name = "Indicator")]
        [Required(ErrorMessage = "Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        public virtual StrategicDirectionObjectiveIndicator StrategicDirectionIndicators { get; set; }
        public virtual Indicator Indicators { get; set; }
    }
}