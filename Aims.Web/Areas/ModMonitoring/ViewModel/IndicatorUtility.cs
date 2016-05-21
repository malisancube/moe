using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModMonitoring.ViewModel
{
    public class IndicatorUtility
    {
        private AimsDataContext db = new AimsDataContext();

        public List<ProjectIndicator> getProjectIndicators(Guid projectId)
        {
            var projectindicators = (from pi in db.ProjectIndicators where pi.projectId.Equals(projectId) select pi).ToList();

            foreach (var item in projectindicators)
            {
                int indicatorCount = db.ProjectIndicators.Where(p => p.indicatorId.Equals(item.indicatorId)).Count();
                ProjectIndicator pi = new ProjectIndicator();
                pi = db.ProjectIndicators.Where(c => c.indicatorId.Equals(item.indicatorId)).FirstOrDefault();
                if (indicatorCount > 1)
                {
                    List<ProjectIndicator> pin = new List<ProjectIndicator>();
                    pin = db.ProjectIndicators.Where(n => n.indicatorId.Equals(item.indicatorId)).ToList();
                    foreach (var j in pin)
                    {
                        db.ProjectIndicators.Remove(j);
                        db.SaveChanges();
                    }
                    db.ProjectIndicators.Add(pi);
                    db.SaveChanges();
                }
            }
            projectindicators = new List<ProjectIndicator>();
            projectindicators = db.ProjectIndicators.Where(n => n.projectId.Equals(projectId)).Distinct().ToList();

            return projectindicators;
        }
    }
}