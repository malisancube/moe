using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModReport.Models;
using Aims.Areas.ModReport.ViewModels;
using Aims.Models;
using Aims.Web.Areas.ModMonitoring.Models;
using Aims.Web.Areas.ModProject.Models;
using Aims.Web.Areas.ModProject.ViewModels;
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

        public List<ProjectReportingSummary> ProjectYtdSummary { get; set; }
        public ApproveProjectMonthlyActual approval { get; set; }

        public int monthlyPerformance;
        public int ytdPerformance;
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
                pr.monthlyPerformance = pr.getMonthlyPercentPerformance(projectId, financialYearId, currentMonth);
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


        public int getMonthlyPercentPerformance(Guid projectId, Guid financialYearId, String month)
        {

            ProjectPerformanceReport prpt = new ProjectPerformanceReport();
            
            List<ProjectIndicatorValue> piv = new List<ProjectIndicatorValue>();
            piv=db.ProjectIndicatorValues.Where(m => m.projectId == projectId && m.fincancialYearId == financialYearId && m.month.Trim() == month).ToList();

            List<int> achievement=new List<int>();

            if (piv.Count() > 0)
            {
                foreach (var item in piv)
                {
                    int percent;

                    percent = prpt.getIndicatorPercentAchieved(projectId, item.indicatorId, financialYearId,month);
                    achievement.Add(percent);

                }

                monthlyPerformance = (int)achievement.Average();
            }
            else
            {
                monthlyPerformance = 0;
            }
            return monthlyPerformance;
        }


        public int getYtdPerformance(Guid projectId, Guid financialYearId)
        {
            ProjectPerformanceReport prpt = new ProjectPerformanceReport();

            List<ProjectIndicatorValue> piv = new List<ProjectIndicatorValue>();
            piv = db.ProjectIndicatorValues.Where(m => m.projectId == projectId && m.fincancialYearId == financialYearId && m.month.Trim() == month).ToList();

            List<int> achievement = new List<int>();

            if (piv.Count() > 0)
            {
                foreach (var item in piv)
                {
                    int percent;

                    percent = prpt.getIndicatorYtdAchieved(projectId, item.indicatorId, financialYearId);
                    achievement.Add(percent);

                }

                ytdPerformance = (int)achievement.Average();
            }
            else
            {
                ytdPerformance = 0;
            }
            return ytdPerformance;

        }
    }
}