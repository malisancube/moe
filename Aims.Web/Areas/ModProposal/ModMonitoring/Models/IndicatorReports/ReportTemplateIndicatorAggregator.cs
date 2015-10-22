namespace Aims.Areas.ModMonitoring.Models.IndicatorReports
{
    using System;
    using ModIndicator.Models;

    public class ReportTemplateIndicatorAggregator
    {
        public Guid reportTemplateIndicatorAggregatorId { get; set; }
        public Guid ReportTemplateIndicatorId { get; set; }
        public Guid aggregatorId { get; set; }

        public virtual Aggregator Aggregators { get; set; }
    }
}