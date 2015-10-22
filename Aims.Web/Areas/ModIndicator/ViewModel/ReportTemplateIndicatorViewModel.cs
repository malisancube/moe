namespace Aims.Areas.ModIndicator.ViewModel
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Aims.Models;
    using ModMonitoring.Models.IndicatorReports;

    public class ReportTemplateIndicatorViewModel
    {
        private readonly AimsDataContext db = new AimsDataContext();

        public IndicatorReportTemplate irt { get; set; }
        public IEnumerable<ReportTemplateIndicator> reportTemplateIndicators { get; set; }

        public IndicatorReportTemplate getIndicatorReportTemplate(Guid indicatorReportTemplateId)
        {
            irt = db.IndicatorReportTemplates.Find(indicatorReportTemplateId);
            return irt;
        }

        public IEnumerable<ReportTemplateIndicator> getReportTemplateIndicatorById(Guid indicatorReportTemplateId)
        {
            reportTemplateIndicators =
                db.ReportTemplateIndicators.Where(rti => rti.indicatorReportTemplateId == indicatorReportTemplateId)
                    .ToList();
            return reportTemplateIndicators;
        }
    }
}