using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModRAWB.Models;
using Aims.Models;
using System.Reflection;

namespace Aims.Areas.ModRAWB.Controllers
{ 
    public class ActivityDescriptionController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModRAWB/ActivityDescription/

        public ViewResult Index()
        {
            return View(db.ActivityDescriptions.ToList());
        }

        //
        // GET: /ModRAWB/ActivityDescription/Details/5

        public ViewResult Details(Guid id)
        {
            ActivityDescription activitydescription = db.ActivityDescriptions.Find(id);
            return View(activitydescription);
        }

        //
        // GET: /ModRAWB/ActivityDescription/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /ModRAWB/ActivityDescription/Create

        [HttpPost]
        public ActionResult Create(ActivityDescription activitydescription)
        {
            if (ModelState.IsValid)
            {
                activitydescription.activityDescriptionId = Guid.NewGuid();
                db.ActivityDescriptions.Add(activitydescription);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), activitydescription.activityDescriptionId);
                return RedirectToAction("Index");  
            }

            return View(activitydescription);
        }
        
        //
        // GET: /ModRAWB/ActivityDescription/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ActivityDescription activitydescription = db.ActivityDescriptions.Find(id);
            return View(activitydescription);
        }

        //
        // POST: /ModRAWB/ActivityDescription/Edit/5

        [HttpPost]
        public ActionResult Edit(ActivityDescription activitydescription)
        {
            if (ModelState.IsValid)
            {
                db.Entry(activitydescription).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), activitydescription.activityDescriptionId);
                return RedirectToAction("Index");
            }
            return View(activitydescription);
        }

        //
        // GET: /ModRAWB/ActivityDescription/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ActivityDescription activitydescription = db.ActivityDescriptions.Find(id);
            return View(activitydescription);
        }

        //
        // POST: /ModRAWB/ActivityDescription/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ActivityDescription activitydescription = db.ActivityDescriptions.Find(id);
            db.ActivityDescriptions.Remove(activitydescription);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), activitydescription.activityDescriptionId);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}