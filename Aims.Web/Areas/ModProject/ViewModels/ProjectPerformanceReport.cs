using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.Targets;
using Aims.Areas.ModMonitoring.ViewModel;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using Aims.Web.Areas.ModMonitoring.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Web.Areas.ModProject.ViewModels
{
    public class ProjectPerformanceReport
    {
        private AimsDataContext db = new AimsDataContext();
        public Project project { get; set; }

        public FinancialYear financialYear { get; set; }

        public Indicator indicator { get; set; }

        public MonthlyTarget monthlyTarget { get; set; }

        public List<ProjectIndicatorValue> projectIndicatorValue { get; set; }

        public int target;
        public int actual = 0;

        public int percentAchievedByIndicator { get; set; }

        public int ytdAchievedByIndicator;

        public int projectYtdAchieved;

        public int projectMonthlyAchievement;

        public int getIndicatorPercentAchieved(Guid projectId, Guid indicatorId, Guid financialYearId, String month)
        {
            project = new Project();
            project = db.Projects.Find(projectId);
            monthlyTarget = new MonthlyTarget();
            monthlyTarget = db.MonthlyTargets.Where(i => i.projectId == projectId && i.indicatorId == indicatorId && i.fincancialYearId == financialYearId).FirstOrDefault();
            if (monthlyTarget != null)
            {
                if(monthlyTarget.October.HasValue)
                {
                    target  = target + (int)monthlyTarget.October;
                }
                if (monthlyTarget.November.HasValue)
                {
                    target = target + (int)monthlyTarget.November;
                }
                if (monthlyTarget.December.HasValue)
                {
                    target = target + (int)monthlyTarget.December;
                }
                if (monthlyTarget.January.HasValue)
                {
                    target = target + (int)monthlyTarget.January;
                }
                if (monthlyTarget.February.HasValue)
                {
                    target = target + (int)monthlyTarget.February;
                }
                if (monthlyTarget.March.HasValue)
                {
                    target = target + (int)monthlyTarget.March;
                }
                if (monthlyTarget.April.HasValue)
                {
                    target = target + (int)monthlyTarget.April;
                }
                if (monthlyTarget.May.HasValue)
                {
                    target = target + (int)monthlyTarget.May;
                }
                if (monthlyTarget.June.HasValue)
                {
                    target = target + (int)monthlyTarget.June;
                }
                if (monthlyTarget.July.HasValue)
                {
                    target = target + (int)monthlyTarget.July;
                }
                if (monthlyTarget.August.HasValue)
                {
                    target = target + (int)monthlyTarget.August;
                }
                if (monthlyTarget.September.HasValue)
                {
                    target = target + (int)monthlyTarget.September;
                }
                projectIndicatorValue = new List<ProjectIndicatorValue>();
                projectIndicatorValue = db.ProjectIndicatorValues.Where(v => v.projectId == projectId && v.indicatorId == indicatorId && v.fincancialYearId == financialYearId && v.month.Trim()==month.Trim()).ToList();

                

                foreach (var item in projectIndicatorValue)
                {
                    item.Projects = db.Projects.Find(projectId);
                    item.Disaggregators = JsonConvert.DeserializeObject<List<DisaggregatorSet>>(item.DisaggregatorValue);
                   // actual += Int32.Parse(item.ActualValue);

                    foreach (var val in item.Disaggregators)
                    {
                        if (val.ActualValue == null)
                        {
                            actual = 0;
                        }
                        else
                        {
                            int number;
                            if (int.TryParse(val.ActualValue, out number))
                            {
                                actual += number;
                            }
                      //  actual += Int32.Parse(val.ActualValue);
                        }
                    }
                }
                if (target == 0)
                {
                    target = 1;
                }
                double rawpercent = Math.Round(((100.0*actual)/target));
                percentAchievedByIndicator =(int)rawpercent ;
            }
            else
            {
                percentAchievedByIndicator = 0;
            }
            return percentAchievedByIndicator;
        }

        public int getIndicatorYtdAchieved(Guid projectId, Guid indicatorId, Guid financialYearId)
        {
            project = new Project();
            project = db.Projects.Find(projectId);
            monthlyTarget = new MonthlyTarget();
            monthlyTarget = db.MonthlyTargets.Where(i => i.projectId == projectId && i.indicatorId == indicatorId && i.fincancialYearId == financialYearId).FirstOrDefault();
            if (monthlyTarget != null)
            {
                if (monthlyTarget.October.HasValue)
                {
                    target = target + (int)monthlyTarget.October;
                }
                if (monthlyTarget.November.HasValue)
                {
                    target = target + (int)monthlyTarget.November;
                }
                if (monthlyTarget.December.HasValue)
                {
                    target = target + (int)monthlyTarget.December;
                }
                if (monthlyTarget.January.HasValue)
                {
                    target = target + (int)monthlyTarget.January;
                }
                if (monthlyTarget.February.HasValue)
                {
                    target = target + (int)monthlyTarget.February;
                }
                if (monthlyTarget.March.HasValue)
                {
                    target = target + (int)monthlyTarget.March;
                }
                if (monthlyTarget.April.HasValue)
                {
                    target = target + (int)monthlyTarget.April;
                }
                if (monthlyTarget.May.HasValue)
                {
                    target = target + (int)monthlyTarget.May;
                }
                if (monthlyTarget.June.HasValue)
                {
                    target = target + (int)monthlyTarget.June;
                }
                if (monthlyTarget.July.HasValue)
                {
                    target = target + (int)monthlyTarget.July;
                }
                if (monthlyTarget.August.HasValue)
                {
                    target = target + (int)monthlyTarget.August;
                }
                if (monthlyTarget.September.HasValue)
                {
                    target = target + (int)monthlyTarget.September;
                }
                projectIndicatorValue = new List<ProjectIndicatorValue>();
                projectIndicatorValue = db.ProjectIndicatorValues.Where(v => v.projectId == projectId && v.indicatorId == indicatorId && v.fincancialYearId == financialYearId).ToList();



                foreach (var item in projectIndicatorValue)
                {
                    item.Projects = db.Projects.Find(projectId);
                    item.Disaggregators = JsonConvert.DeserializeObject<List<DisaggregatorSet>>(item.DisaggregatorValue);
                    // actual += Int32.Parse(item.ActualValue);

                    foreach (var val in item.Disaggregators)
                    {
                        actual += Int32.Parse(val.ActualValue);
                    }
                }
                if (target == 0)
                {
                    target = 1;
                }
                double rawpercent = Math.Round(((100.0 * actual) / target));
                ytdAchievedByIndicator = (int)rawpercent;
            }
            else
            {
                ytdAchievedByIndicator = 0;
            }
            return ytdAchievedByIndicator;
        }


        public int getProjectYtdAchieved(Guid projectId, Guid financialYearId)
        {
            List<ProjectIndicator> projectIndicators = new List<ProjectIndicator>();
            projectIndicators = db.ProjectIndicators.Where(p => p.projectId == projectId).ToList();
            List<int> indicatorPerformance = new List<int>();

            foreach (var item in projectIndicators)
            {
                int performance = getIndicatorYtdAchieved(projectId, item.Id, financialYearId);
                indicatorPerformance.Add(performance);
            }
            if ((int)indicatorPerformance.Count() == 0)
            {
                projectYtdAchieved = 0;
            }
            else
            { 
            projectYtdAchieved = (int)indicatorPerformance.Average();
            }
            return projectYtdAchieved;
        }

        public int getProjectMonthlyAchieved(Guid projectId, Guid financialYearId, String month)
        {

            List<ProjectIndicator> projectIndicators = new List<ProjectIndicator>();
            projectIndicators = db.ProjectIndicators.Where(p => p.projectId == projectId).ToList();
            List<int> indicatorPerformance = new List<int>();

            foreach (var item in projectIndicators)
            {
                int performance = getIndicatorPercentAchieved(projectId, item.Id, financialYearId, month);
                indicatorPerformance.Add(performance);
            }

            projectMonthlyAchievement = (int)indicatorPerformance.Average();

            return projectMonthlyAchievement;
        }
    }
}
