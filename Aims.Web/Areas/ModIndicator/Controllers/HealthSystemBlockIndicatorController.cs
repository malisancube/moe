using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModIndicator.Models;
using Aims.Models;

namespace Aims.Areas.ModIndicator.Controllers
{ 
    public class HealthSystemBlockIndicatorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModIndicator/HealthSystemBlockIndicator/

        public ViewResult Index()
        {
            var healthsystemblockindicators = db.HealthSystemBlockIndicators.Include(h => h.Indicators).Include(h => h.HealthSystemBlocks).Include(h => h.IndicatorTypes);
            return View(healthsystemblockindicators.ToList());
        }

        //
        // GET: /ModIndicator/HealthSystemBlockIndicator/Details/5

        public ViewResult Details(Guid id)
        {
            HealthSystemBlockIndicator healthsystemblockindicator = db.HealthSystemBlockIndicators.Find(id);
            return View(healthsystemblockindicator);
        }

        //
        // GET: /ModIndicator/HealthSystemBlockIndicator/Create

        public ActionResult Create()
        {
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName");
            ViewBag.healthSystemBlockId = new SelectList(db.HealthSystemBlocks, "healthSystemBlockId", "healthSystemBlockName");
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName");
            return View();
        } 

        //
        // POST: /ModIndicator/HealthSystemBlockIndicator/Create

        [HttpPost]
        public ActionResult Create(HealthSystemBlockIndicator healthsystemblockindicator)
        {
            if (ModelState.IsValid)
            {
                healthsystemblockindicator.healthSystemBlockIndicatorId = Guid.NewGuid();
                db.HealthSystemBlockIndicators.Add(healthsystemblockindicator);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", healthsystemblockindicator.indicatorId);
            ViewBag.healthSystemBlockId = new SelectList(db.HealthSystemBlocks, "healthSystemBlockId", "healthSystemBlockName", healthsystemblockindicator.healthSystemBlockId);
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", healthsystemblockindicator.indicatorTypeId);
            return View(healthsystemblockindicator);
        }
        
        //
        // GET: /ModIndicator/HealthSystemBlockIndicator/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            HealthSystemBlockIndicator healthsystemblockindicator = db.HealthSystemBlockIndicators.Find(id);
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", healthsystemblockindicator.indicatorId);
            ViewBag.healthSystemBlockId = new SelectList(db.HealthSystemBlocks, "healthSystemBlockId", "healthSystemBlockName", healthsystemblockindicator.healthSystemBlockId);
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", healthsystemblockindicator.indicatorTypeId);
            return View(healthsystemblockindicator);
        }

        //
        // POST: /ModIndicator/HealthSystemBlockIndicator/Edit/5

        [HttpPost]
        public ActionResult Edit(HealthSystemBlockIndicator healthsystemblockindicator)
        {
            if (ModelState.IsValid)
            {
                db.Entry(healthsystemblockindicator).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", healthsystemblockindicator.indicatorId);
            ViewBag.healthSystemBlockId = new SelectList(db.HealthSystemBlocks, "healthSystemBlockId", "healthSystemBlockName", healthsystemblockindicator.healthSystemBlockId);
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", healthsystemblockindicator.indicatorTypeId);
            return View(healthsystemblockindicator);
        }

        //
        // GET: /ModIndicator/HealthSystemBlockIndicator/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            HealthSystemBlockIndicator healthsystemblockindicator = db.HealthSystemBlockIndicators.Find(id);
            return View(healthsystemblockindicator);
        }

        //
        // POST: /ModIndicator/HealthSystemBlockIndicator/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            HealthSystemBlockIndicator healthsystemblockindicator = db.HealthSystemBlockIndicators.Find(id);
            db.HealthSystemBlockIndicators.Remove(healthsystemblockindicator);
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