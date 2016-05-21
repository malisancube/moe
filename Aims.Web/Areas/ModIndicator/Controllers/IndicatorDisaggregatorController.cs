using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using Aims.ViewModel;

namespace Aims.Areas.ModIndicator.Controllers
{
    public class IndicatorDisaggregatorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModIndicator/IndicatorDisaggregator/

        public ActionResult Index()
        {
            var indicatordisaggregators = db.IndicatorDisaggregators.Include(i => i.Indicators).Include(i => i.Disaggregators);
            return View(indicatordisaggregators.ToList());
        }

        //
        // GET: /ModIndicator/IndicatorDisaggregator/Details/5

        public ActionResult Details(Guid id)
        {
            IndicatorDisaggregator indicatordisaggregator = db.IndicatorDisaggregators.Find(id);
            if (indicatordisaggregator == null)
            {
                return HttpNotFound();
            }
            return View(indicatordisaggregator);
        }

        //
        // GET: /ModIndicator/IndicatorDisaggregator/Create

        public ActionResult Create()
        {

            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                TempData["Authorised"] = "Please access this module through Indicator Profile";
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not authorised to access this resource";
                return View();
            }
        }

        //
        // POST: /ModIndicator/IndicatorDisaggregator/Create

        [HttpPost]

        public ActionResult Create(IndicatorDisaggregator indicatordisaggregator, String disaggregatorId)
        {
            if (ModelState.IsValid)
            {
                indicatordisaggregator.indicatorDisaggregatorId = Guid.NewGuid();
               // indicatordisaggregator.disaggregatorId = indicatordisaggregator.setdisaggregatorId();
                db.IndicatorDisaggregators.Add(indicatordisaggregator);
                db.SaveChanges();
                return RedirectToAction("Edit", "IndicatorDetail", new { indicatorId = indicatordisaggregator.indicatorId });

                /*indicatordisaggregator.disaggregatorId = indicatordisaggregator.setdisaggregatorId(disaggregatorId);
                indicatordisaggregator.indicatorDisaggregatorId = Guid.NewGuid();
                db.IndicatorDisaggregators.Add(indicatordisaggregator);
                db.SaveChanges();
                return RedirectToAction("Edit", "IndicatorDetail", new { indicatorId = indicatordisaggregator.indicatorId });*/
            }

            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", indicatordisaggregator.indicatorId);
            ViewBag.disaggregatorId = new SelectList(db.Disaggregators, "disaggregatorId", "disaggregatorDescription", indicatordisaggregator.disaggregatorId);
            return View(indicatordisaggregator);
        }

        //
        // GET: /ModIndicator/IndicatorDisaggregator/Edit/5

        public ActionResult Edit(Guid id)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                TempData["Authorised"] = "Please access this module through Indicator Profile";
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not authorised to access this resource";
                return View();
            }
        }

        //
        // POST: /ModIndicator/IndicatorDisaggregator/Edit/5

        [HttpPost]

        public ActionResult Edit(IndicatorDisaggregator indicatordisaggregator)
        {
            if (ModelState.IsValid)
            {
                db.Entry(indicatordisaggregator).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "IndicatorDetail", new { indicatorId = indicatordisaggregator.indicatorId });
            }
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", indicatordisaggregator.indicatorId);
            ViewBag.disaggregatorId = new SelectList(db.Disaggregators, "disaggregatorId", "disaggregatorDescription", indicatordisaggregator.disaggregatorId);
            return View(indicatordisaggregator);
        }

        //
        // GET: /ModIndicator/IndicatorDisaggregator/Delete/5

        public ActionResult Delete(Guid id)
        {
            IndicatorDisaggregator indicatordisaggregator = db.IndicatorDisaggregators.Find(id);
            if (indicatordisaggregator == null)
            {
                return HttpNotFound();
            }
            return View(indicatordisaggregator);
        }

        //
        // POST: /ModIndicator/IndicatorDisaggregator/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            IndicatorDisaggregator indicatordisaggregator = db.IndicatorDisaggregators.Find(id);
            db.IndicatorDisaggregators.Remove(indicatordisaggregator);
            db.SaveChanges();
            return RedirectToAction("Edit", "IndicatorDetail", new { indicatorId = indicatordisaggregator.indicatorId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}