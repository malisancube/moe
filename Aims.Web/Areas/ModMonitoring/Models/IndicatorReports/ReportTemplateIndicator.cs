using Aims.Areas.ModMonitoring.Models.IndicatorReports;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Aims.Models;
using Aims.Areas.ModIndicator.Models;


namespace Aims.Areas.ModMonitoring.Models.IndicatorReports
{
    public class ReportTemplateIndicator
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        public Guid reportTemplateIndicatorId { get; set; }

        [Display(Name="Reporting Template")]
        [Required(ErrorMessage="Reporting Template is a mandatory field")]
        public Guid indicatorReportTemplateId { get; set; }

        [Display(Name = "Reporting Template")]
        [Required(ErrorMessage = "Reporting Template is a mandatory field")]
        public Guid indicatorId { get; set; }

        [Display(Name = "Reporting Template")]
        [Required(ErrorMessage = "Reporting Template is a mandatory field")]
        public Guid indicatorTypeId { get; set; }

        [Display(Name="Is the indicator Cumulative?")]
        public bool cumulative { get; set; }

        public IEnumerable<ReportTemplateIndicator> indicatorList { get; set; }
        public IEnumerable<Aggregator> aggregatorList { get; set; }
        public virtual IndicatorType IndicatorTypes { get; set; }
        public virtual Indicator Indicators { get;set; }
        public virtual IndicatorReportTemplate IndicatorReportingTemplates { get; set; }


        public IEnumerable<Aggregator> getAggregators()
        {
            aggregatorList = db.Aggregators.ToList();
            return aggregatorList;
        }

        public IEnumerable<ReportTemplateIndicator> getIndicatorsById(Guid indicatorReportTemplateId)
        {
            indicatorList = db.ReportTemplateIndicators.Where(rt => rt.indicatorReportTemplateId == indicatorReportTemplateId).ToList();
            return indicatorList;
        }
    }
}