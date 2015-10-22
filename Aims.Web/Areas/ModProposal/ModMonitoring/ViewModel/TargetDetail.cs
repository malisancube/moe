namespace Aims.Areas.ModMonitoring.ViewModel
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Aims.Models;
    using Models.ProjectReportTool;
    using Models.Targets;

    public class TargetDetail
    {
        public AimsDataContext db = new AimsDataContext();
        public List<ProjectIndicatorReportTemplate> projectReportTemplates { get; set; }
        public List<Target> projectTargets { get; set; }


        public List<ProjectIndicatorReportTemplate> getProjectIndicatorReportTemplatesByProjectId(Guid projectId)
        {
            projectReportTemplates =
                (from prt in db.ProjectIndicatorReportTemplates where prt.projectId.Equals(projectId) select prt).ToList
                    ();

            return projectReportTemplates;
        }

        public List<Target> getProjectTargetsByProjectId(Guid projectId)
        {
            projectReportTemplates = getProjectIndicatorReportTemplatesByProjectId(projectId);

            projectTargets = new List<Target>();

            foreach (var item in projectReportTemplates)
            {
                projectTargets =
                    (from t in db.Targets
                        where t.projectIndicatorReportTemplateId.Equals(item.projectIndicatorReportTemplateId)
                        select t).ToList();
            }
            return projectTargets;
        }
    }
}