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
    public class StrategicDirectionIndicatorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModIndicator/StrategicDirectionIndicator/

        public ActionResult Index(Guid ? strategicDirectionId)
        {
            var strategicdirectionindicators = db.StrategicDirectionIndicators.Include(s => s.Indicators).Include(s => s.StrategicDirections);
            if (strategicDirectionId != null)
            {
                strategicdirectionindicators = db.StrategicDirectionIndicators.Where(sd => sd.strategicDirectionId == strategicDirectionId).Include(s => s.Indicators).Include(s => s.StrategicDirections);
            }
            return View(strategicdirectionindicators.ToList());
        }
        public ActionResult IndicatorList(Guid strategicDirectionIndicatorId)
        {
            var indicators = db.StrategicDirectionIndicators.Where(sd => sd.strategicDirectionIndicatorId == strategicDirectionIndicatorId).ToList();
            return View(indicators);
        }
        //
        // GET: /ModIndicator/StrategicDirectionIndicator/Details/5

        public ActionResult Details(Guid id )
        {
            StrategicDirectionIndicator strategicdirectionindicator = db.StrategicDirectionIndicators.Find(id);
            if (strategicdirectionindicator == null)
            {
                return HttpNotFound();
            }
            return View(strategicdirectionindicator);
        }

        //
        // GET: /ModIndicator/StrategicDirectionIndicator/Create

        public ActionResult Create()
        {
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName");
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName");
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName");
            return View();
        }

        //
        // POST: /ModIndicator/StrategicDirectionIndicator/Create

        [HttpPost]
      
        public ActionResult Create(StrategicDirectionIndicator strategicdirectionindicator)
        {
            if (ModelState.IsValid)
            {
                strategicdirectionindicator.strategicDirectionIndicatorId = Guid.NewGuid();
                db.StrategicDirectionIndicators.Add(strategicdirectionindicator);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", strategicdirectionindicator.indicatorId);
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName", strategicdirectionindicator.strategicDirectionId);
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", strategicdirectionindicator.indicatorTypeId);
            return View(strategicdirectionindicator);
        }

        //
        // GET: /ModIndicator/StrategicDirectionIndicator/Edit/5

        public ActionResult Edit(Guid id )
        {
            StrategicDirectionIndicator strategicdirectionindicator = db.StrategicDirectionIndicators.Find(id);
            if (strategicdirectionindicator == null)
            {
                return HttpNotFound();
            }
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", strategicdirectionindicator.indicatorId);
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName", strategicdirectionindicator.strategicDirectionId);
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", strategicdirectionindicator.indicatorTypeId);
            return View(strategicdirectionindicator);
        }

        //
        // POST: /ModIndicator/StrategicDirectionIndicator/Edit/5

        [HttpPost]
  
        public ActionResult Edit(StrategicDirectionIndicator strategicdirectionindicator)
        {
            if (ModelState.IsValid)
            {
                db.Entry(strategicdirectionindicator).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", strategicdirectionindicator.indicatorId);
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName", strategicdirectionindicator.strategicDirectionId);
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", strategicdirectionindicator.indicatorTypeId);
            return View(strategicdirectionindicator);
        }

        //
        // GET: /ModIndicator/StrategicDirectionIndicator/Delete/5

        public ActionResult Delete(Guid id )
        {
            StrategicDirectionIndicator strategicdirectionindicator = db.StrategicDirectionIndicators.Find(id);
            if (strategicdirectionindicator == null)
            {
                return HttpNotFound();
            }
            return View(strategicdirectionindicator);
        }

        //
        // POST: /ModIndicator/StrategicDirectionIndicator/Delete/5

        [HttpPost, ActionName("Delete")]
   
        public ActionResult DeleteConfirmed(Guid id)
        {
            StrategicDirectionIndicator strategicdirectionindicator = db.StrategicDirectionIndicators.Find(id);
            db.StrategicDirectionIndicators.Remove(strategicdirectionindicator);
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