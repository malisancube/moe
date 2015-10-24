

using Aims.Areas.ModIndicator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModMonitoring.ViewModel
{
    public class IndicatorDataSet
    {
        public Indicator indicator { get; set; }
        public List<DisaggregatorValue> disaggregatorValues { get; set; }
    }
}