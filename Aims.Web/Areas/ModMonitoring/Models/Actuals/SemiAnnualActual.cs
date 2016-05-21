using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.Actuals;
using Aims.Areas.ModMonitoring.Models.Targets;

namespace Aims.Areas.ModMonitoring.Models.Actuals
{
    public class SemiAnnualActual
    {
        public Guid semiAnnualActualId { get; set; }

        [Display(Name = "Semi Annual target")]
        [Required(ErrorMessage = "Semi Annual target is a mandatory field")]
        public Guid semiAnnualTargetId { get; set; }

        [Display(Name = "Indicator Disaggregator")]
        [Required(ErrorMessage = "Indicator Disaggregator is a mandatory field")]
        public Guid disaggregatorId { get; set; }

        [Display(Name = "Indicator value")]
        [Required(ErrorMessage = "Indicator value is a mandatory field")]
        public int Indicatorvalue { get; set; }

        public virtual SemiAnnualTarget SemiAnnualTargets { get; set; }
        public virtual Disaggregator Disaggregators { get; set; }
    }
}