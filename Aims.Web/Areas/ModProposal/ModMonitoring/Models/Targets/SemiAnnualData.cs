namespace Aims.Areas.ModMonitoring.Models.Targets
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using ModIndicator.Models;

    public class SemiAnnualData
    {
        public Guid semiAnnualDataId { get; set; }

        [Display(Name = "Indicator")]
        [Required(ErrorMessage = "Indicator Is mandatory field")]
        public Guid indicatorId { get; set; }

        public Guid semiAnnualTargetId { get; set; }

        [Display(Name = "Disaggregator")]
        [Required(ErrorMessage = "Disaggregator is a mandatory field")]
        public Guid disaggregatorId { get; set; }

        [Display(Name = "Target Value")]
        [Required(ErrorMessage = "Target Value is a mandatory Field")]
        public int indicatorTarget { get; set; }

        [Display(Name = "Actual Value")]
        public int indicatorActual { get; set; }

        public virtual Disaggregator Disaggregators { get; set; }
    }
}