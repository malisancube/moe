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
    public class ActivityDescriptionCodeTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModRAWB/ActivityDescriptionCodeType/

        public ViewResult Index()
        {
            return View(db.ActivityDescriptionCodeTypes.ToList());
        }

        //
        // GET: /ModRAWB/ActivityDescriptionCodeType/Details/5

        public ViewResult Details(Guid id)
        {
            ActivityDescriptionCodeType activitydescriptioncodetype = db.ActivityDescriptionCodeTypes.Find(id);
            return View(activitydescriptioncodetype);
        }

        //
        // GET: /ModRAWB/ActivityDescriptionCodeType/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /ModRAWB/ActivityDescriptionCodeType/Create

        [HttpPost]
        public ActionResult Create(ActivityDescriptionCodeType activitydescriptioncodetype)
        {
            if (ModelState.IsValid)
            {
                activitydescriptioncodetype.activityDescriptionCodeTypeId = Guid.NewGuid();
                db.ActivityDescriptionCodeTypes.Add(activitydescriptioncodetype);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), activitydescriptioncodetype.activityDescriptionCodeTypeId);
                return RedirectToAction("Index");  
            }

            return View(activitydescriptioncodetype);
        }
        
        //
        // GET: /ModRAWB/ActivityDescriptionCodeType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ActivityDescriptionCodeType activitydescriptioncodetype = db.ActivityDescriptionCodeTypes.Find(id);
            return View(activitydescriptioncodetype);
        }

        //
        // POST: /ModRAWB/ActivityDescriptionCodeType/Edit/5

        [HttpPost]
        public ActionResult Edit(ActivityDescriptionCodeType activitydescriptioncodetype)
        {
            if (ModelState.IsValid)
            {
                db.Entry(activitydescriptioncodetype).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), activitydescriptioncodetype.activityDescriptionCodeTypeId);
                return RedirectToAction("Index");
            }
            return View(activitydescriptioncodetype);
        }

        //
        // GET: /ModRAWB/ActivityDescriptionCodeType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ActivityDescriptionCodeType activitydescriptioncodetype = db.ActivityDescriptionCodeTypes.Find(id);
            return View(activitydescriptioncodetype);
        }

        //
        // POST: /ModRAWB/ActivityDescriptionCodeType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ActivityDescriptionCodeType activitydescriptioncodetype = db.ActivityDescriptionCodeTypes.Find(id);
            db.ActivityDescriptionCodeTypes.Remove(activitydescriptioncodetype);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), activitydescriptioncodetype.activityDescriptionCodeTypeId);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}