using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModReport.ViewModels;
using Aims.Models;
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

        public FinancialYear currentfinancialYear { get; set; }

        public int openProjects;

        public int projectsClosedInFy;

        public int projectsClosedLastFy { get; set; }

        public double openProjectsWorth { get; set; }
        public List<OfficeProgram> officePrograms { get; set; }
        public int proposalsToPrc { get; set; }

        public int proposalsAwarded { get; set; }

        public int proposalsRejected { get; set; }

        public double proposalsAwardedWorth { get; set; }

        public int burnRate { get; set; }

        public ReportUtils rutils { get; set; }

        public CountryofficeProgrammeReport OfficePutils { get; set; }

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
            od.proposalsAwarded = (db.ProposalSubmittingOffices.Where(s => s.amrefOfficeId == amrefOfficeId && s.Proposals.ProposalStatuses.proposalStatusName == "SUCCESSFUL")).Count();
            od.proposalsRejected = (db.ProposalSubmittingOffices.Where(s => s.amrefOfficeId == amrefOfficeId && s.Proposals.ProposalStatuses.proposalStatusName == "DECLINED")).Count();

            return od;
        }

        public List<OfficeProgram> getOfficePrograms(Guid officeId)
        {
           officePrograms = new List<OfficeProgram>();
            officePrograms = db.OfficePrograms.Where(p => p.amrefOfficeId == officeId).ToList();

            return (officePrograms);
        }
    }
}