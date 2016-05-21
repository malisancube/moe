using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModIndicator.Models;

namespace Aims.Areas.ModMonitoring.Models.IndicatorReports
{
    public class ReportTemplateIndicatorAggregator
    {
        public Guid reportTemplateIndicatorAggregatorId { get; set; }
        public Guid ReportTemplateIndicatorId { get; set; }
        public Guid aggregatorId { get; set; }

        public virtual Aggregator Aggregators { get; set; }
       
    }
}