using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModMonitoring.Models.APDIndicatorReport;
using Aims.Models;

namespace Aims.Areas.ModMonitoring.Controllers
{
    public class IndicatorTargetController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModMonitoring/IndicatorTarget/

        public ActionResult Index()
        {
            var indicatortargets = db.IndicatorTargets.Include(i => i.Projects);
            return View(indicatortargets.ToList());
        }

        //
        // GET: /ModMonitoring/IndicatorTarget/Details/5

        public ActionResult Details(Guid id )
        {
            IndicatorTarget indicatortarget = db.IndicatorTargets.Find(id);
            if (indicatortarget == null)
            {
                return HttpNotFound();
            }
            return View(indicatortarget);
        }

        //
        // GET: /ModMonitoring/IndicatorTarget/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle");
            return View();
        }

        //
        // POST: /ModMonitoring/IndicatorTarget/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IndicatorTarget indicatortarget)
        {
            if (ModelState.IsValid)
            {
                indicatortarget.indicatorTargetId = Guid.NewGuid();
                db.IndicatorTargets.Add(indicatortarget);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle", indicatortarget.projectId);
            return View(indicatortarget);
        }

        //
        // GET: /ModMonitoring/IndicatorTarget/Edit/5

        public ActionResult Edit(Guid id)
        {
            IndicatorTarget indicatortarget = db.IndicatorTargets.Find(id);
            if (indicatortarget == null)
            {
                return HttpNotFound();
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle", indicatortarget.projectId);
            return View(indicatortarget);
        }

        //
        // POST: /ModMonitoring/IndicatorTarget/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(IndicatorTarget indicatortarget)
        {
            if (ModelState.IsValid)
            {
                db.Entry(indicatortarget).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle", indicatortarget.projectId);
            return View(indicatortarget);
        }

        //
        // GET: /ModMonitoring/IndicatorTarget/Delete/5

        public ActionResult Delete(Guid id)
        {
            IndicatorTarget indicatortarget = db.IndicatorTargets.Find(id);
            if (indicatortarget == null)
            {
                return HttpNotFound();
            }
            return View(indicatortarget);
        }

        //
        // POST: /ModMonitoring/IndicatorTarget/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            IndicatorTarget indicatortarget = db.IndicatorTargets.Find(id);
            db.IndicatorTargets.Remove(indicatortarget);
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