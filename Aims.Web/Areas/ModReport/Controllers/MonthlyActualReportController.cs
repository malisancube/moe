using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.Actuals;
using Aims.Areas.ModMonitoring.ViewModel;
using Aims.Areas.ModReport.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;

namespace Aims.Areas.ModReport.Controllers
{
    public class MonthlyActualReportController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        //
        // GET: /ModReport/MonthlyActualReport/

        public ActionResult monthlyActualReportByDisaggregators(Guid financialYearId)
        {
            FinancialYear fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            List<IndicatorDisaggregator> ind = new List<IndicatorDisaggregator>();
            List<IndicatorMonthlyActual> ima = new List<IndicatorMonthlyActual>();
            List<MonthlyActual> ma = new List<MonthlyActual>();
            List<Disaggregator> disa = new List<Disaggregator>();
            List<ItemCount> ic = new List<ItemCount>();

            ind = (from i in db.MonthlyActuals where i.financialYearId.Equals(financialYearId) select i.IndicatorDisaggregators).Distinct().ToList();

            foreach (var item in ind)
            {
                Disaggregator dg = new Disaggregator();
            }

            return View(ic);
        }

        //
        // GET: /ModReport/MonthlyActualReport/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModReport/MonthlyActualReport/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModReport/MonthlyActualReport/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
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
        // GET: /ModReport/MonthlyActualReport/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/MonthlyActualReport/Edit/5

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
        // GET: /ModReport/MonthlyActualReport/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/MonthlyActualReport/Delete/5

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
