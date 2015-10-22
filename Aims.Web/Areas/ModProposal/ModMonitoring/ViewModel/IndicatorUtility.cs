namespace Aims.Areas.ModMonitoring.ViewModel
{
    using System;
    using System.Collections.Generic;
    using Aims.Models;
    using ModIndicator.Models;

    public class IndicatorUtility
    {
        private readonly AimsDataContext db = new AimsDataContext();

        public List<ProjectIndicator> getProjectIndicators(Guid projectId)
        {
            var projectindicators =
                (from pi in db.ProjectIndicators where pi.projectId.Equals(projectId) select pi).ToList();

            foreach (var item in projectindicators)
            {
                int indicatorCount = db.ProjectIndicators.Where(p => p.indicatorId.Equals(item.indicatorId)).Count();
                var pi = new ProjectIndicator();
                pi = db.ProjectIndicators.Where(c => c.indicatorId.Equals(item.indicatorId)).FirstOrDefault();
                if (indicatorCount > 1)
                {
                    var pin = new List<ProjectIndicator>();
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