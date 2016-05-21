using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModMonitoring.Models.APDIndicatorReport;
using Aims.Models;
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Areas.ModMonitoring.Controllers
{
    public class IndicatorValueController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModMonitoring/IndicatorValue/

        public ActionResult Index(Guid financialYearId, Guid projectId)
        {
            
            return View();
        }

        //
        // GET: /ModMonitoring/IndicatorValue/Details/5

        public ActionResult Details(Guid id)
        {
            IndicatorValue indicatorvalue = db.IndicatorValues.Find(id);
            if (indicatorvalue == null)
            {
                return HttpNotFound();
            }
            return View(indicatorvalue);
        }

        //
        // GET: /ModMonitoring/IndicatorValue/Create

        public ActionResult Create(Guid projectId, Guid financialYearId)
        {

            return View();
        }

        //
        // POST: /ModMonitoring/IndicatorValue/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IndicatorValue indicatorvalue)
        {
            if (ModelState.IsValid)
            {
                indicatorvalue.indicatorValueId = Guid.NewGuid();
                db.IndicatorValues.Add(indicatorvalue);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle", indicatorvalue.projectId);
            return View(indicatorvalue);
        }

        //
        // GET: /ModMonitoring/IndicatorValue/Edit/5

        public ActionResult Edit(Guid id)
        {
            IndicatorValue indicatorvalue = db.IndicatorValues.Find(id);
            if (indicatorvalue == null)
            {
                return HttpNotFound();
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle", indicatorvalue.projectId);
            return View(indicatorvalue);
        }

        //
        // POST: /ModMonitoring/IndicatorValue/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(IndicatorValue indicatorvalue)
        {
            if (ModelState.IsValid)
            {
                db.Entry(indicatorvalue).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle", indicatorvalue.projectId);
            return View(indicatorvalue);
        }

        //
        // GET: /ModMonitoring/IndicatorValue/Delete/5

        public ActionResult Delete(Guid id)
        {
            IndicatorValue indicatorvalue = db.IndicatorValues.Find(id);
            if (indicatorvalue == null)
            {
                return HttpNotFound();
            }
            return View(indicatorvalue);
        }

        //
        // POST: /ModMonitoring/IndicatorValue/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            IndicatorValue indicatorvalue = db.IndicatorValues.Find(id);
            db.IndicatorValues.Remove(indicatorvalue);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}