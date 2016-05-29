using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModProposal.Models;
using Aims.Models;
using Aims.Web.Areas.ModAmrefOffice.Models;
using Aims.Web.Areas.ModProject.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
    public class ProgramDashboard
    {
        private AimsDataContext db = new AimsDataContext();

        public List<ProgramProposal> programProposals { get; set; }

        public List<ProgramProject>  programProjects { get; set; }

        public List<Project> missingProjectReports { get; set; }

        public List<Proposal> pipelineProposals { get; set; }
        public ProjectReportingSummary projectReportingSummary { get; set; }

        public FinancialYear financialYear { get; set; }
        public ProgramDashboard getProgramDashboard(Guid officeProgramId)
        {
            ProgramDashboard pd = new ProgramDashboard();

            pd.programProjects = db.ProgramProjects.Where(p => p.officeProgramId == officeProgramId).ToList();
            pd.programProposals = db.ProgramProposals.Where(p => p.officeProgramId == officeProgramId).ToList();

            return pd;
        }


        public ProjectReportingSummary getProjectMonthlyPerformance(Guid projectId, Guid financialYearId, String month)
        {
            
            ProjectReportingSummary pr = new ProjectReportingSummary();
            
            pr.monthlyPerformance = pr.getMonthlyPercentPerformance(projectId, financialYearId, month);
            return pr;
        }

        public int getProjectYtdPerformance(Guid projectId, Guid financialYearId)
        {
            ProjectReportingSummary pr = new ProjectReportingSummary();
            pr.getYtdPerformance(projectId, financialYearId);
            List<ProjectReportingSummary> prs = new List<ProjectReportingSummary>();
            prs = pr.getSummaryReport(projectId, financialYearId);
            int performance = prs.Sum(s => s.monthlyPerformance);
            return performance;
        }

       
        public List<ProgramProject> getProgramProjects(Guid officeProgramId)
        {
            programProjects = new List<ProgramProject>();

            programProjects = db.ProgramProjects.Where(p => p.officeProgramId == officeProgramId).ToList();
            programProjects.OrderBy(p => p.Projects.projectShortTitle);
            return programProjects;
        }
    }
}