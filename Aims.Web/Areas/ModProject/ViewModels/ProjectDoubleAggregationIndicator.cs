using Aims.Areas.ModProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Web.Areas.ModProject.ViewModels
{
    public class ProjectDoubleAggregationIndicator
    {
        public Project project { get; set; }

        public Indicator indicator { get; set; }

        public Disaggregator disaggregator1 { get; set; }

        public Disaggregator disaggregator2 { get; set; }

        public FinancialYear financialYear { get; set; }
    }
}