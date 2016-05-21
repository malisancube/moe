using Aims.Areas.ModProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;

namespace Aims.Web.Areas.ModProject.ViewModels
{
    public class ProjectDoubleAggregationIndicator
    {
        private AimsDataContext db = new AimsDataContext();
        public Indicator indicator { get; set; }
        public List<ProjectIndicator> projectIndicators { get; set; }

        public List<ProjectIndicator> getProjectIndicators(Guid indicatorId)
        {
            projectIndicators = new List<ProjectIndicator>();

            projectIndicators = db.ProjectIndicators.Where(i => i.indicatorId == indicatorId).ToList();
            foreach (var item in projectIndicators)
            {
                item.firstDisaggregator = db.Disaggregators.Find(item.disaggregator1);
                item.secondDisaggregator = db.Disaggregators.Find(item.disaggregator2);
            }

            return projectIndicators;
        }


    }
}