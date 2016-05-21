using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModMonitoring.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.Actuals;
using Aims.Models;

namespace Aims.Areas.ModMonitoring.ViewModel
{
    public class IndicatorMonthlyData
    {
        public Project project { get; set; }
        public FinancialYear financialYear { get; set; }
        public List<MonthlyActual> monthlyActuals { get; set; }
        public List<Indicator> indicators { get; set; }
        public List<Disaggregator> disaggregators { get; set; }
        public int? disaggregatorValue { get; set; }
        public MonthlyActual monthlyActual { get; set; }

        private AimsDataContext db = new AimsDataContext();
        
        
        public List<MonthlyActual> getMonthlyActualsByProjectFinancialYear(Guid projectId, Guid financialYearId)
        {
            monthlyActuals = new List<MonthlyActual>();

            monthlyActuals = db.MonthlyActuals.Where(m => m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId)).ToList();

            return monthlyActuals;
        
        }

        public Project getProject(Guid projectId)
        {
        project=new Project();
            project=db.Projects.Find(projectId);
            return project;
        }

        public FinancialYear getFinancialYear(Guid financialYearId)
        {
            financialYear = new FinancialYear();
            financialYear = db.FinancialYears.Find(financialYearId);
            return financialYear;
        }

        public List<Indicator> getIndicatorsByProjectFinancialYear(Guid projectId, Guid financialYearId)
        {
            monthlyActuals = new List<MonthlyActual>();
            indicators = new List<Indicator>();
            monthlyActuals = getMonthlyActualsByProjectFinancialYear(projectId, financialYearId);
            foreach (var item in monthlyActuals)
            {
                Indicator i = new Indicator();
                i = item.IndicatorDisaggregators.Indicators;
                if(!indicators.Contains(i))
                indicators.Add(i);
            }
            indicators.Distinct();
            return indicators;

        }

        public List<Disaggregator> getDisaggregatorByIndicatorId(Guid indicatorId)
        {
            disaggregators = new List<Disaggregator>();
            List<IndicatorDisaggregator> id = new List<IndicatorDisaggregator>();
            id = db.IndicatorDisaggregators.Where(i => i.indicatorId.Equals(indicatorId)).ToList();
            foreach(var item in id)
            {
                Disaggregator d=new Disaggregator();
                d = item.Disaggregators;
                if (!disaggregators.Contains(d))
                {
                    disaggregators.Add(d);
                }
            }

            return disaggregators;
        }

        public MonthlyActual getMonthlyActual(Guid projectId, Guid financialYearId, Guid indicatorId, Guid disaggregatorId)
        {
            monthlyActual = new MonthlyActual();
            
            monthlyActual = db.MonthlyActuals.Where(m => m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId) && m.IndicatorDisaggregators.indicatorId.Equals(indicatorId) && m.IndicatorDisaggregators.disaggregatorId.Equals(disaggregatorId)).FirstOrDefault();

            return monthlyActual;
        
        }
    //    public FinancialYear  financialYear { get; set; }
    //    public Project project { get; set; }
    //    public List<String> months = new List<String>() { "October", "November", "December", "January", "February", "March", "April", "May", "June", "July", "August", "September" };
    //    public Aggregator aggregator { get; set; }
    //    public List<Indicator> indicators = new List<Indicator>();
    //    public List<Disaggregator> disaggregator { get; set; }
    //    public List<float> indicatorValues { get; set; }
    //    public List<DisaggregatorValue> disaggregatorValues { get; set; }
    //    public List<MonthlyActual>  monthlyActuals { get; set; }
    //    private AimsDataContext db = new AimsDataContext();
    //    public List<IndicatorDataSet> indicatorDataSet { get; set; }

    //public List<DisaggregatorValue> getDisaggregatorValues(Guid indicatorId)
    //    {
    //        monthlyActuals = db.MonthlyActuals.Where(m => m.IndicatorDisaggregators.indicatorId.Equals(indicatorId)).ToList();
    //        disaggregatorValues = new List<DisaggregatorValue>();
    //        foreach (var item in monthlyActuals)
    //        {
    //            DisaggregatorValue dv = new DisaggregatorValue();
    //            dv.disaggregator = item.IndicatorDisaggregators.Disaggregators;
    //            dv.month = item.month;
    //            dv.values = item.Indicatorvalue.Value;

    //            disaggregatorValues.Add(dv);
    //        }
            
    //   return disaggregatorValues;
    //    }

    //public List<Indicator> getDataIndicatorsByProjectFinancialYear(Guid Id, Guid financialYearId)
    //{
    //    monthlyActuals = db.MonthlyActuals.Where(m => m.financialYearId.Equals(financialYearId) && m.Id.Equals(Id)).ToList();
    //    indicators = new List<Indicator>();
        
    //    foreach (var ma in monthlyActuals)
    //    {
    //        Indicator i = new Indicator();
    //        i = db.Indicators.Where(id => id.indicatorId.Equals(ma.IndicatorDisaggregators.indicatorId)).FirstOrDefault();
    //        indicators.Add(i);
    //    }
    //    return indicators;
    //}

    //public List<IndicatorDataSet> getIndicatorDataSetByProjectFinancialYear(Guid Id, Guid financialYearId)
    //{
    //    indicators = getDataIndicatorsByProjectFinancialYear(Id, financialYearId);
    //    foreach (var item in indicators)
    //    {
    //        indicatorDataSet = new List<IndicatorDataSet>();
    //        IndicatorDataSet ids = new IndicatorDataSet();
    //        ids.indicator = item;
    //        ids.disaggregatorValues = getDisaggregatorValues(item.indicatorId);
    //        indicatorDataSet.Add(ids);
    //    }
    // return indicatorDataSet;
    //}

    //public Project getProjectById(Guid Id)
    //{
    //    project = db.Projects.Find(Id);

    //    return project;
    //}

    //public FinancialYear getfinancialYearById(Guid financialYearId)
    //{
    //    financialYear = new FinancialYear();
    //    financialYear = db.FinancialYears.Find(financialYearId);
    //    return financialYear;
    //}

    //public List<Indicator> getIndicators(Guid Id, Guid financialYearId)
    //{
    //    indicators = new List<Indicator>();

    //    List<MonthlyActual> ma = db.MonthlyActuals.Where(m => m.financialYearId.Equals(financialYearId) && m.Id.Equals(Id)).ToList();

    //    foreach (var item in ma)
    //    {
    //        Indicator i = new Indicator();
    //        i = item.IndicatorDisaggregators.Indicators;
    //        indicators.Add(i);
    //    }

    //    return indicators;
    //}
    }



}