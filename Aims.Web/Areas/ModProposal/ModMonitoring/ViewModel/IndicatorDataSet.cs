namespace Aims.Areas.ModMonitoring.ViewModel
{
    using System.Collections.Generic;
    using ModIndicator.Models;

    public class IndicatorDataSet
    {
        public Indicator indicator { get; set; }
        public List<DisaggregatorValue> disaggregatorValues { get; set; }
    }
}