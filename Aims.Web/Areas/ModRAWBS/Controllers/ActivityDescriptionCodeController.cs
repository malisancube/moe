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
    public class ActivityDescriptionCodeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModRAWB/ActivityDescriptionCode/

        public ViewResult Index()
        {
            var activitydescriptioncodes = db.ActivityDescriptionCodes.Include(a => a.ActivityDescriptionCodeTypes).Include(a => a.ActivityDescriptions);
            return View(activitydescriptioncodes.ToList());
        }

        //
        // GET: /ModRAWB/ActivityDescriptionCode/Details/5

        public ViewResult Details(Guid id)
        {
            ActivityDescriptionCode activitydescriptioncode = db.ActivityDescriptionCodes.Find(id);
            return View(activitydescriptioncode);
        }

        //
        // GET: /ModRAWB/ActivityDescriptionCode/Create

        public ActionResult Create()
        {
            ViewBag.activityDescriptionCodeTypeId = new SelectList(db.ActivityDescriptionCodeTypes, "activityDescriptionCodeTypeId", "activityDescriptionCodeTypeName");
            ViewBag.activityDescriptionId = new SelectList(db.ActivityDescriptions, "activityDescriptionId", "activityDescriptionName");
            return View();
        } 

        //
        // POST: /ModRAWB/ActivityDescriptionCode/Create

        [HttpPost]
        public ActionResult Create(ActivityDescriptionCode activitydescriptioncode)
        {
            if (ModelState.IsValid)
            {
                activitydescriptioncode.activityDescriptionCodeId = Guid.NewGuid();
                db.ActivityDescriptionCodes.Add(activitydescriptioncode);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), activitydescriptioncode.activityDescriptionCodeId);
                return RedirectToAction("Index");  
            }

            ViewBag.activityDescriptionCodeTypeId = new SelectList(db.ActivityDescriptionCodeTypes, "activityDescriptionCodeTypeId", "activityDescriptionCodeTypeName", activitydescriptioncode.activityDescriptionCodeTypeId);
            ViewBag.activityDescriptionId = new SelectList(db.ActivityDescriptions, "activityDescriptionId", "activityDescriptionName", activitydescriptioncode.activityDescriptionId);
            return View(activitydescriptioncode);
        }
        
        //
        // GET: /ModRAWB/ActivityDescriptionCode/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ActivityDescriptionCode activitydescriptioncode = db.ActivityDescriptionCodes.Find(id);
            ViewBag.activityDescriptionCodeTypeId = new SelectList(db.ActivityDescriptionCodeTypes, "activityDescriptionCodeTypeId", "activityDescriptionCodeTypeName", activitydescriptioncode.activityDescriptionCodeTypeId);
            ViewBag.activityDescriptionId = new SelectList(db.ActivityDescriptions, "activityDescriptionId", "activityDescriptionName", activitydescriptioncode.activityDescriptionId);
            return View(activitydescriptioncode);
        }

        //
        // POST: /ModRAWB/ActivityDescriptionCode/Edit/5

        [HttpPost]
        public ActionResult Edit(ActivityDescriptionCode activitydescriptioncode)
        {
            if (ModelState.IsValid)
            {
                db.Entry(activitydescriptioncode).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), activitydescriptioncode.activityDescriptionCodeId);
                return RedirectToAction("Index");
            }
            ViewBag.activityDescriptionCodeTypeId = new SelectList(db.ActivityDescriptionCodeTypes, "activityDescriptionCodeTypeId", "activityDescriptionCodeTypeName", activitydescriptioncode.activityDescriptionCodeTypeId);
            ViewBag.activityDescriptionId = new SelectList(db.ActivityDescriptions, "activityDescriptionId", "activityDescriptionName", activitydescriptioncode.activityDescriptionId);
            return View(activitydescriptioncode);
        }

        //
        // GET: /ModRAWB/ActivityDescriptionCode/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ActivityDescriptionCode activitydescriptioncode = db.ActivityDescriptionCodes.Find(id);
            return View(activitydescriptioncode);
        }

        //
        // POST: /ModRAWB/ActivityDescriptionCode/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ActivityDescriptionCode activitydescriptioncode = db.ActivityDescriptionCodes.Find(id);
            db.ActivityDescriptionCodes.Remove(activitydescriptioncode);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), activitydescriptioncode.activityDescriptionCodeId);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}