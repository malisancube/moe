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

namespace Aims.Areas.ModBusinessPlan.Controllers
{ 
    public class BusinessPlanStatusController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModBusinessPlan/BusinessPlanStatus/

        public ViewResult Index()
        {
            return View(db.BusinessPlanStatus.ToList());
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanStatus/Details/5

        public ViewResult Details(Guid id)
        {
            BusinessPlanStatus businessplanstatus = db.BusinessPlanStatus.Find(id);
            return View(businessplanstatus);
        }
        public JsonResult GetBusinessPlanStatus2()
        {
            var statuslist = db.BusinessPlanStatus.Where(bs => bs.statusActive == true).ToList();
            var statusdata = statuslist.Select(bs => new SelectListItem { Text = bs.statusName, Value = bs.businessPlanstatusId.ToString() });
            return Json(statusdata, JsonRequestBehavior.AllowGet);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanStatus/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /ModBusinessPlan/BusinessPlanStatus/Create

        [HttpPost]
        public ActionResult Create(BusinessPlanStatus businessplanstatus)
        {
            if (ModelState.IsValid)
            {
                string name = db.BusinessPlanStatus.Where(bs => bs.statusName == businessplanstatus.statusName).Select(bs => bs.statusName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Business Plan Status with name [" + name + "] Exits";
                    return View("Create");
                }
                else
                {
                    businessplanstatus.businessPlanstatusId = Guid.NewGuid();
                    db.BusinessPlanStatus.Add(businessplanstatus);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanstatus.businessPlanstatusId);
                    TempData["SuccessMessage"] = "Success!! Business Plan Status Added Successfully";
                    return RedirectToAction("Index");
                }
                  
            }

            return View(businessplanstatus);
        }
        
        //
        // GET: /ModBusinessPlan/BusinessPlanStatus/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            BusinessPlanStatus businessplanstatus = db.BusinessPlanStatus.Find(id);
            return View(businessplanstatus);
        }

        //
        // POST: /ModBusinessPlan/BusinessPlanStatus/Edit/5

        [HttpPost]
        public ActionResult Edit(BusinessPlanStatus businessplanstatus)
        {
            if (ModelState.IsValid)
            {
                string name = db.BusinessPlanStatus.Where(bs => bs.statusName == businessplanstatus.statusName && bs.businessPlanstatusId!=businessplanstatus.businessPlanstatusId).Select(bs => bs.statusName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Business Plan Status with name [" + name + "] Exits";
                    return View("Create");
                }
                else
                {
                    db.Entry(businessplanstatus).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanstatus.businessPlanstatusId);
                    TempData["SuccessMessage"] = "Success!! Business Plan Status Deleted Successfully";
                    return RedirectToAction("Index");
                }
               
            }
            return View(businessplanstatus);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanStatus/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            BusinessPlanStatus businessplanstatus = db.BusinessPlanStatus.Find(id);
            return View(businessplanstatus);
        }

        //
        // POST: /ModBusinessPlan/BusinessPlanStatus/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            BusinessPlanStatus businessplanstatus = db.BusinessPlanStatus.Find(id);
            db.BusinessPlanStatus.Remove(businessplanstatus);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanstatus.businessPlanstatusId);
            TempData["SuccessMessage"] = "Success!! Business Plan Status Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}