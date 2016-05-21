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
    public class IndicatorReferenceController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModIndicator/IndicatorReference/

        public ViewResult Index()
        {
            var indicatorreferences = db.IndicatorReferences.Include(i => i.Indicators).Include(i => i.Agencies);
            return View(indicatorreferences.ToList());
        }

        //
        // GET: /ModIndicator/IndicatorReference/Details/5

        public ViewResult Details(Guid id)
        {
            IndicatorReference indicatorreference = db.IndicatorReferences.Find(id);
            return View(indicatorreference);
        }

        //
        // GET: /ModIndicator/IndicatorReference/Create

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
        // POST: /ModIndicator/IndicatorReference/Create

        [HttpPost]
        public ActionResult Create(IndicatorReference indicatorreference)
        {
            if (ModelState.IsValid)
            {
                indicatorreference.indicatorReferenceId = Guid.NewGuid();
                db.IndicatorReferences.Add(indicatorreference);
                db.SaveChanges();
                return RedirectToAction("Edit", "IndicatorDetail", new { indicatorId=indicatorreference.indicatorId});  
            }

            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", indicatorreference.indicatorId);
            ViewBag.agencyId = new SelectList(db.Agencies, "agencyId", "agencyName", indicatorreference.agencyId);
            return View(indicatorreference);
        }
        
        //
        // GET: /ModIndicator/IndicatorReference/Edit/5
 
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
        // POST: /ModIndicator/IndicatorReference/Edit/5

        [HttpPost]
        public ActionResult Edit(IndicatorReference indicatorreference)
        {
            if (ModelState.IsValid)
            {
                db.Entry(indicatorreference).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "IndicatorDetail", new {indicatorId=indicatorreference.indicatorId });
            }
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", indicatorreference.indicatorId);
            ViewBag.agencyId = new SelectList(db.Agencies, "agencyId", "agencyName", indicatorreference.agencyId);
            return View(indicatorreference);
        }

        //
        // GET: /ModIndicator/IndicatorReference/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            IndicatorReference indicatorreference = db.IndicatorReferences.Find(id);
            return View(indicatorreference);
        }

        //
        // POST: /ModIndicator/IndicatorReference/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            IndicatorReference indicatorreference = db.IndicatorReferences.Find(id);
            db.IndicatorReferences.Remove(indicatorreference);
            db.SaveChanges();
            return RedirectToAction("Edit", "IndicatorDetail", new { indicatorId=indicatorreference.indicatorId});
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}