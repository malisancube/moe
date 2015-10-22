namespace Aims.Areas.ModReport.ViewModels.Indicators
{
    using ModIndicator.Models;

    public class IndicatorPerformanceComparator
    {
        public Indicator indicator { get; set; }
        public int? target { get; set; }
        public int? actual { get; set; }
        public int percentagePerformance { get; set; }
    }
}