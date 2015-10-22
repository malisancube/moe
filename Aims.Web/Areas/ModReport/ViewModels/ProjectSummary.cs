namespace Aims.Areas.ModReport.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using Aims.Models;
    using Indicators;
    using ModBusinessPlan.Models;
    using ModIndicator.Models;
    using ModMonitoring.Models.Actuals;
    using ModMonitoring.Models.Targets;
    using ModProject.Models;

    public class ProjectSummary
    {
        private readonly AimsDataContext db = new AimsDataContext();

        private List<MonthlyActual> projectMonthlyActuals { get; set; }
        private List<FinancialYear> financialYears { get; set; }
        private FinancialYear currentFinancialYear { get; set; }
        private List<Indicator> projectIndicators { get; set; }
        private Project project { get; set; }
        private List<IndicatorPerformanceComparator> performanceComparator { get; set; }

        public ProjectSummary indicatorPerformanceTrend(Guid projectId, List<Guid> financialYearId, List<String> month)
        {
            var ps = new ProjectSummary();
            ps.projectMonthlyActuals = new List<MonthlyActual>();

            foreach (var item in financialYearId)
            {
                var fy = new FinancialYear();
                fy = db.FinancialYears.Find(item);
                ps.financialYears.Add(fy);
            }
            foreach (var item in financialYearId)
            {
                var ma = new List<MonthlyActual>();
                ma =
                    db.MonthlyActuals.Where(p => p.projectId.Equals(projectId) && p.financialYearId.Equals(item))
                        .ToList();
                if (ma != null)
                {
                    ps.projectMonthlyActuals.AddRange(ma);
                }
            }
            ps.projectIndicators =
                ps.projectMonthlyActuals.Select(p => p.IndicatorDisaggregators.Indicators).Distinct().ToList();
            return ps;
        }


        public int? getIndicatorValuePerFy(Guid projectId, Guid indicatorId, Guid financialYearId)
        {
            int? indicatorSum;

            indicatorSum =
                db.MonthlyActuals.Where(
                    m =>
                        m.IndicatorDisaggregators.indicatorId.Equals(indicatorId) &&
                        m.financialYearId.Equals(financialYearId) && m.projectId.Equals(projectId))
                    .Sum(m => m.Indicatorvalue);

            return indicatorSum;
        }

        public IndicatorPerformanceComparator annualProjectIndicatorPerformance(Guid projectId, Guid financialYearId,
            Guid indicatorId)

        {
            var annualPerformance = new IndicatorPerformanceComparator();
            var target = new List<MonthlyTarget>();
            int? sumTarget = new int();
            annualPerformance.indicator = db.Indicators.Find(indicatorId);
            annualPerformance.actual =
                db.MonthlyActuals.Where(
                    m =>
                        m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId) &&
                        m.IndicatorDisaggregators.indicatorId.Equals(indicatorId)).Sum(m => m.Indicatorvalue);
            target =
                db.MonthlyTargets.Where(
                    t =>
                        t.projectId.Equals(projectId) && t.fincancialYearId.Equals(financialYearId) &&
                        t.indicatorId.Equals(indicatorId)).ToList();
            foreach (var item in target)
            {
                int? sumOfMonths = item.October + item.November + item.December + item.January + item.February +
                                   item.March + item.April + item.May + item.June + item.July + item.August +
                                   item.September;
                sumTarget += sumOfMonths;
            }
            annualPerformance.target = sumTarget;
            if (annualPerformance.target == 0)
            {
                annualPerformance.percentagePerformance = ((annualPerformance.actual/1)*100).Value;
            }
            else
            {
                annualPerformance.percentagePerformance =
                    ((annualPerformance.actual/annualPerformance.target)*100).Value;
            }
            return annualPerformance;
        }

        public IndicatorPerformanceComparator MonthlyProjectIndicatorPerformance(Guid projectId, Guid financialYearId,
            Guid indicatorId, String month)
        {
            var annualPerformance = new IndicatorPerformanceComparator();
            var target = new List<MonthlyTarget>();
            int? sumTarget = new int();
            annualPerformance.indicator = db.Indicators.Find(indicatorId);
            annualPerformance.actual =
                db.MonthlyActuals.Where(
                    m =>
                        m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId) &&
                        m.IndicatorDisaggregators.indicatorId.Equals(indicatorId) && m.month == month)
                    .Sum(m => m.Indicatorvalue);

            target =
                db.MonthlyTargets.Where(
                    t =>
                        t.projectId.Equals(projectId) && t.fincancialYearId.Equals(financialYearId) &&
                        t.indicatorId.Equals(indicatorId)).ToList();
            foreach (var item in target)
            {
                int? monthSum = new int();
                if (month == "October")
                {
                    monthSum = item.October;
                    sumTarget += monthSum;
                }
                else if (month == "November")
                {
                    monthSum = item.November;
                    sumTarget += monthSum;
                }

                else if (month == "December")
                {
                    monthSum = item.December;
                    sumTarget += monthSum;
                }
                else if (month == "January")
                {
                    monthSum = item.January;
                    sumTarget += monthSum;
                }
                else if (month == "February")
                {
                    monthSum = item.February;
                    sumTarget += monthSum;
                }
                else if (month == "March")
                {
                    monthSum = item.March;
                    sumTarget += monthSum;
                }
                else if (month == "April")
                {
                    monthSum = item.April;
                    sumTarget += monthSum;
                }
                else if (month == "May")
                {
                    monthSum = item.May;
                    sumTarget += monthSum;
                }
                else if (month == "June")
                {
                    monthSum = item.June;
                    sumTarget += monthSum;
                }
                else if (month == "July")
                {
                    monthSum = item.July;
                    sumTarget += monthSum;
                }
                else if (month == "August")
                {
                    monthSum = item.August;
                    sumTarget += monthSum;
                }
                else if (month == "September")
                {
                    monthSum = item.September;
                    sumTarget += monthSum;
                }
            }
            annualPerformance.target = sumTarget;
            if (annualPerformance.target == 0)
            {
                annualPerformance.percentagePerformance = ((annualPerformance.actual/1)*100).Value;
            }
            else
            {
                annualPerformance.percentagePerformance =
                    ((annualPerformance.actual/annualPerformance.target)*100).Value;
            }
            return annualPerformance;
        }

        public List<IndicatorPerformanceComparator> annnualProjectIndicatorTrend(Guid projectId,
            List<Guid> financialYearId, Guid indicatorId)
        {
            var indicatorComparators = new List<IndicatorPerformanceComparator>();
            foreach (var item in financialYearId)
            {
                var ip = new IndicatorPerformanceComparator();
                ip = annualProjectIndicatorPerformance(projectId, item, indicatorId);
                indicatorComparators.Add(ip);
            }

            return indicatorComparators;
        }

        public List<IndicatorPerformanceComparatorByMonth> monthlyProjectIndicatorTrend(Guid projectId,
            Guid financialYearId, Guid indicatorId)
        {
            var monthlyComparator = new List<IndicatorPerformanceComparatorByMonth>();

            var months = new Collection<String>();
            months.Add("October");
            months.Add("November");
            months.Add("December");
            months.Add("January");
            months.Add("February");
            months.Add("March");
            months.Add("April");
            months.Add("May");
            months.Add("June");
            months.Add("July");
            months.Add("August");
            months.Add("September");

            foreach (var month in months)
            {
                var ipe = new IndicatorPerformanceComparatorByMonth();
                var ic = new IndicatorPerformanceComparator();
                ic = MonthlyProjectIndicatorPerformance(projectId, financialYearId, indicatorId, month);
                ipe.month = month;
                ipe.actual = ic.actual;
                ipe.target = ic.target;
                ipe.indicator = db.Indicators.Find(indicatorId);
                ipe.percentagePerformance = ic.percentagePerformance;
                if (ipe != null)
                {
                    monthlyComparator.Add(ipe);
                }
            }
            return monthlyComparator;
        }
    }
}