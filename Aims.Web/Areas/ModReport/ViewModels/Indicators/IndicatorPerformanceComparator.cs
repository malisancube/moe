using Aims.Areas.ModIndicator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModReport.ViewModels.Indicators
{
    public class IndicatorPerformanceComparator
    {
        public Indicator indicator { get; set; }
        public int? target { get; set; }
        public int? actual { get; set; }
        public int percentagePerformance { get; set; }
    }
}