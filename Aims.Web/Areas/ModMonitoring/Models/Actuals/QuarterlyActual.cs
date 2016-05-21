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
    public class QuarterlyActual
    {
        public Guid quarterlyActualId { get; set; }

        [Display(Name = "Quarterly target")]
        [Required(ErrorMessage = "Quarterly target is a mandatory field")]
        public Guid quarterlyTargetId { get; set; }

        [Display(Name = "Indicator Disaggregator")]
        [Required(ErrorMessage = "Indicator Disaggregator is a mandatory field")]
        public Guid disaggregatorId { get; set; }

        [Display(Name = "Indicator value")]
        [Required(ErrorMessage = "Indicator value is a mandatory field")]
        public int Indicatorvalue { get; set; }

        public virtual QuarterlyTarget QuarterlyTargets { get; set; }
        public virtual Disaggregator Disaggregators { get; set; }
    }
}