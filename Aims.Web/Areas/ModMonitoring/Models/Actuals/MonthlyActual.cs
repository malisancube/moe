using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.Targets;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModBusinessPlan.Models;


namespace Aims.Areas.ModMonitoring.Models.Actuals
{
    public class MonthlyActual
    {
        
        public Guid monthlyActualId { get; set; }
        
        [Display(Name="Financial Year")]
        [Required(ErrorMessage="Financial Year is a mandatory field")]
        public Guid financialYearId { get; set; }

        [Display(Name = "Project")]
        [Required(ErrorMessage = "Project is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Indicator Disaggregator")]
        [Required(ErrorMessage = "Indicator Disaggregator is a mandatory field")]
        public Guid aggregatorId { get; set; }

        [Display(Name="Indicator")]
        [Required(ErrorMessage="Indicator is a required field")]
        public Guid indicatorDisaggregatorId { get; set; }

        [Display(Name="Month")]
        [Required(ErrorMessage="Month is a mandatory field")]
        public String month { get; set; }


        [Display(Name="Indicator value")]
        public int? Indicatorvalue { get; set; }

      // public virtual Indicator Indicators { get; set; }
        public virtual Project Projects { get; set; }
        public virtual FinancialYear FinancialYears { get; set; }
       // public virtual Aggregator Aggregators { get; set; }
        public virtual IndicatorDisaggregator IndicatorDisaggregators { get; set; }
    }
}