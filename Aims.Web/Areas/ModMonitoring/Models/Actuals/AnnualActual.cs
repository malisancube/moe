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
    public class AnnualActual
    {
        public Guid annualActualId { get; set; }

        [Display(Name = "Annual target")]
        [Required(ErrorMessage = "Annual target is a mandatory field")]
        public Guid AnnualTargetId { get; set; }

        [Display(Name = "Indicator Disaggregator")]
        [Required(ErrorMessage = "Indicator Disaggregator is a mandatory field")]
        public Guid disaggregatorId { get; set; }

        [Display(Name = "Indicator value")]
        [Required(ErrorMessage = "Indicator value is a mandatory field")]
        public int Indicatorvalue { get; set; }

        public virtual AnnualTarget AnnualTargets { get; set; }
        public virtual Disaggregator Disaggregators { get; set; }
    }
}