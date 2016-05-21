using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using System.Reflection;
using Aims.ViewModel;

namespace Aims.Areas.ModBusinessPlan.Controllers
{ 
    public class HealthSystemBlockController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModBusinessPlan/HealthSystemBlock/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(db.HealthSystemBlocks.ToList());
        }

        //
        // GET: /ModBusinessPlan/HealthSystemBlock/Details/5

        public ViewResult Details(Guid id)
        {
            HealthSystemBlock healthsystemblock = db.HealthSystemBlocks.Find(id);
            return View(healthsystemblock);
        }
        public JsonResult GetHealthSystemBlocks()
        {
            var hsblist = (from hsb in db.HealthSystemBlocks where hsb.healthSystemBlockStatus == true select hsb).ToList();
            var hsbdata = hsblist.Select(hsb => new SelectListItem { Text = hsb.healthSystemBlockName, Value = hsb.healthSystemBlockId.ToString() });
            return Json(hsbdata, JsonRequestBehavior.AllowGet);
        }
        //
        // GET: /ModBusinessPlan/HealthSystemBlock/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add a health system block";
                return View();
            }
            
        } 

        //
        // POST: /ModBusinessPlan/HealthSystemBlock/Create

        [HttpPost]
        public ActionResult Create(HealthSystemBlock healthsystemblock)
        {
            if (ModelState.IsValid)
            {
                string hsbName = db.HealthSystemBlocks.Where(h => h.healthSystemBlockName == healthsystemblock.healthSystemBlockName).Select(h=>h.healthSystemBlockName).FirstOrDefault();
                if (!String.IsNullOrEmpty(hsbName))
                {
                    TempData["FailMessage"] = "Failed!! Health System Block With Name ["+hsbName+"] Exists.";
                    return View("Create");
                }
                else
                {
                    healthsystemblock.healthSystemBlockId = Guid.NewGuid();
                    db.HealthSystemBlocks.Add(healthsystemblock);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), healthsystemblock.healthSystemBlockId);
                    TempData["SuccessMessage"] = "Success!! Health System Block Added Successfully";
                    return RedirectToAction("Index");
                }
            }

            return View(healthsystemblock);
        }
        public ActionResult Deactivate(Guid healthSystemBlockId)
        {
            HealthSystemBlock healthsystemblock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            healthsystemblock.healthSystemBlockStatus = false;
            db.Entry(healthsystemblock).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Activate(Guid healthSystemBlockId)
        {
            HealthSystemBlock healthsystemblock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            healthsystemblock.healthSystemBlockStatus = true;
            db.Entry(healthsystemblock).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        //
        // GET: /ModBusinessPlan/HealthSystemBlock/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                HealthSystemBlock healthsystemblock = db.HealthSystemBlocks.Find(id);
                return View(healthsystemblock);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit a health system block";
                return View();
            }
            
        }

        //
        // POST: /ModBusinessPlan/HealthSystemBlock/Edit/5

        [HttpPost]
        public ActionResult Edit(HealthSystemBlock healthsystemblock)
        {
            if (ModelState.IsValid)
            {
                string hsbName = db.HealthSystemBlocks.Where(h => h.healthSystemBlockName == healthsystemblock.healthSystemBlockName && h.healthSystemBlockId!=healthsystemblock.healthSystemBlockId).Select(h => h.healthSystemBlockName).FirstOrDefault();
                if (!String.IsNullOrEmpty(hsbName))
                {
                    TempData["FailMessage"] = "Failed!! Health System Block With Name [" + hsbName + "] Exists.";
                    return View("Edit");
                }
                else
                {
                    db.Entry(healthsystemblock).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), healthsystemblock.healthSystemBlockId);
                    TempData["SuccessMessage"] = "Success!! Health System Block Updated Successfully";
                    return RedirectToAction("Index");
                }
            }
            return View(healthsystemblock);
        }

        //
        // GET: /ModBusinessPlan/HealthSystemBlock/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                HealthSystemBlock healthsystemblock = db.HealthSystemBlocks.Find(id);
                return View(healthsystemblock);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit a health system block";
                return View();
            }
        }

        //
        // POST: /ModBusinessPlan/HealthSystemBlock/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            HealthSystemBlock healthsystemblock = db.HealthSystemBlocks.Find(id);
            db.HealthSystemBlocks.Remove(healthsystemblock);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), healthsystemblock.healthSystemBlockId);
            TempData["SuccessMessage"] = "Success!! Health System Block Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}