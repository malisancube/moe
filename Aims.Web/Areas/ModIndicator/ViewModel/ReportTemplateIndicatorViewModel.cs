using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.IndicatorReports;
namespace Aims.Areas.ModIndicator.ViewModel
{
    public class ReportTemplateIndicatorViewModel
    {
        private AimsDataContext db = new AimsDataContext();

        public IndicatorReportTemplate irt { get; set; }
        public IEnumerable<ReportTemplateIndicator> reportTemplateIndicators { get; set; }

        public IndicatorReportTemplate getIndicatorReportTemplate(Guid indicatorReportTemplateId)
        {
            irt = db.IndicatorReportTemplates.Find(indicatorReportTemplateId);
            return irt;
        }
        public IEnumerable<ReportTemplateIndicator> getReportTemplateIndicatorById(Guid indicatorReportTemplateId)
        {
            reportTemplateIndicators = db.ReportTemplateIndicators.Where(rti => rti.indicatorReportTemplateId == indicatorReportTemplateId).ToList();
            return reportTemplateIndicators;
        }
    }
}