using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModMonitoring.Models.Actuals;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModReport.ViewModels
{
    public class IndicatorReport:ReportUtils
    {
        private AimsDataContext db=new AimsDataContext();
        
        public List<MonthlyActual> getAllFinancialYearData(Guid financialYearId)
        {
            List<MonthlyActual> monthlyActuals = new List<MonthlyActual>();
            monthlyActuals=db.MonthlyActuals.Where(m=>m.financialYearId.Equals(financialYearId)).ToList();

            return monthlyActuals;
        }

        public List<MonthlyActual> getIndicatorData(Guid indicatorId)
        {
            List<MonthlyActual> monthlyActuals = new List<MonthlyActual>();
            monthlyActuals = db.MonthlyActuals.Where(m => m.IndicatorDisaggregators.indicatorId.Equals(indicatorId)).ToList();
            return monthlyActuals;
        }

        public List<MonthlyActual> getFinancialYearIndicatorData(Guid financialYearId, Guid indicatorId)
        {
            List<MonthlyActual> monthlyActuals = new List<MonthlyActual>();
            monthlyActuals = db.MonthlyActuals.Where(m => m.financialYearId.Equals(financialYearId) && m.IndicatorDisaggregators.indicatorId.Equals(indicatorId)).ToList();
            return monthlyActuals;
        }

        public List<MonthlyActual> getProjectFinancialYearIndicatorData(Guid projectId, Guid financialYearId, Guid indicatorId)
        {
            List<MonthlyActual> monthlyActuals = new List<MonthlyActual>();
            monthlyActuals = db.MonthlyActuals.Where(m => m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId) && m.IndicatorDisaggregators.indicatorId.Equals(indicatorId)).ToList();
            return monthlyActuals;
        }

        public List<MonthlyActual> getProjectFinancialYear(Guid projectId, Guid financialYearId)
        {
            List<MonthlyActual> monthlyActual = new List<MonthlyActual>();
            monthlyActual = db.MonthlyActuals.Where(m => m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId)).ToList();

            return monthlyActual;
        }

        public List<MonthlyActual> getProjectIndicatorData(Guid projectId, Guid indicatorId)
        {
            List<MonthlyActual> monthlyActual = new List<MonthlyActual>();

            monthlyActual = db.MonthlyActuals.Where(m => m.projectId.Equals(projectId) && m.IndicatorDisaggregators.indicatorId.Equals(indicatorId)).ToList();

            return monthlyActual;
        
        }

        public List<MonthlyActual> getProjectData(Guid projectId)
        {
            List<MonthlyActual> monthlyActual = new List<MonthlyActual>();
            monthlyActual = db.MonthlyActuals.Where(m => m.projectId.Equals(projectId)).ToList();
            return monthlyActual;
        }

        public bool indicatorHasData(Guid indicatorId)
        {

            bool hasData = false;
            MonthlyActual ma = db.MonthlyActuals.Where(m => m.IndicatorDisaggregators.indicatorId.Equals(indicatorId)).FirstOrDefault();

            if (ma != null)
            {
                hasData = true;
            }

            return hasData;
        
        }
    }
}