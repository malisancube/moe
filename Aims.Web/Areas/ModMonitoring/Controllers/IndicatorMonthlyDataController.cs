using Aims.Areas.ModMonitoring.ViewModel;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;

namespace Aims.Areas.ModMonitoring.Controllers
{
    public class IndicatorMonthlyDataController : AimsController
    {
        //
        // GET: /ModMonitoring/IndicatorMonthlyData/
        //public AimsDataContext db = new AimsDataContext();

        public ActionResult Index(Guid projectId, Guid  financialYearId)
        {
            IndicatorMonthlyData imd = new IndicatorMonthlyData();

            imd.monthlyActuals = imd.getMonthlyActualsByProjectFinancialYear(projectId, financialYearId);
            imd.project = imd.getProject(projectId);
            imd.financialYear = imd.getFinancialYear(financialYearId);
            imd.indicators = imd.getIndicatorsByProjectFinancialYear(projectId, financialYearId);
            return View(imd);
        }

        //
        // GET: /ModMonitoring/IndicatorMonthlyData/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModMonitoring/IndicatorMonthlyData/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModMonitoring/IndicatorMonthlyData/Create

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
        // GET: /ModMonitoring/IndicatorMonthlyData/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModMonitoring/IndicatorMonthlyData/Edit/5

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
        // GET: /ModMonitoring/IndicatorMonthlyData/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModMonitoring/IndicatorMonthlyData/Delete/5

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
