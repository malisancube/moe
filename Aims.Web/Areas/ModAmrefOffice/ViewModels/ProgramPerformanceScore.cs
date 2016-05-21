using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModReport.ViewModels;
using Aims.Models;
using Aims.Web.Areas.ModProject.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
   public  class ProgramPerformanceScore
    {
        private AimsDataContext db = new AimsDataContext();
        public OfficeProgram officeProgram { get; set; }

        public Project project { get; set; }

        public List<Project> programProjects { get; set; }

        public int programYtdPerformance { get; set; }

        public int projectProgramaticPerformance { get; set; }

        public int projectFinancialPerformance { get; set; }

        public List<Project> projectsNotSubmittedByMonth { get; set; }

        public List<Project> projectsSubmittedByMonth { get; set; }

        public List<Project> projectsApprovedByMonth { get; set;}

        public List<Project> projectsNotApprovedByMonth { get; set; }
        public List<Project> getProgramProjects(Guid officeProgramId)
        {
            programProjects = new List<Project>();

            programProjects = db.ProgramProjects.Where(p => p.officeProgramId == officeProgramId&& p.Projects.endDate>DateTime.Now).Select(p => p.Projects).ToList();

            return programProjects;
        }

        public int getProjectYtdPerformance(Guid projectId)
        {
            ReportUtils ru = new ReportUtils();
            Project project = new Project();
            ProjectReportingSummary prs = new ProjectReportingSummary();
            project = db.Projects.Find(projectId);
            ru.financialYear = ru.getCurrentFinancialYear();
            prs.ProjectYtdSummary = prs.getSummaryReport(projectId, ru.financialYear.Id);
            projectProgramaticPerformance = prs.ProjectYtdSummary.Sum(i => i.monthlyPerformance);
            return projectProgramaticPerformance;
        }
        
        public int getProgramYtdPerformance(Guid officeProgramId)
        {
            int programPerformance=0;
            int totalProjectPerformance = 0;
            List<Project> programProjects = new List<Project>();
            programProjects = getProgramProjects(officeProgramId);
            foreach (var item in programProjects)
            {
                int projectPerformance = getProjectYtdPerformance(item.Id);
                totalProjectPerformance += projectPerformance;
            }

            programPerformance = (int)(totalProjectPerformance / programProjects.Count());

            return programYtdPerformance;
        }

        public List<Project> getProjectSubmittedByMonth(Guid officeProgramId, String month, Guid financialYearId)
        {
            projectsSubmittedByMonth = new List<Project>();
            programProjects = new List<Project>();
            programProjects = getProgramProjects(officeProgramId);

            foreach (var item in programProjects)
            {
                List<Project> pp = new List<Project>();
                pp = db.ProjectIndicatorValues.Where(p => p.projectId == item.Id && p.month.Trim() == month && p.fincancialYearId == financialYearId).Select(p => p.Projects).ToList();
                if (pp.Count() > 0)
                {
                    projectsSubmittedByMonth.Add(item);
                }
            }
            return projectsSubmittedByMonth;
        }

        public List<Project> getProjectsNotSubmittedByMonth(Guid officeProgramId, String month, Guid financialYearId)
        {
            projectsNotSubmittedByMonth = new List<Project>();
            programProjects = new List<Project>();
            programProjects = getProgramProjects(officeProgramId);

            foreach (var item in programProjects)
            {
                List<Project> pp = new List<Project>();
                pp = db.ProjectIndicatorValues.Where(p => p.projectId == item.Id && p.month.Trim() == month && p.fincancialYearId == financialYearId).Select(p => p.Projects).ToList();
                if (pp.Count() <= 0)
                {
                    projectsNotSubmittedByMonth.Add(item);
                }
            }
            return projectsNotSubmittedByMonth;
        }

        public List<Project> getProjectsApprovedByMonth(Guid officeProgramId,String month, Guid financialYearId)
        {
            projectsApprovedByMonth = new List<Project>();
            programProjects = new List<Project>();
            programProjects = getProgramProjects(officeProgramId);

            foreach (var item in programProjects)
            {
                List<Project> pp = new List<Project>();
                pp = db.ProjectIndicatorValues.Where(p => p.projectId == item.Id && p.month.Trim() == month && p.fincancialYearId == financialYearId&&p.approved==true).Select(p => p.Projects).ToList();
                if (pp.Count() <= 0)
                {
                    projectsApprovedByMonth.Add(item);
                }
            }
            return projectsApprovedByMonth;
        }

        public List<Project> getProjectsNotApprovedByMonth(Guid officeProgramId, String month, Guid financialYearId)
        {
            projectsNotApprovedByMonth = new List<Project>();
            programProjects = new List<Project>();
            programProjects = getProgramProjects(officeProgramId);

            foreach (var item in programProjects)
            {
                List<Project> pp = new List<Project>();
                pp = db.ProjectIndicatorValues.Where(p => p.projectId == item.Id && p.month.Trim() == month && p.fincancialYearId == financialYearId && p.approved == false).Select(p => p.Projects).ToList();
                if (pp.Count() <= 0)
                {
                    projectsNotApprovedByMonth.Add(item);
                }
            }
            return projectsNotApprovedByMonth;
        }
    }
}
