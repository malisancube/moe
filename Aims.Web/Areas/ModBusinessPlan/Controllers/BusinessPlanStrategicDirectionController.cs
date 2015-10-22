using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using System.Reflection;

namespace Aims.Areas.ModBusinessPlan.Controllers
{ 
    public class BusinessPlanStrategicDirectionController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModBusinessPlan/BusinessPlanStrategicDirection/

        public ViewResult Index()
        {
            var businessplanstrategicdirections = db.BusinessPlanStrategicDirections.Include(b => b.BusinessPlans).Include(b => b.StrategicDirections);
            return View(businessplanstrategicdirections.ToList());
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanStrategicDirection/Details/5

        public ViewResult Details(Guid id)
        {
            BusinessPlanStrategicDirection businessplanstrategicdirection = db.BusinessPlanStrategicDirections.Find(id);
            return View(businessplanstrategicdirection);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanStrategicDirection/Create

        public ActionResult Create()
        {
            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName");
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName");
            return View();
        } 

        //
        // POST: /ModBusinessPlan/BusinessPlanStrategicDirection/Create

        [HttpPost]
        public ActionResult Create(BusinessPlanStrategicDirection businessplanstrategicdirection)
        {
            if (ModelState.IsValid)
            {
                string sdName = db.StrategicDirections.Where(s => s.strategicDirectionName == businessplanstrategicdirection.StrategicDirectionName).Select(s => s.strategicDirectionName).FirstOrDefault();
                string sdBPName = db.BusinessPlanStrategicDirections.Where(s => s.StrategicDirectionName == businessplanstrategicdirection.StrategicDirectionName && s.businessPlanId==businessplanstrategicdirection.businessPlanId).Select(s => s.StrategicDirectionName).FirstOrDefault();
                string activeSD = db.StrategicDirections.Where(sd => sd.strategicDirectionName == businessplanstrategicdirection.StrategicDirectionName && sd.strategicDirectionStatus==false).Select(sd => sd.strategicDirectionName).FirstOrDefault();
                if (String.IsNullOrEmpty(sdName))
                {
                    TempData["FailMessage"] = "Failed!! Please select a valid Strategic Direction";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId });  
                }
                if (!String.IsNullOrEmpty(sdBPName))
                {
                    TempData["FailMessage"] = "Failed!! Business Plan Strategic Direction with Name [" + sdBPName + "] Exists.";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId });
                }
                if (!String.IsNullOrEmpty(activeSD))
                {
                    TempData["WarningMessage"] = "The Strategic Direction [" + activeSD + "] is unavailable.";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId });
                }
                else
                {
                    businessplanstrategicdirection.businessPlanStrategicDirectionId = Guid.NewGuid();
                    businessplanstrategicdirection.strategicDirectionId = businessplanstrategicdirection.setSDId();
                    db.BusinessPlanStrategicDirections.Add(businessplanstrategicdirection);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanstrategicdirection.businessPlanStrategicDirectionId);
                    TempData["SuccessMessage"] = "Success!! Business Plan Strategic Direction Added Successfully";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId });  
                }
               
            }

            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName", businessplanstrategicdirection.businessPlanId);
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName", businessplanstrategicdirection.strategicDirectionId);
            return View(businessplanstrategicdirection);
        }
        
        //
        // GET: /ModBusinessPlan/BusinessPlanStrategicDirection/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            BusinessPlanStrategicDirection businessplanstrategicdirection = db.BusinessPlanStrategicDirections.Find(id);
            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName", businessplanstrategicdirection.businessPlanId);
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName", businessplanstrategicdirection.strategicDirectionId);
            return View(businessplanstrategicdirection);
        }

        //
        // POST: /ModBusinessPlan/BusinessPlanStrategicDirection/Edit/5

        [HttpPost]
        public ActionResult Edit(BusinessPlanStrategicDirection businessplanstrategicdirection)
        {
            if (ModelState.IsValid)
            {
                string sdName = db.StrategicDirections.Where(s => s.strategicDirectionName == businessplanstrategicdirection.StrategicDirectionName).Select(s => s.strategicDirectionName).FirstOrDefault();
                string sdBPName = db.BusinessPlanStrategicDirections.Where(s => s.StrategicDirectionName == businessplanstrategicdirection.StrategicDirectionName && s.businessPlanStrategicDirectionId!=businessplanstrategicdirection.businessPlanStrategicDirectionId && s.businessPlanId==businessplanstrategicdirection.businessPlanId).Select(s => s.StrategicDirectionName).FirstOrDefault();
                string sdBPName1 = db.BusinessPlanStrategicDirections.Where(s => s.StrategicDirectionName == businessplanstrategicdirection.StrategicDirectionName && s.businessPlanStrategicDirectionId==businessplanstrategicdirection.businessPlanStrategicDirectionId && s.businessPlanId==businessplanstrategicdirection.businessPlanId).Select(s => s.StrategicDirectionName).FirstOrDefault();
                string activeSD = db.StrategicDirections.Where(sd => sd.strategicDirectionName == businessplanstrategicdirection.StrategicDirectionName && sd.strategicDirectionStatus==false).Select(sd => sd.strategicDirectionName).FirstOrDefault();
                if (String.IsNullOrEmpty(sdName))
                {
                    TempData["FailMessage"] = "Failed!! Please select a valid Strategic Direction";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId });
                }
                if (!String.IsNullOrEmpty(sdBPName))
                {
                    TempData["FailMessage"] = "Failed!! Business Plan Strategic Direction with Name [" + sdBPName + "] Exists.";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId });
                }
                if (!String.IsNullOrEmpty(activeSD))
                {
                    TempData["WarningMessage"] = "The Strategic Direction [" + activeSD + "] is unavailable.";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId });
                }
                if (!String.IsNullOrEmpty(sdBPName1))
                {
                    TempData["WarningMessage"] = "No Changes Made to Business Plan Strategic Direction [" + sdBPName1 + "]";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId });
                }
                else
                {
                    businessplanstrategicdirection.strategicDirectionId = businessplanstrategicdirection.setSDId();
                    db.Entry(businessplanstrategicdirection).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanstrategicdirection.businessPlanStrategicDirectionId);
                    TempData["SuccessMessage"] = "Success!! Business Plan Strategic Direction Updated Successfully";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId }); 
                }
                
            }
            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName", businessplanstrategicdirection.businessPlanId);
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName", businessplanstrategicdirection.strategicDirectionId);
            return View(businessplanstrategicdirection);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanStrategicDirection/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            BusinessPlanStrategicDirection businessplanstrategicdirection = db.BusinessPlanStrategicDirections.Find(id);
            return View(businessplanstrategicdirection);
        }

        //
        // POST: /ModBusinessPlan/BusinessPlanStrategicDirection/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            BusinessPlanStrategicDirection businessplanstrategicdirection = db.BusinessPlanStrategicDirections.Find(id);
            db.BusinessPlanStrategicDirections.Remove(businessplanstrategicdirection);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanstrategicdirection.businessPlanStrategicDirectionId);
            TempData["SuccessMessage"] = "Success!! Business Plan Strategic Direction Deleted Successfully";
            return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}