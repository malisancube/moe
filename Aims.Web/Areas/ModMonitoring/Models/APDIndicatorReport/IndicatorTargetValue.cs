using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModMonitoring.Models.APDIndicatorReport
{
    public class 
        
        IndicatorTargetValue
    {
        private AimsDataContext db =new AimsDataContext();
       
       //public List<IndicatorTarget> targetsWithValues{get;set;}
       //public List<IndicatorTarget> targetWithoutValues { get; set; }
       //public List<IndicatorValue> valuesWithTargets { get; set; }
       //public List<IndicatorValue> valuesWithoutTargets { get; set; }
       public List<IndicatorTarget> indicatorTargets { get; set; }
       public List<IndicatorValue> indicatorValues { get; set; }
       public List<String> indicators { get; set; }
       public Project project { get; set; }
       public FinancialYear financialYear { get; set; }
    
       public List<IndicatorTarget> getIndicatorTargets(Guid projectId, string financialYearId)
       {
           indicatorTargets = new List<IndicatorTarget>();
           FinancialYear fy=db.FinancialYears.Where(f=>f.financialYearName.Equals(financialYearId)).FirstOrDefault();
           indicatorTargets = db.IndicatorTargets.Where(t => t.projectId.Equals(projectId) && t.financialYearId.Equals(fy.financialYearName)).ToList();

           return indicatorTargets;
       }

       public List<IndicatorValue> getIndicatorValues(Guid projectId, string financialYearId)
       {
           indicatorValues = new List<IndicatorValue>();
           FinancialYear fy = db.FinancialYears.Where(f => f.financialYearName.Equals(financialYearId)).FirstOrDefault();
           indicatorValues = db.IndicatorValues.Where(i => i.projectId.Equals(projectId) && i.financialYearId.Equals(fy.financialYearName)).ToList();

           return indicatorValues;
       
       }

       public List<String> getIndicators(Guid projectId, string financialYearId)
       {
           indicatorTargets = new List<IndicatorTarget>();
           indicatorTargets=getIndicatorTargets(projectId, financialYearId);
           indicatorValues = new List<IndicatorValue>();
           indicatorValues = getIndicatorValues(projectId, financialYearId);

           indicators = new List<String>();

           foreach (var item in indicatorTargets)
           {
               if (!indicators.Contains(item.indicator))
               {
                   indicators.Add(item.indicator);
               }
           }
           foreach (var item in indicatorValues)
           {
               if (!indicators.Contains(item.indicator))
               {
                   indicators.Add(item.indicator);
               }
           }
           return indicators;
       
       }
        




        //public List<IndicatorTarget> getTargetsWithValues(Guid projectId, string financialYear)
        //{
        //    targetsWithValues = new List<IndicatorTarget>();
        //    FinancialYear fy=new FinancialYear();
        //    fy = db.FinancialYears.Where(f => f.financialYearName.Equals(financialYear)).FirstOrDefault();
            
        //    List<IndicatorValue> indicatorValues = new List<IndicatorValue>();
        //    indicatorValues = db.IndicatorValues.Where(t => t.Id.Equals(Id) && t.financialYearId.Equals(fy.financialYearName)).ToList();


        //    foreach(var item in indicatorValues)
        //    {
        //        List<IndicatorTarget> it=new List<IndicatorTarget>();
        //        it=db.IndicatorTargets.Where(i=>i.indicator.Equals(item.indicator)&&i.quarter.Equals(item.quarter)&&i.Id.Equals(Id)&&i.financialYearId.Equals(fy.financialYearName)).ToList();
        //        targetsWithValues.AddRange(it);
        //    }
            
        //    return targetsWithValues;
        //}

        //public List<IndicatorValue> getValuesWithTargets(Guid Id, string financialYearId)
        //{
        //    valuesWithTargets = new List<IndicatorValue>();
        //    FinancialYear fy = new FinancialYear();

        //    List<IndicatorTarget> indicatorTargets = db.IndicatorTargets.Where(v => v.Id.Equals(Id) && v.financialYearId.Equals(fy.financialYearName)).ToList();

        //    foreach (var item in indicatorTargets)
        //    {
        //        List<IndicatorValue> iv = new List<IndicatorValue>();
        //        iv = db.IndicatorValues.Where(i => i.Id.Equals(Id) && i.financialYearId.Equals(fy.financialYearName) && i.indicator.Equals(item.indicator) && i.quarter.Equals(item.quarter)).ToList();
        //        valuesWithTargets.AddRange(iv);
        //    }

        //    return valuesWithTargets;
        //}

        //public List<IndicatorTarget> getTargetsWithoutValues(Guid Id, string financialYearId)

        //{
        //    targetWithoutValues = new List<IndicatorTarget>();
        //    FinancialYear fy = new FinancialYear();
        //    fy = db.FinancialYears.Where(f => f.financialYearName.Equals(financialYearId)).FirstOrDefault();
        //    List<IndicatorValue> iv = new List<IndicatorValue>();

        //    iv = db.IndicatorValues.Where(v => v.Id.Equals(Id) && v.financialYearId.Equals(fy.financialYearName)).ToList();

        //    foreach (var item in iv)
        //    {
        //        List<IndicatorTarget> i = new List<IndicatorTarget>();

        //        i = db.IndicatorTargets.Where(t => t.quarter.Equals(item.quarter) &&t.Id.Equals(Id) && t.financialYearId.Equals(fy.financialYearName)).ToList();
        //        foreach (var item2 in i)
        //        {
        //            if (!item2.indicator.Equals(item.indicator))
        //            {
        //                targetWithoutValues.Add(item2);
        //            }
                
        //        }
            
        //    }
           

        //    return targetWithoutValues;
        

        //}

        //public List<IndicatorValue> getValuesWithoutTargets(Guid Id, string financialYearId)
        //{
        //    FinancialYear fy = new FinancialYear();
        //    valuesWithoutTargets = new List<IndicatorValue>();
        //    fy = db.FinancialYears.Where(f => f.financialYearName.Equals(financialYearId)).FirstOrDefault();
        //    List<IndicatorTarget> it = new List<IndicatorTarget>();
        //    it = db.IndicatorTargets.Where(i => i.Id.Equals(Id) && i.financialYearId.Equals(fy.financialYearName)).ToList();

        //    foreach (var item in it)
        //    {
        //        List<IndicatorValue> v = new List<IndicatorValue>();

        //        v = db.IndicatorValues.Where(i => i.quarter.Equals(item.quarter) && i.Id.Equals(Id) && i.financialYearId.Equals(fy.financialYearName)).ToList();
        //        foreach (var item2 in v)
        //        {
        //            if (!item2.indicator.Equals(item.indicator))
        //            {
        //                valuesWithoutTargets.Add(item2);
        //            }
        //        }
        //    }

        //    return valuesWithoutTargets;

        //}




    }
}
