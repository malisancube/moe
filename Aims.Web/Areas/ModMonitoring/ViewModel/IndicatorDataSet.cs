

using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.Targets;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModMonitoring.ViewModel
{
    public class IndicatorDataSet
    {
        AimsDataContext db = new AimsDataContext();

        public  Indicator indicator { get; set; }

       public List<DisaggregatorSet> disaggregators { get; set; }

       public MonthlyTarget monthlyTarget { get; set; }

       public Project project { get; set; }

       public  FinancialYear financialYear { get; set; }

        public string ActualValue { get; set; }

        public IndicatorDataSet(Guid projectId, Guid financialYearId, Guid indicatorId)
        {
            project = db.Projects.Find(projectId);
            financialYear = db.FinancialYears.Find(financialYearId);
            indicator = db.Indicators.Find(indicatorId);
            List<ProjectIndicator> pi = db.ProjectIndicators.Where(p => p.projectId == projectId && p.indicatorId == indicatorId).ToList();
            foreach (var item in pi)
            {
                DisaggregatorSet ds = new DisaggregatorSet();
                ds.disaggregator1 = db.Disaggregators.Find(item.disaggregator1);
                ds.disaggregator2 = db.Disaggregators.Find(item.disaggregator2);
                if(disaggregators == null && (ds.disaggregator1 != null || ds.disaggregator2 != null))
                {
                    disaggregators = new List<DisaggregatorSet>();
                }

                if (disaggregators != null)
                { 
                    disaggregators.Add(ds);
                }
            }
            monthlyTarget = new MonthlyTarget();
            monthlyTarget = db.MonthlyTargets.Where(m => m.projectId == projectId && m.fincancialYearId == financialYearId && m.indicatorId == indicatorId).FirstOrDefault();  
        }

        public IndicatorDataSet()
        {
        }
    }
}