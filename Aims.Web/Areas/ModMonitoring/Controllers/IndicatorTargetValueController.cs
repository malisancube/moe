using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModMonitoring.Models.APDIndicatorReport;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;

namespace Aims.Areas.ModMonitoring.Controllers
{
    public class IndicatorTargetValueController : AimsController
    {
        //
        // GET: /ModMonitoring/IndicatorTargetValue/
        AimsDataContext db = new AimsDataContext();


        public ActionResult Index(Guid projectId, Guid financialYearId)
        {
            IndicatorTargetValue itv= new IndicatorTargetValue();
            FinancialYear fy=new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            itv.financialYear = fy;
            itv.project = new Project();
            itv.project = db.Projects.Find(projectId);

          itv.indicatorTargets=db.IndicatorTargets.Where(t=>t.financialYearId.Equals(fy.financialYearName)&&t.projectId.Equals(projectId)).ToList();
          itv.indicatorValues=db.IndicatorValues.Where(t=>t.financialYearId.Equals(fy.financialYearName)&&t.projectId.Equals(projectId)).ToList();
            return View(itv);
        }

        //
        // GET: /ModMonitoring/IndicatorTargetValue/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModMonitoring/IndicatorTargetValue/Create

        public ActionResult Create(Guid projectId, Guid financialYearId)
        {
            IndicatorTargetValue itv = new IndicatorTargetValue();
            FinancialYear fy = db.FinancialYears.Find(financialYearId);
            //itv.targetsWithValues = itv.getTargetsWithValues(Id, fy.financialYearName);
            //itv.targetWithoutValues = itv.getTargetsWithoutValues(Id, fy.financialYearName);
            //itv.valuesWithTargets = itv.getValuesWithTargets(Id, fy.financialYearName);
            //itv.valuesWithoutTargets = itv.getValuesWithoutTargets(Id, fy.financialYearName);
            itv.indicatorTargets = itv.getIndicatorTargets(projectId, fy.financialYearName);
            itv.indicatorValues = itv.getIndicatorValues(projectId, fy.financialYearName);
            itv.indicators = itv.getIndicators(projectId, fy.financialYearName);
            itv.financialYear = new FinancialYear();
            itv.project = new Project();
            itv.project = db.Projects.Find(projectId);
            itv.financialYear = db.FinancialYears.Find(financialYearId);
            return View(itv);
        }

        //
        // POST: /ModMonitoring/IndicatorTargetValue/Create

        [HttpPost]
        public ActionResult Create(String financialYearId, Guid projectId, List<String> indicator, List<int>quarter, List<int>men, List<int>women, List<int>boys, List<int>girls, List<int>other)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /ModMonitoring/IndicatorTargetValue/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModMonitoring/IndicatorTargetValue/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /ModMonitoring/IndicatorTargetValue/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModMonitoring/IndicatorTargetValue/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
