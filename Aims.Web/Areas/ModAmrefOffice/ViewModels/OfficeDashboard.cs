using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModReport.ViewModels;
using Aims.Models;
using Aims.Web.Areas.ModMonitoring.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
    public class OfficeDashboard
    {
       private AimsDataContext db = new AimsDataContext();
        public AmrefOffice office { get; set; }

        public List<Project> openProjectsList { get; set; }

       
        public List<Project> closedProjectsList { get; set; }

        public FinancialYear currentfinancialYear { get; set; }

        public int openProjects;

        public int projectsClosedInFy;

        public int projectsClosedLastFy { get; set; }

        public double openProjectsWorth { get; set; }
        public List<OfficeProgram> officePrograms { get; set; }
        public int proposalsToPrc { get; set; }

        public List<Project> projectsWithUpdatesCurrentMonth { get; set; }

        public List<Project> projectsWithNoUpdatesCurrentMonth { get; set; }

        public int proposalsAwarded { get; set; }

        public int proposalsRejected { get; set; }

        public double proposalsAwardedWorth { get; set; }

        public int burnRate { get; set; }

        public ReportUtils rutils { get; set; }

        public CountryofficeProgrammeReport OfficePutils { get; set; }


        public List<Project> getOpenProjectsList(Guid officeId)
        {

            openProjectsList = new List<Project>();
            CountryofficeProgrammeReport cop = new CountryofficeProgrammeReport();
            cop.financialYear = cop.getCurrentFinancialYear();
            openProjectsList = cop.getOpenProjectsInCurrentFinancialYear(cop.financialYear.Id, officeId);

            return openProjectsList;
        }

        public List<Project> getClosedProjectsList(Guid officeId)
        {
            closedProjectsList = new List<Project>();
            CountryofficeProgrammeReport cop = new CountryofficeProgrammeReport();
            cop.financialYear = cop.getCurrentFinancialYear();
            FinancialYear fy = new FinancialYear();
            fy = cop.getCurrentFinancialYear();
            closedProjectsList = OfficePutils.projectsEndedInFinancialYear(fy.Id, officeId);

            return closedProjectsList;

        }
        public OfficeDashboard getDashboardValues(Guid amrefOfficeId)
        {
            rutils = new ReportUtils();
            OfficePutils = new CountryofficeProgrammeReport();
            OfficeDashboard od = new OfficeDashboard();
            od.office = db.AmrefOffices.Find(amrefOfficeId);
            od.currentfinancialYear = new FinancialYear();
            od.currentfinancialYear = rutils.getCurrentFinancialYear();
            Guid financialYearId = od.currentfinancialYear.Id;
            od.openProjects = OfficePutils.getOpenProjectsInCurrentFinancialYear(od.currentfinancialYear.Id, od.office.Id).Count();
            od.projectsClosedInFy = OfficePutils.projectsEndedInFinancialYear(financialYearId, amrefOfficeId).Count();
            od.projectsClosedLastFy = OfficePutils.projectsListEndedInPreviousFy(financialYearId, amrefOfficeId).Count();
            od.proposalsToPrc = (db.ProposalSubmittingOffices.Where(s => s.amrefOfficeId == amrefOfficeId && s.Proposals.fincancialYearId==od.currentfinancialYear.Id)).Count();
            od.proposalsAwarded = (db.ProposalSubmittingOffices.Where(s => s.amrefOfficeId == amrefOfficeId && s.Proposals.fincancialYearId==od.currentfinancialYear.Id && s.Proposals.ProposalStatuses.proposalStatusName == "SUCCESSFUL")).Count();
            od.proposalsRejected = (db.ProposalSubmittingOffices.Where(s => s.amrefOfficeId == amrefOfficeId && s.Proposals.fincancialYearId==od.currentfinancialYear.Id && s.Proposals.ProposalStatuses.proposalStatusName == "DECLINED")).Count();

            return od;
        }

        public List<Project> getProjectsWithUpdatesCurrentMonth(Guid officeId)
        {
            projectsWithUpdatesCurrentMonth = new List<Project>();

            CountryofficeProgrammeReport copt = new CountryofficeProgrammeReport();
            copt.financialYear = copt.getCurrentFinancialYear();
            List<Project> openProjects = new List<Project>();
            openProjects = copt.getOpenProjectsInCurrentFinancialYear(copt.financialYear.Id, officeId);
            String month = DateTime.Now.ToString("MMM");

            foreach (var item in openProjects)
            {
                List<ProjectIndicatorValue> piv = new List<ProjectIndicatorValue>();
                piv = db.ProjectIndicatorValues.Where(p => p.projectId == item.Id && p.month.Trim() == month.Trim()&&p.fincancialYearId==copt.financialYear.Id).ToList();

                if (piv.Count() > 0)
                {
                    projectsWithUpdatesCurrentMonth.Add(item);
                }
            }

            projectsWithUpdatesCurrentMonth.Distinct();

            return projectsWithUpdatesCurrentMonth;
        }

        public List<Project> getProjectsWithNoUpdatesCurrentMonth(Guid officeId)
        {
            projectsWithNoUpdatesCurrentMonth = new List<Project>();

            CountryofficeProgrammeReport copt = new CountryofficeProgrammeReport();
            copt.financialYear = copt.getCurrentFinancialYear();
            List<Project> openProjects = new List<Project>();
            openProjects = copt.getOpenProjectsInCurrentFinancialYear(copt.financialYear.Id, officeId);
            String month = DateTime.Now.ToString("MMM");

            foreach (var item in openProjects)
            {
                List<ProjectIndicatorValue> piv = new List<ProjectIndicatorValue>();
                piv = db.ProjectIndicatorValues.Where(p => p.projectId == item.Id && p.month.Trim() == month.Trim() && p.fincancialYearId == copt.financialYear.Id).ToList();

                if (piv.Count() <= 0)
                {
                    projectsWithNoUpdatesCurrentMonth.Add(item);
                }
            }

            
                projectsWithNoUpdatesCurrentMonth.Distinct();


            return projectsWithNoUpdatesCurrentMonth;
        }
        public List<OfficeProgram> getOfficePrograms(Guid officeId)
        {
           officePrograms = new List<OfficeProgram>();
            officePrograms = db.OfficePrograms.Where(p => p.amrefOfficeId == officeId).ToList();

            return (officePrograms);
        }
    }
}