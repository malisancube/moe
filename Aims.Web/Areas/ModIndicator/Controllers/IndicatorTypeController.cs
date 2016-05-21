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
    public class IndicatorTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModIndicator/IndicatorType/

        public ViewResult Index()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorized = authorized;
            return View(db.IndicatorTypes.ToList());
        }

        //
        // GET: /ModIndicator/IndicatorType/Details/5

        public ViewResult Details(Guid id)
        {
            IndicatorType indicatortype = db.IndicatorTypes.Find(id);
            return View(indicatortype);
        }

        //
        // GET: /ModIndicator/IndicatorType/Create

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
        // POST: /ModIndicator/IndicatorType/Create

        [HttpPost]
        public ActionResult Create(IndicatorType indicatortype)
        {
            if (ModelState.IsValid)
            {
                string name = db.IndicatorTypes.Where(i => i.indicatorTypeName == indicatortype.indicatorTypeName).Select(i => i.indicatorTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Indicator Type Name Exists";

                    return View("Create");
                }
                else
                {
                    indicatortype.indicatorTypeId = Guid.NewGuid();
                    db.IndicatorTypes.Add(indicatortype);
                    db.SaveChanges();
                    return RedirectToAction("Index");  
                }
                
            }

            return View(indicatortype);
        }
        
        //
        // GET: /ModIndicator/IndicatorType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                IndicatorType indicatortype = db.IndicatorTypes.Find(id);
                return View(indicatortype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not authorised to access this resource";
                return View();
            }
            
        }

        //
        // POST: /ModIndicator/IndicatorType/Edit/5

        [HttpPost]
        public ActionResult Edit(IndicatorType indicatortype)
        {
            if (ModelState.IsValid)
            {
                db.Entry(indicatortype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(indicatortype);
        }

        //
        // GET: /ModIndicator/IndicatorType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            IndicatorType indicatortype = db.IndicatorTypes.Find(id);
            return View(indicatortype);
        }

        //
        // POST: /ModIndicator/IndicatorType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            IndicatorType indicatortype = db.IndicatorTypes.Find(id);
            db.IndicatorTypes.Remove(indicatortype);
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