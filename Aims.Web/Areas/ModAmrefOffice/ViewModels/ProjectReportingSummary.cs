using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using Aims.Web.Areas.ModMonitoring.Models;
using Aims.Web.Areas.ModProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
    public class ProjectReportingSummary
    {
        private AimsDataContext db = new AimsDataContext();

        public Project project { get; set; }
        public FinancialYear financialYear { get; set; }

        public String month;

        public bool dataPresent = false;

        public int monthlyDataCount;

        public ApproveProjectMonthlyActual approval { get; set; }


        public List<ProjectReportingSummary> getSummaryReport (Guid projectId, Guid financialYearId)
        {
            List<ProjectReportingSummary> prs = new List<ProjectReportingSummary>();
            List<ProjectIndicatorValue> piv = new List<ProjectIndicatorValue>();
           
            for(var i = 0; i < 12; i++)
                        {
                string currentMonth = DateTime.Now.AddMonths(@i).ToString("MMMM");
                piv = db.ProjectIndicatorValues.Where(p => p.projectId == projectId && p.fincancialYearId == financialYearId&& p.month==currentMonth).ToList();
        
                ProjectReportingSummary pr = new ProjectReportingSummary();
                            pr.project = db.Projects.Find(projectId);
                            pr.financialYear = db.FinancialYears.Find(financialYearId);
                pr.month = currentMonth;
                            pr.monthlyDataCount = piv.Where(m => m.month == pr.month).Count();
                pr.approval = db.ApproveProjectMonthlyActuals.Where(mp => mp.projectId == projectId && mp.financialYearId == financialYearId && mp.month == currentMonth).FirstOrDefault();
                if (piv.Count() > 0)
                {
                    pr.dataPresent = true;
                }
                else
                {
                    pr.dataPresent = false;
                }
                prs.Add(pr);
            }

            return prs;
        }

        public bool DataPresent(Guid projectId, Guid financialYearId, String month)
        {
            month.Trim();
            ProjectIndicatorValue piv = new ProjectIndicatorValue();
            piv = db.ProjectIndicatorValues.Where(p => p.projectId == projectId && p.fincancialYearId == financialYearId && p.month.Trim() == month).FirstOrDefault();

            if (piv != null)
            {
                dataPresent = true;
            }
            
            return dataPresent;
        }
    }
}