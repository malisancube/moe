using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Models;
using Aims.Areas.ModMonitoring.Models.Targets;
using Aims.Areas.ModMonitoring.Models.Actuals;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.ViewModel;
using Aims.Areas.ModMonitoring.Models.ProjectReportTool;
using Aims.Areas.ModMonitoring.Models.IndicatorReports;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Web.Areas.ModMonitoring.ViewModel;

namespace Aims.Areas.ModMonitoring.ViewModel
{
    public class IndicatorMonthlyActual
    {
        private AimsDataContext db = new AimsDataContext();

        public DoubleDisaggregator doubleDisaggegator { get; set; }
        public List<MonthlyTarget> MonthlyTargets = new List<MonthlyTarget>();
        public Project project;
        public Guid projectId;
        public Guid financialYearId;
        public FinancialYear financialYear;
        public List<MonthlyActual> MonthlyActuals  {get;set;}
        public List<String> months = new List<String>() { "October", "November", "December", "January", "February", "March", "April", "May", "June", "July", "August", "September" };
        public List<Indicator> Indicators = new List<Indicator>();
        public IEnumerable<ProjectIndicatorReportTemplate> projectTemplates { get; set; }
        public List<IndicatorAggregator> indicatorAggregator { get; set; }
        public List<AggregatorDisaggregator> aggregatorDisaggregator { get; set; }
        public Guid indicatorDisaggregatorId { get; set; }
        public List<Disaggregator> disaggregators { get; set; }
        public IndicatorDisaggregator indicatorDisaggregator { get; set; }
        public List<Indicator> MonthlyActualIndicators { get; set; }
        public MonthlyActual monthlyActual = new MonthlyActual();

        public List<MonthlyTarget>  getMonthlyTargets(Guid projectId, Guid financialYearId) 
        {

            MonthlyTargets = (from mt in db.MonthlyTargets where mt.projectId.Equals(projectId) && mt.fincancialYearId.Equals(financialYearId) select mt).ToList();

            return MonthlyTargets;
        }


        public Boolean indicatorHasTargetAndActual(Guid indicatorId, Guid projectId, Guid financialYearId)
        {
            bool confirm = new bool();
            MonthlyActual ma = new MonthlyActual();
            MonthlyTarget mt = new MonthlyTarget();
            mt = db.MonthlyTargets.Where(m => m.indicatorId.Equals(indicatorId) && m.projectId.Equals(projectId) && m.fincancialYearId.Equals(financialYearId)).FirstOrDefault();
            ma = db.MonthlyActuals.Where(m => m.IndicatorDisaggregators.indicatorId.Equals(indicatorId) && m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId)).FirstOrDefault();
            if (mt != null && ma != null)
            {
                confirm = true;
            }
            else
                confirm = false;
            return confirm;
        }


