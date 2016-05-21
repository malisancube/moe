using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.IndicatorReports;
using Aims.Models;

namespace Aims.Areas.ModMonitoring.Models.Targets
{
    public class AnnualData
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        public Guid annualdataId { get; set; }
        public Guid annualTargetId { get; set; }

        [Display(Name = "Indicator")]
        [Required(ErrorMessage = "Indicator Is mandatory field")]
        public Guid indicatorId { get; set; }

        [Display(Name = "Disaggregator")]
        [Required(ErrorMessage = "Disaggregator is a mandatory field")]
        public Guid disaggregatorId { get; set; }

        [Display(Name = "Target Value")]
        [Required(ErrorMessage = "Target Value is a mandatory Field")]
        public int indicatorTarget { get; set; }

        [Display(Name = "Actual Value")]
        public int indicatorActual { get; set; }

        public virtual Disaggregator Disaggregators { get; set; }

       // public IEnumerable<ReportTemplateIndicator> indicatorList { get; set; }

       /* public IEnumerable<ReportTemplateIndicator> getIndicatorList(Guid annualTargetId)
        {
            var indicatorReportTemplateId=(from p in db.)
        }*/
    }
}