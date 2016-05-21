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
    public class StrategicDirectionController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModBusinessPlan/StrategicDirection/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(db.StrategicDirections.ToList().OrderBy(s=>s.StrategicDirectionNumber));
        }

        //
        // GET: /ModBusinessPlan/StrategicDirection/Details/5

        public ViewResult Details(Guid id)
        {
            StrategicDirection strategicdirection = db.StrategicDirections.Find(id);
            return View(strategicdirection);
        }
        public JsonResult GetStrategicDirections()
        {
            var sdlist = (from sd in db.StrategicDirections where sd.strategicDirectionStatus == true select sd).ToList();
            var sddata = sdlist.Select(sdd => new SelectListItem { Text = sdd.strategicDirectionName, Value = sdd.strategicDirectionId.ToString() });
            return Json(sddata, JsonRequestBehavior.AllowGet);
        }
        //
        // GET: /ModBusinessPlan/StrategicDirection/Create
       
        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add a strategic direction";
                return View();
            }
            
        } 

        //
        // POST: /ModBusinessPlan/StrategicDirection/Create

        [HttpPost]
        public ActionResult Create(StrategicDirection strategicdirection)
        {
            if (ModelState.IsValid)
            {
                string sdName = db.StrategicDirections.Where(s => s.strategicDirectionName == strategicdirection.strategicDirectionName).Select(s => s.strategicDirectionName).FirstOrDefault();
                string sdCode = db.StrategicDirections.Where(s => s.StrategicDirectionNumber == strategicdirection.StrategicDirectionNumber).Select(s => s.StrategicDirectionNumber).FirstOrDefault();
                if (!String.IsNullOrEmpty(sdCode))
                {
                    TempData["FailMessage"] = "Failed!! Strategic Direction with Code [" + sdCode + "] Exists.";
                    return View("Create");
                }
                if (!String.IsNullOrEmpty(sdName))
                {
                    TempData["FailMessage"] = "Failed!! Strategic Direction with Name [" + sdName + "] Exists.";
                    return View("Create");
                }
                else
                {
                    strategicdirection.strategicDirectionId = Guid.NewGuid();
                    db.StrategicDirections.Add(strategicdirection);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), strategicdirection.strategicDirectionId);
                    TempData["SuccessMessage"] = "Success!! Strategic Direction Added Successfully";
                    return RedirectToAction("Index");  
                }
                
            }

            return View(strategicdirection);
        }
        public ActionResult Deactivate(Guid strategicDirectionId)
        {
            StrategicDirection strategicdirection = db.StrategicDirections.Find(strategicDirectionId);
            strategicdirection.strategicDirectionStatus = false;
            db.Entry(strategicdirection).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Activate(Guid strategicDirectionId)
        {
            StrategicDirection strategicdirection = db.StrategicDirections.Find(strategicDirectionId);
            strategicdirection.strategicDirectionStatus = true;
            db.Entry(strategicdirection).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        //
        // GET: /ModBusinessPlan/StrategicDirection/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                StrategicDirection strategicdirection = db.StrategicDirections.Find(id);
                return View(strategicdirection);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit a strategic direction";
                return View();
            }
            
        }

        //
        // POST: /ModBusinessPlan/StrategicDirection/Edit/5

        [HttpPost]
        public ActionResult Edit(StrategicDirection strategicdirection)
        {
            if (ModelState.IsValid)
            {
                string sdName = db.StrategicDirections.Where(s => s.strategicDirectionName == strategicdirection.strategicDirectionName && s.strategicDirectionId!=strategicdirection.strategicDirectionId).Select(s => s.strategicDirectionName).FirstOrDefault();
                string sdCode = db.StrategicDirections.Where(s => s.StrategicDirectionNumber == strategicdirection.StrategicDirectionNumber && s.strategicDirectionId!=strategicdirection.strategicDirectionId).Select(s => s.StrategicDirectionNumber).FirstOrDefault();
                if (!String.IsNullOrEmpty(sdCode))
                {
                    TempData["FailMessage"] = "Failed!! Strategic Direction with Code [" + sdCode + "] Exists.";
                    return View("Create");
                }
                if (!String.IsNullOrEmpty(sdName))
                {
                    TempData["FailMessage"] = "Failed!! Strategic Direction with Name [" + sdName + "] Exists.";
                    return View("Create");
                }
                else
                {
                    db.Entry(strategicdirection).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), strategicdirection.strategicDirectionId);
                    TempData["SuccessMessage"] = "Success!! Strategic Direction Updated Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            return View(strategicdirection);
        }

        //
        // GET: /ModBusinessPlan/StrategicDirection/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                StrategicDirection strategicdirection = db.StrategicDirections.Find(id);
                return View(strategicdirection);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete a strategic direction";
                return View();
            }
        }

        //
        // POST: /ModBusinessPlan/StrategicDirection/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            StrategicDirection strategicdirection = db.StrategicDirections.Find(id);
            db.StrategicDirections.Remove(strategicdirection);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), strategicdirection.strategicDirectionId);
            TempData["SuccessMessage"] = "Success!! Strategic Direction Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}