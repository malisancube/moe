namespace Aims.Areas.ModIndicator.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class ProjectIndicatorActual
    {
        public Guid projectIndicatorActualId { get; set; }
        public Guid IndicatorId { get; set; }

        [Display(Name = "Actual Value")]
        public int actualValue { get; set; }

        public virtual ProjectIndicatorTarget ProjectIndicatorTargets { get; set; }
    }
}