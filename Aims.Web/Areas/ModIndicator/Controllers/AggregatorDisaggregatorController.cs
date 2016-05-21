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
    public class AggregatorDisaggregatorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModIndicator/AggregatorDisaggregator/

        public ActionResult Index()
        {
            var aggregatordisaggregators = db.AggregatorDisaggregators.Include(a => a.Aggregators).Include(a => a.Disaggregators);
            return View(aggregatordisaggregators.ToList());
        }

        //
        // GET: /ModIndicator/AggregatorDisaggregator/Details/5

        public ActionResult Details(Guid id)
        {
            AggregatorDisaggregator aggregatordisaggregator = db.AggregatorDisaggregators.Find(id);
            if (aggregatordisaggregator == null)
            {
                return HttpNotFound();
            }
            return View(aggregatordisaggregator);
        }

        //
        // GET: /ModIndicator/AggregatorDisaggregator/Create

        public ActionResult Create()
        {
            ViewBag.aggregatorId = new SelectList(db.Aggregators, "aggregatorId", "aggregatorDescription");
            ViewBag.disaggregatorId = new SelectList(db.Disaggregators, "disaggregatorId", "disaggregatorDescription");
            return View();
        }

        //
        // POST: /ModIndicator/AggregatorDisaggregator/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AggregatorDisaggregator aggregatordisaggregator)
        {
            if (ModelState.IsValid)
            {
                aggregatordisaggregator.Id = Guid.NewGuid();
                db.AggregatorDisaggregators.Add(aggregatordisaggregator);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.aggregatorId = new SelectList(db.Aggregators, "aggregatorId", "aggregatorDescription", aggregatordisaggregator.aggregatorId);
            ViewBag.disaggregatorId = new SelectList(db.Disaggregators, "disaggregatorId", "disaggregatorDescription", aggregatordisaggregator.disaggregatorId);
            return View(aggregatordisaggregator);
        }

        //
        // GET: /ModIndicator/AggregatorDisaggregator/Edit/5

        public ActionResult Edit(Guid aggregatorId, Guid disaggregatorId )
        {
            AggregatorDisaggregator aggregatordisaggregator = db.AggregatorDisaggregators.Where(ad=>ad.disaggregatorId.Equals(disaggregatorId)&&ad.aggregatorId.Equals(aggregatorId)).FirstOrDefault();
            if (aggregatordisaggregator == null)
            {
                return HttpNotFound();
            }
            
            return View(aggregatordisaggregator);
        }

        //
        // POST: /ModIndicator/AggregatorDisaggregator/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AggregatorDisaggregator aggregatordisaggregator)
        {
            if (ModelState.IsValid)
            {
                db.Entry(aggregatordisaggregator).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.aggregatorId = new SelectList(db.Aggregators, "aggregatorId", "aggregatorDescription", aggregatordisaggregator.aggregatorId);
            ViewBag.disaggregatorId = new SelectList(db.Disaggregators, "disaggregatorId", "disaggregatorDescription", aggregatordisaggregator.disaggregatorId);
            return View(aggregatordisaggregator);
        }

        //
        // GET: /ModIndicator/AggregatorDisaggregator/Delete/5

        public ActionResult Delete(Guid aggregatorId, Guid disaggregatorId)
        {
            AggregatorDisaggregator aggregatordisaggregator = db.AggregatorDisaggregators.Where(ad => ad.disaggregatorId.Equals(disaggregatorId) && ad.aggregatorId.Equals(aggregatorId)).FirstOrDefault();
            if (aggregatordisaggregator == null)
            {
                return HttpNotFound();
            }
            else
            {
                db.AggregatorDisaggregators.Remove(aggregatordisaggregator);
                db.SaveChanges();
                return RedirectToAction("Index", "Aggregator");
            }
            return View(aggregatordisaggregator);
        }

        //
        // POST: /ModIndicator/AggregatorDisaggregator/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            AggregatorDisaggregator aggregatordisaggregator = db.AggregatorDisaggregators.Find(id);
            db.AggregatorDisaggregators.Remove(aggregatordisaggregator);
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