using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModIndicator.Models;

namespace Aims.Areas.ModMonitoring.ViewModel
{
    public class DisaggregatorSet
    {
      public  Disaggregator disaggregator1 { get; set; }
      public  Disaggregator disaggregator2 { get; set; }
      public double? ActualValue { get; set; }
    }
}