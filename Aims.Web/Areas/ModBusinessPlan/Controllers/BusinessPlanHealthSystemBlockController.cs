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
    public class BusinessPlanHealthSystemBlockController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModBusinessPlan/BusinessPlanHealthSystemBlock/

        public ViewResult Index()
        {
            var businessplanhealthsystemblocks = db.BusinessPlanHealthSystemBlocks.Include(b => b.BusinessPlans).Include(b => b.HealthSystemBlocks);
            return View(businessplanhealthsystemblocks.ToList());
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanHealthSystemBlock/Details/5

        public ViewResult Details(Guid id)
        {
            BusinessPlanHealthSystemBlock businessplanhealthsystemblock = db.BusinessPlanHealthSystemBlocks.Find(id);
            return View(businessplanhealthsystemblock);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanHealthSystemBlock/Create

        public ActionResult Create()
        {
            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName");
            ViewBag.healthSystemBlockId = new SelectList(db.HealthSystemBlocks, "healthSystemBlockId", "healthSystemBlockName");
            return View();
        } 

        //
        // POST: /ModBusinessPlan/BusinessPlanHealthSystemBlock/Create

        [HttpPost]
        public ActionResult Create(BusinessPlanHealthSystemBlock businessplanhealthsystemblock)
        {
            if (ModelState.IsValid)
            {
                string hsbName = db.HealthSystemBlocks.Where(h => h.healthSystemBlockName == businessplanhealthsystemblock.HealthSystemBlockName).Select(h => h.healthSystemBlockName).FirstOrDefault();
                string hsbPlanName = db.BusinessPlanHealthSystemBlocks.Where(bp => bp.HealthSystemBlockName == businessplanhealthsystemblock.HealthSystemBlockName && bp.businessPlanId==businessplanhealthsystemblock.businessPlanId).Select(bp => bp.HealthSystemBlockName).FirstOrDefault();
                string activeHSB = db.HealthSystemBlocks.Where(h => h.healthSystemBlockName == businessplanhealthsystemblock.HealthSystemBlockName && h.healthSystemBlockStatus == false).Select(h => h.healthSystemBlockName).FirstOrDefault();
                if (String.IsNullOrEmpty(hsbName))
                {
                    TempData["FailMessage"] = "Failed!! Please select a valid Haelth System Block";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanhealthsystemblock.businessPlanId });
                }
                if (!String.IsNullOrEmpty(hsbPlanName))
                {

                    TempData["FailMessage"] = "Failed!! Business Plan Health System Block with name ["+hsbPlanName+"] Exists";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanhealthsystemblock.businessPlanId });
                }
                if (!String.IsNullOrEmpty(activeHSB))
                {

                    TempData["WarningMessage"] = "The Health System Block [" + activeHSB + "] you entered is unavailable";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanhealthsystemblock.businessPlanId });
                }
                else
                {
                    businessplanhealthsystemblock.businessPlanHealthSystemBlockId = Guid.NewGuid();
                    businessplanhealthsystemblock.healthSystemBlockId = businessplanhealthsystemblock.setHSB();
                    db.BusinessPlanHealthSystemBlocks.Add(businessplanhealthsystemblock);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanhealthsystemblock.businessPlanHealthSystemBlockId);
                    TempData["SuccessMessage"] = "Success!! Business Plan Health System Block Added Successfully";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanhealthsystemblock.businessPlanId }); 
                }
                
            }

            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName", businessplanhealthsystemblock.businessPlanId);
            ViewBag.healthSystemBlockId = new SelectList(db.HealthSystemBlocks, "healthSystemBlockId", "healthSystemBlockName", businessplanhealthsystemblock.healthSystemBlockId);
            return View(businessplanhealthsystemblock);
        }
        
        //
        // GET: /ModBusinessPlan/BusinessPlanHealthSystemBlock/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            BusinessPlanHealthSystemBlock businessplanhealthsystemblock = db.BusinessPlanHealthSystemBlocks.Find(id);
            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName", businessplanhealthsystemblock.businessPlanId);
            ViewBag.healthSystemBlockId = new SelectList(db.HealthSystemBlocks, "healthSystemBlockId", "healthSystemBlockName", businessplanhealthsystemblock.healthSystemBlockId);
            return View(businessplanhealthsystemblock);
        }

        //
        // POST: /ModBusinessPlan/BusinessPlanHealthSystemBlock/Edit/5

        [HttpPost]
        public ActionResult Edit(BusinessPlanHealthSystemBlock businessplanhealthsystemblock)
        {
            if (ModelState.IsValid)
            {
                string hsbName = db.HealthSystemBlocks.Where(h => h.healthSystemBlockName == businessplanhealthsystemblock.HealthSystemBlockName).Select(h => h.healthSystemBlockName).FirstOrDefault();
                string hsbPlanName = db.BusinessPlanHealthSystemBlocks.Where(bp => bp.HealthSystemBlockName == businessplanhealthsystemblock.HealthSystemBlockName && bp.businessPlanHealthSystemBlockId!=businessplanhealthsystemblock.businessPlanHealthSystemBlockId  && bp.businessPlanId==businessplanhealthsystemblock.businessPlanId).Select(bp => bp.HealthSystemBlockName).FirstOrDefault();
                string hsbPlanName1 = db.BusinessPlanHealthSystemBlocks.Where(bp => bp.HealthSystemBlockName == businessplanhealthsystemblock.HealthSystemBlockName && bp.businessPlanHealthSystemBlockId == businessplanhealthsystemblock.businessPlanHealthSystemBlockId && bp.businessPlanId==businessplanhealthsystemblock.businessPlanId).Select(bp => bp.HealthSystemBlockName).FirstOrDefault();
                string activeHSB = db.HealthSystemBlocks.Where(h => h.healthSystemBlockName == businessplanhealthsystemblock.HealthSystemBlockName && h.healthSystemBlockStatus == false).Select(h => h.healthSystemBlockName).FirstOrDefault();
                if (String.IsNullOrEmpty(hsbName))
                {
                    TempData["FailMessage"] = "Failed!! Please select a valid Health System Block";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanhealthsystemblock.businessPlanId });
                }
                if (!String.IsNullOrEmpty(hsbPlanName))
                {

                    TempData["FailMessage"] = "Failed!! Business Plan Health System Block with name [" + hsbPlanName + "] Exists";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanhealthsystemblock.businessPlanId });
                }
                if (!String.IsNullOrEmpty(activeHSB))
                {

                    TempData["WarningMessage"] = "The Health System Block [" + activeHSB + "] you entered is unavailable";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanhealthsystemblock.businessPlanId });
                }
                if (!String.IsNullOrEmpty(hsbPlanName1))
                {

                    TempData["WarningMessage"] = "No Changes Made to Health System Block [" + hsbPlanName1 + "]";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanhealthsystemblock.businessPlanId });
                }
                else
                {
                    businessplanhealthsystemblock.healthSystemBlockId = businessplanhealthsystemblock.setHSB();
                    db.Entry(businessplanhealthsystemblock).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanhealthsystemblock.businessPlanHealthSystemBlockId);
                    TempData["SuccessMessage"] = "Success!! Business Plan Health System Block Updated Successfully";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanhealthsystemblock.businessPlanId }); 
                }
                 
            }
            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName", businessplanhealthsystemblock.businessPlanId);
            ViewBag.healthSystemBlockId = new SelectList(db.HealthSystemBlocks, "healthSystemBlockId", "healthSystemBlockName", businessplanhealthsystemblock.healthSystemBlockId);
            return View(businessplanhealthsystemblock);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanHealthSystemBlock/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            BusinessPlanHealthSystemBlock businessplanhealthsystemblock = db.BusinessPlanHealthSystemBlocks.Find(id);
            return View(businessplanhealthsystemblock);
        }

        //
        // POST: /ModBusinessPlan/BusinessPlanHealthSystemBlock/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            BusinessPlanHealthSystemBlock businessplanhealthsystemblock = db.BusinessPlanHealthSystemBlocks.Find(id);
            db.BusinessPlanHealthSystemBlocks.Remove(businessplanhealthsystemblock);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanhealthsystemblock.businessPlanHealthSystemBlockId);
            TempData["SuccessMessage"] = "Success!! Business Plan Health System Block Deleted Successfully";
            return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanhealthsystemblock.businessPlanId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}