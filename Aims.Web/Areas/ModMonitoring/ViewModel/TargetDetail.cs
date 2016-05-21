using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModMonitoring.Models;
using Aims.Areas.ModMonitoring.Models.IndicatorReports;
using Aims.Areas.ModMonitoring.Models.Targets;
using Aims.Areas.ModMonitoring.Models.ProjectReportTool;
using Aims.Models;

namespace Aims.Areas.ModMonitoring.ViewModel
{
    public class TargetDetail
    {
        public AimsDataContext db=new AimsDataContext();
        public List<ProjectIndicatorReportTemplate> projectReportTemplates { get; set; }
        public List<Target> projectTargets { get; set; }


        public List<ProjectIndicatorReportTemplate> getProjectIndicatorReportTemplatesByProjectId(Guid projectId) 
        {
            projectReportTemplates = (from prt in db.ProjectIndicatorReportTemplates where prt.projectId.Equals(projectId) select prt).ToList();
            
            return projectReportTemplates;
        }

        public List<Target> getProjectTargetsByProjectId(Guid projectId) 
        {
            projectReportTemplates = getProjectIndicatorReportTemplatesByProjectId(projectId);

            projectTargets = new List<Target>();

            foreach (var item in projectReportTemplates)
            {
                projectTargets = (from t in db.Targets where t.projectIndicatorReportTemplateId.Equals(item.projectIndicatorReportTemplateId) select t).ToList();
            }
            return projectTargets;
        }
    }
}