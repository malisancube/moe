namespace Aims.Areas.ModReport.ViewModels
{
    using System;
    using System.Collections.Generic;
    using Aims.Models;
    using ModMonitoring.Models.Actuals;

    public class IndicatorReport : ReportUtils
    {
        private readonly AimsDataContext db = new AimsDataContext();

        public List<MonthlyActual> getAllFinancialYearData(Guid financialYearId)
        {
            var monthlyActuals = new List<MonthlyActual>();
            monthlyActuals = db.MonthlyActuals.Where(m => m.financialYearId.Equals(financialYearId)).ToList();

            return monthlyActuals;
        }

        public List<MonthlyActual> getIndicatorData(Guid indicatorId)
        {
            var monthlyActuals = new List<MonthlyActual>();
            monthlyActuals =
                db.MonthlyActuals.Where(m => m.IndicatorDisaggregators.indicatorId.Equals(indicatorId)).ToList();
            return monthlyActuals;
        }

        public List<MonthlyActual> getFinancialYearIndicatorData(Guid financialYearId, Guid indicatorId)
        {
            var monthlyActuals = new List<MonthlyActual>();
            monthlyActuals =
                db.MonthlyActuals.Where(
                    m =>
                        m.financialYearId.Equals(financialYearId) &&
                        m.IndicatorDisaggregators.indicatorId.Equals(indicatorId)).ToList();
            return monthlyActuals;
        }

        public List<MonthlyActual> getProjectFinancialYearIndicatorData(Guid projectId, Guid financialYearId,
            Guid indicatorId)
        {
            var monthlyActuals = new List<MonthlyActual>();
            monthlyActuals =
                db.MonthlyActuals.Where(
                    m =>
                        m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId) &&
                        m.IndicatorDisaggregators.indicatorId.Equals(indicatorId)).ToList();
            return monthlyActuals;
        }

        public List<MonthlyActual> getProjectFinancialYear(Guid projectId, Guid financialYearId)
        {
            var monthlyActual = new List<MonthlyActual>();
            monthlyActual =
                db.MonthlyActuals.Where(m => m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId))
                    .ToList();

            return monthlyActual;
        }

        public List<MonthlyActual> getProjectIndicatorData(Guid projectId, Guid indicatorId)
        {
            var monthlyActual = new List<MonthlyActual>();

            monthlyActual =
                db.MonthlyActuals.Where(
                    m => m.projectId.Equals(projectId) && m.IndicatorDisaggregators.indicatorId.Equals(indicatorId))
                    .ToList();

            return monthlyActual;
        }

        public List<MonthlyActual> getProjectData(Guid projectId)
        {
            var monthlyActual = new List<MonthlyActual>();
            monthlyActual = db.MonthlyActuals.Where(m => m.projectId.Equals(projectId)).ToList();
            return monthlyActual;
        }

        public bool indicatorHasData(Guid indicatorId)
        {
            var hasData = false;
            MonthlyActual ma =
                db.MonthlyActuals.Where(m => m.IndicatorDisaggregators.indicatorId.Equals(indicatorId)).FirstOrDefault();

            if (ma != null)
            {
                hasData = true;
            }

            return hasData;
        }
    }
}