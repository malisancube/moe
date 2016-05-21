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
    public class IndicatorStatusController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModIndicator/IndicatorStatus/

        public ViewResult Index()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorized = authorized;
            return View(db.IndicatorStatus.ToList());
        }

        //
        // GET: /ModIndicator/IndicatorStatus/Details/5

        public ViewResult Details(Guid id)
        {
            IndicatorStatus indicatorstatus = db.IndicatorStatus.Find(id);
            return View(indicatorstatus);
        }

        //
        // GET: /ModIndicator/IndicatorStatus/Create

        public ActionResult Create()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not authorised to access this resource";
                return View();
            }
            
        } 

        //
        // POST: /ModIndicator/IndicatorStatus/Create

        [HttpPost]
        public ActionResult Create(IndicatorStatus indicatorstatus)
        {
            if (ModelState.IsValid)
            {
                string name = db.IndicatorStatus.Where(i => i.indicatorStatusName == indicatorstatus.indicatorStatusName).Select(i => i.indicatorStatusName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Indicator Status Name Exists";
                    return View();
                }
                else
                {
                    indicatorstatus.indicatorStatusId = Guid.NewGuid();
                    db.IndicatorStatus.Add(indicatorstatus);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                  
            }

            return View(indicatorstatus);
        }
        
        //
        // GET: /ModIndicator/IndicatorStatus/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                IndicatorStatus indicatorstatus = db.IndicatorStatus.Find(id);
                return View(indicatorstatus);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not authorised to access this resource";
                return View();
            }
            
        }

        //
        // POST: /ModIndicator/IndicatorStatus/Edit/5

        [HttpPost]
        public ActionResult Edit(IndicatorStatus indicatorstatus)
        {
            if (ModelState.IsValid)
            {
                db.Entry(indicatorstatus).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(indicatorstatus);
        }

        //
        // GET: /ModIndicator/IndicatorStatus/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                IndicatorStatus indicatorstatus = db.IndicatorStatus.Find(id);
                return View(indicatorstatus);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not authorised to access this resource";
                return View();
            }
        }

        //
        // POST: /ModIndicator/IndicatorStatus/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            IndicatorStatus indicatorstatus = db.IndicatorStatus.Find(id);
            db.IndicatorStatus.Remove(indicatorstatus);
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