        public Boolean indicatorHasTargetonly(Guid indicatorId, Guid projectId, Guid financialYearId)
        {
            bool confirm = new bool();
            MonthlyActual ma = new MonthlyActual();
            MonthlyTarget mt = new MonthlyTarget();
            mt = db.MonthlyTargets.Where(m => m.indicatorId.Equals(indicatorId) && m.projectId.Equals(projectId) && m.fincancialYearId.Equals(financialYearId)).FirstOrDefault();
            ma = db.MonthlyActuals.Where(m => m.IndicatorDisaggregators.indicatorId.Equals(indicatorId) && m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId)).FirstOrDefault();
            if (mt != null && ma == null)
            {
                confirm = true;
            }
            else
                confirm = false;
            return confirm;
        }



        public void createIndicatorDefaultAggregator(Guid indicatorId)
        {
            IndicatorAggregator ia = new IndicatorAggregator();
            Aggregator a = new Aggregator();
            a = db.Aggregators.Where(g => g.aggregatorDescription.Equals("APD-Gender")).FirstOrDefault();
            ia.indicatorAggregatorId = Guid.NewGuid();
            ia.indicatorId = indicatorId;
            ia.aggregatorId = a.Id;
            db.IndicatorAggregators.Add(ia);
            db.SaveChanges();

            List<AggregatorDisaggregator> d = new List<AggregatorDisaggregator>();
            d = db.AggregatorDisaggregators.Where(ad => ad.aggregatorId.Equals(a.Id)).ToList();
            foreach (var item in d)
            {
                IndicatorDisaggregator ida = new IndicatorDisaggregator();
                ida.indicatorDisaggregatorId = Guid.NewGuid();
                ida.indicatorId = indicatorId;
                ida.disaggregatorId = item.disaggregatorId;
                db.IndicatorDisaggregators.Add(ida);
                db.SaveChanges();
            }

        }

        public MonthlyActual getMonthlyActualValue(Guid projectId, Guid financialYearId, Guid indicatorId, Guid disaggregatorId, String month)
        {
           
            
            MonthlyActual ma = new MonthlyActual();
            IndicatorDisaggregator ids = new IndicatorDisaggregator();
            ids = db.IndicatorDisaggregators.Where(i => i.indicatorId.Equals(indicatorId) && i.disaggregatorId.Equals(disaggregatorId)).FirstOrDefault();
            ma = db.MonthlyActuals.Where(m => m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId) && m.indicatorDisaggregatorId.Equals(ids.indicatorDisaggregatorId) && m.month.Equals(month)).FirstOrDefault();

            if (ma == null)
            {
                if (ids.Equals(null))
                {
                    ids = new IndicatorDisaggregator();
                    ids.indicatorDisaggregatorId = Guid.NewGuid();
                    ids.disaggregatorId = disaggregatorId;
                    ids.indicatorId = indicatorId;
                    db.IndicatorDisaggregators.Add(ids);
                    db.SaveChanges();
                }
                ma = new MonthlyActual();
                ma.indicatorDisaggregatorId = db.IndicatorDisaggregators.Where(d => d.indicatorId.Equals(indicatorId) && d.disaggregatorId.Equals(disaggregatorId)).FirstOrDefault().indicatorDisaggregatorId;
                ma.aggregatorId = db.IndicatorAggregators.Where(a => a.indicatorId.Equals(indicatorId)).FirstOrDefault().aggregatorId;
                ma.projectId = projectId;
                ma.financialYearId = financialYearId;
                ma.month = month;
                
            }
            
            return ma;
        }

        public Boolean checkIndicatorAggregator(Guid indicatorId)
        {
            bool confirm = new bool();
            IndicatorAggregator ia = new IndicatorAggregator();
            ia = db.IndicatorAggregators.Where(a => a.indicatorId.Equals(indicatorId)).FirstOrDefault();

            if (ia != null)
            {
                confirm = true;
            }

            else
                confirm = false;

            return confirm;
        
        }


        public Boolean indicatorHasActualOnly(Guid indicatorId, Guid projectId, Guid financialYearId)
        {
            bool confirm = new bool();
            MonthlyActual ma = new MonthlyActual();
            MonthlyTarget mt = new MonthlyTarget();
            mt = db.MonthlyTargets.Where(m => m.indicatorId.Equals(indicatorId) && m.projectId.Equals(projectId) && m.fincancialYearId.Equals(financialYearId)).FirstOrDefault();
            ma = db.MonthlyActuals.Where(m => m.IndicatorDisaggregators.indicatorId.Equals(indicatorId) && m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId)).FirstOrDefault();
            if (mt == null && ma != null)
            {
                confirm = true;
            }
            else
                confirm = false;
            return confirm;
        }



        public Guid getIndicatorDisaggregator(Guid disaggregatorId, Guid indicatorId)
        {
            indicatorDisaggregatorId = (from ids in db.IndicatorDisaggregators where ids.disaggregatorId.Equals(disaggregatorId) && ids.indicatorId.Equals(indicatorId) select ids.indicatorDisaggregatorId).FirstOrDefault();
        return indicatorDisaggregatorId;
        }

        public List<Indicator> getMonthlyActualIndicators(Guid projectId, Guid financialYearId)

        {
            MonthlyActualIndicators = new List<Indicator>();
            MonthlyTargets = new List<MonthlyTarget>();
            MonthlyTargets = getMonthlyTargets(projectId, financialYearId);
            List<Indicator> actualOnlyIndicator = new List<Indicator>();
            List<Indicator> MonthlyTargetIndicators = new List<Indicator>();
            List<Indicator> AggregatorIndicators = new List<Indicator>();
            AggregatorIndicators = (from ia in db.IndicatorAggregators where ia.Aggregators.aggregatorDescription.Equals("APD-Gender") select ia.Indicators).ToList();
            foreach (var item in MonthlyTargets)
            {
                Indicator i = new Indicator();
                i = db.Indicators.Find(item.indicatorId);
                MonthlyTargetIndicators.Add(i);
            }
            actualOnlyIndicator = (from m in db.MonthlyActuals where m.financialYearId.Equals(financialYearId) && m.projectId.Equals(projectId) select m.IndicatorDisaggregators.Indicators).Distinct().ToList();
            MonthlyActualIndicators.AddRange(actualOnlyIndicator);
            MonthlyActualIndicators.AddRange(MonthlyTargetIndicators);

            MonthlyActualIndicators.Distinct();

            
            return MonthlyActualIndicators;
        }


        public IndicatorDisaggregator getIndicatorDisaggregators(Guid indicatorId, Guid disaggregatorId)
        {
            indicatorDisaggregator = new IndicatorDisaggregator();
            indicatorDisaggregator=db.IndicatorDisaggregators.Where(d => d.disaggregatorId.Equals(disaggregatorId) && d.indicatorId.Equals(indicatorId)).FirstOrDefault();
            return indicatorDisaggregator;
        }
        public List<AggregatorDisaggregator> getAggregatorDisaggregator(Guid aggregatorId)
        {
            aggregatorDisaggregator = (from ad in db.AggregatorDisaggregators where ad.aggregatorId.Equals(aggregatorId) select ad).ToList();

            return aggregatorDisaggregator;
        }


        public List<IndicatorAggregator> getIndicatorAggregator(Guid IndicatorId)
        {
            indicatorAggregator = (from ia in db.IndicatorAggregators where ia.indicatorId.Equals(IndicatorId) select ia).ToList();

            return indicatorAggregator;
        }
        
        public IEnumerable<ProjectIndicatorReportTemplate> getProjectTemplates(Guid projectId)
        {
            projectTemplates = (from pir in db.ProjectIndicatorReportTemplates where pir.projectId == projectId select pir);
            return projectTemplates;
        }
        public List<Indicator> getProjectIndicators(Guid projectId)
        {
            List<IndicatorReportTemplate> pirt = new List<IndicatorReportTemplate>();
            List<Indicator> globalIndicators = new List<Indicator>();
            globalIndicators = db.Indicators.Where(i => i.globalUse == true).ToList();
            pirt = (from p in db.ProjectIndicatorReportTemplates where p.projectId.Equals(projectId) select p.IndicatorReportTemplates).ToList();

            if (pirt != null)
            {
                foreach (var item in pirt)
                {
                    var rti = db.ReportTemplateIndicators.Where(r => r.indicatorReportTemplateId == item.indicatorReportTemplateId).Select(r => r.Indicators).ToList();
                    foreach (var rt in rti)
                    {
                        Indicators.Add(rt);
                    }
                }

            }
            else if (pirt == null)
            {
                List<MonthlyActual> pri = db.MonthlyActuals.Where(m => m.financialYearId.Equals(financialYearId) && m.projectId.Equals(projectId)).Distinct().ToList();
                List<MonthlyTarget> pti = db.MonthlyTargets.Where(t => t.fincancialYearId.Equals(financialYearId) && t.projectId.Equals(projectId)).Distinct().ToList();

                List<Indicator> i=new List<Indicator>();    
                foreach (var item in pri)
                {
                    i.Add(item.IndicatorDisaggregators.Indicators);
                }
                List<Indicator> projectIndicators = new List<Indicator>();
                projectIndicators = (from ind in db.ProjectIndicators where ind.projectId.Equals(projectId) select ind.Indicators).Distinct().ToList();

                i.Distinct();
                Indicators.AddRange(i);
                foreach (var item in Indicators)
                {
                    if (!projectIndicators.Contains(item))
                    { 
                        ProjectIndicator pi=new ProjectIndicator();
                        pi.Id=Guid.NewGuid();
                        pi.indicatorId=pi.indicatorId;
                        pi.projectId=projectId;
                        pi.indicatorTypeId=db.IndicatorTypes.Where(y=>y.indicatorTypeName.Equals("Output")).FirstOrDefault().indicatorTypeId;

                        db.ProjectIndicators.Add(pi);
                        db.SaveChanges();
                    }
                }
            }

            Indicators = new List<Indicator>();
            Indicators = (from ip in db.ProjectIndicators where ip.projectId.Equals(projectId) select ip.Indicators).Distinct().ToList();
            foreach (var item in globalIndicators)
            {
                if (!Indicators.Contains(item))
                {
                    Indicators.Add(item);
                }
            }
            return Indicators;
        }


        public void setIndicatorTargets(Guid projectId, Guid financialYearId)
        {
            List<Indicator> tempIndicator = new List<Indicator>();
            MonthlyTargets = db.MonthlyTargets.Where(m => m.projectId==projectId && m.fincancialYearId == financialYearId).ToList();

            foreach (var i in MonthlyTargets)
            {
                tempIndicator.AddRange(i.Indicators);
            }
            Indicators.AddRange(tempIndicator.Distinct());
        }

        public List<MonthlyActual> getMonthlyActuals(Guid projectId, Guid financialYearId)
        {
            MonthlyActuals = db.MonthlyActuals.Where(m => m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId)).ToList();
            return MonthlyActuals;
        }

        public List<Disaggregator> getIndicatorDisaggregators(Guid indicatorId)
        {
            disaggregators = new List<Disaggregator>();
            disaggregators = (from d in db.IndicatorDisaggregators where d.indicatorId.Equals(indicatorId) select d.Disaggregators).ToList();

            return disaggregators;
        }
    }
}