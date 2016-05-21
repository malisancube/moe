using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.Actuals;
using Aims.Areas.ModMonitoring.Models.Targets;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModMonitoring.ViewModel
{
    public class IndicatorActualSet
    {

        private AimsDataContext db = new AimsDataContext();
        public Aggregator aggregator { get; set; }
        public Guid aggregatorId { get; set; }
        public IndicatorDisaggregator indicatorDisaggregator { get; set; }
        public int? october { get; set; }
        public int? november { get; set; }
        public int? december { get; set; }
        public int? january { get; set; }
        public int? february { get; set; }
        public int? march { get; set; }
        public int? april { get; set; }
        public int? may { get; set; }
        public int? june { get; set; }
        public int? july { get; set; }
        public int? august { get; set; }
        public int? september { get; set; }
        public List<Indicator> indicators { get; set; }

        public List<IndicatorActualSet> getIndicatorActualSetByProjectFy(Guid projectId, Guid financialYearId)
        {
            List<IndicatorActualSet> ias = new List<IndicatorActualSet>();
            List<MonthlyActual> ma = new List<MonthlyActual>();
            ma = db.MonthlyActuals.Where(m => m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId)).ToList();
            List<IndicatorDisaggregator> ids=new List<IndicatorDisaggregator>();
   
            ids=ma.Select(m=>m.IndicatorDisaggregators).Distinct().ToList();
            //October values
            foreach(var item in ids)
            {
                IndicatorActualSet t = new IndicatorActualSet();

                    //get october values
                    t.october = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId) && m.month == "October").Select(m => m.Indicatorvalue).FirstOrDefault();
                    t.aggregatorId = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId) && m.month == "October").Select(m => m.aggregatorId).FirstOrDefault();
                    t.aggregator = db.Aggregators.Find(t.aggregatorId);
                    t.indicatorDisaggregator = db.IndicatorDisaggregators.Find(item.indicatorDisaggregatorId);
                    //get November values
                    t.november = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId) && m.month == "November").Select(m => m.Indicatorvalue).FirstOrDefault();
                
                    //get December values
                    t.december = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId) && m.month == "December").Select(m => m.Indicatorvalue).FirstOrDefault();
                
                    //get January values
                    t.january = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId) && m.month == "January").Select(m => m.Indicatorvalue).FirstOrDefault();
                
                    //get February values
                    t.february = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId) && m.month == "February").Select(m => m.Indicatorvalue).FirstOrDefault();
                
                    //get March values
                    t.march = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId) && m.month == "March").Select(m => m.Indicatorvalue).FirstOrDefault();
                
                    //get April values
                    t.april = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId) && m.month == "April").Select(m => m.Indicatorvalue).FirstOrDefault();
                
                    //get may values
                    t.may = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId) && m.month == "May").Select(m => m.Indicatorvalue).FirstOrDefault();
                
                    //get june values
                    t.june = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId) && m.month == "June").Select(m => m.Indicatorvalue).FirstOrDefault();
                
                    //get july values
                    t.july = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId) && m.month == "July").Select(m => m.Indicatorvalue).FirstOrDefault();
                
                    //get august values
                    t.august = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId) && m.month == "August").Select(m => m.Indicatorvalue).FirstOrDefault();
                
                    //get september values
                    t.september = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId) && m.month == "September").Select(m => m.Indicatorvalue).FirstOrDefault();
                    t.indicators = ma.Where(m => m.indicatorDisaggregatorId.Equals(item.indicatorDisaggregatorId)).Select(m => m.IndicatorDisaggregators.Indicators).ToList();
                    ias.Add(t);
            }

            return ias;
        }

    }
}