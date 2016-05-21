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
    public class IndicatorActualSetController : AimsController
    {
        //
        // GET: /ModMonitoring/IndicatorActualSet/
        private AimsDataContext db = new AimsDataContext();
        public ActionResult Index(Guid projectId, Guid financialYearId)
        {
            List<IndicatorActualSet> ias = new List<IndicatorActualSet>();
            IndicatorActualSet s=new IndicatorActualSet();
           // ias = s.createIndicatorActualSet(Id, financialYearId);
            return View(ias);
        }

        //
        // GET: /ModMonitoring/IndicatorActualSet/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModMonitoring/IndicatorActualSet/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModMonitoring/IndicatorActualSet/Create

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
        // GET: /ModMonitoring/IndicatorActualSet/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModMonitoring/IndicatorActualSet/Edit/5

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
        // GET: /ModMonitoring/IndicatorActualSet/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModMonitoring/IndicatorActualSet/Delete/5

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
