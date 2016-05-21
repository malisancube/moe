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
    public class BusinessPlanFocusAreaController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ModBusinessPlan/BusinessPlanFocusArea/

        public ViewResult Index()
        {
            var businessplanfocusareas = db.BusinessPlanFocusAreas.Include(b => b.BusinessPlans).Include(b => b.FocusAreas);
            return View(businessplanfocusareas.ToList());
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanFocusArea/Details/5

        public ViewResult Details(Guid id)
        {
            BusinessPlanFocusArea businessplanfocusarea = db.BusinessPlanFocusAreas.Find(id);
            return View(businessplanfocusarea);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanFocusArea/Create

        public ActionResult Create()
        {
            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName");
            ViewBag.focusAreaId = new SelectList(db.FocusAreas, "focusAreaId", "focusAreaName");
            return View();
        } 

        //
        // POST: /ModBusinessPlan/BusinessPlanFocusArea/Create

        [HttpPost]
        public ActionResult Create(BusinessPlanFocusArea businessplanfocusarea)
        {
            if (ModelState.IsValid)
            {
                string faName = db.FocusAreas.Where(f => f.focusAreaName == businessplanfocusarea.FocusAreaName).Select(f => f.focusAreaName).FirstOrDefault();
                string bpFa = db.BusinessPlanFocusAreas.Where(bp => bp.FocusAreaName == businessplanfocusarea.FocusAreaName && bp.businessPlanId==businessplanfocusarea.businessPlanId).Select(bp => bp.FocusAreaName).FirstOrDefault();
                string activeFa = db.FocusAreas.Where(f => f.focusAreaName == businessplanfocusarea.FocusAreaName && f.focusAreaStatus == false).Select(f => f.focusAreaName).FirstOrDefault();
                if (String.IsNullOrEmpty(faName))
                {
                    TempData["FailMessage"] = "Failed!! Please select a valid Focus Area";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanfocusarea.businessPlanId }); 
                }
                if (!String.IsNullOrEmpty(bpFa))
                {
                    TempData["FailMessage"] = "Failed!! Business Plan Focus Area with name [" + bpFa + "] Exits";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanfocusarea.businessPlanId });
                }
                if (!String.IsNullOrEmpty(activeFa))
                {
                    TempData["WarningMessage"] = "The Focus Area ["+activeFa+"] is Unavailable. Please Contact the System administrator";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanfocusarea.businessPlanId });
                }
                else
                {
                    businessplanfocusarea.businessPlanFocusAreaId = Guid.NewGuid();
                    businessplanfocusarea.focusAreaId = businessplanfocusarea.setFocusAreaId();
                    db.BusinessPlanFocusAreas.Add(businessplanfocusarea);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanfocusarea.businessPlanFocusAreaId);
                    TempData["SuccessMessage"] = "Success!! Business Plan Focus Area Added Successfully";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanfocusarea.businessPlanId }); 
                }
                 
            }

            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName", businessplanfocusarea.businessPlanId);
            ViewBag.focusAreaId = new SelectList(db.FocusAreas, "focusAreaId", "focusAreaName", businessplanfocusarea.focusAreaId);
            return View(businessplanfocusarea);
        }
        
        //
        // GET: /ModBusinessPlan/BusinessPlanFocusArea/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            BusinessPlanFocusArea businessplanfocusarea = db.BusinessPlanFocusAreas.Find(id);
            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName", businessplanfocusarea.businessPlanId);
            ViewBag.focusAreaId = new SelectList(db.FocusAreas, "focusAreaId", "focusAreaName", businessplanfocusarea.focusAreaId);
            return View(businessplanfocusarea);
        }

        //
        // POST: /ModBusinessPlan/BusinessPlanFocusArea/Edit/5

        [HttpPost]
        public ActionResult Edit(BusinessPlanFocusArea businessplanfocusarea)
        {
            if (ModelState.IsValid)
            {
                string faName = db.FocusAreas.Where(f => f.focusAreaName == businessplanfocusarea.FocusAreaName).Select(f => f.focusAreaName).FirstOrDefault();
                string bpFa = db.BusinessPlanFocusAreas.Where(bp => bp.FocusAreaName == businessplanfocusarea.FocusAreaName && bp.businessPlanFocusAreaId!=businessplanfocusarea.businessPlanFocusAreaId && bp.businessPlanId==businessplanfocusarea.businessPlanId).Select(bp => bp.FocusAreaName).FirstOrDefault();
                string bpFa1 = db.BusinessPlanFocusAreas.Where(bp => bp.FocusAreaName == businessplanfocusarea.FocusAreaName && bp.businessPlanFocusAreaId == businessplanfocusarea.businessPlanFocusAreaId && bp.businessPlanId==businessplanfocusarea.businessPlanId).Select(bp => bp.FocusAreaName).FirstOrDefault();
                string activeFa = db.FocusAreas.Where(f => f.focusAreaName == businessplanfocusarea.FocusAreaName && f.focusAreaStatus == false).Select(f => f.focusAreaName).FirstOrDefault();
                if (String.IsNullOrEmpty(faName))
                {
                    TempData["FailMessage"] = "Failed!! Please select a valid Focus Area";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanfocusarea.businessPlanId });
                }
                if (!String.IsNullOrEmpty(bpFa))
                {
                    TempData["FailMessage"] = "Failed!! Business Plan Focus Area with name [" + bpFa + "] Exits";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanfocusarea.businessPlanId });
                }
                if (!String.IsNullOrEmpty(activeFa))
                {
                    TempData["WarningMessage"] = "The Focus Area [" + activeFa + "] is Unavailable. Please Contact the System administrator";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanfocusarea.businessPlanId });
                }
                if (!String.IsNullOrEmpty(bpFa1))
                {
                    TempData["WarningMessage"] = "No changes made to Business Plan Focus Area [" + bpFa1 + "]";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanfocusarea.businessPlanId });
                }
                else
                {
                    businessplanfocusarea.focusAreaId = businessplanfocusarea.setFocusAreaId();
                    db.Entry(businessplanfocusarea).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanfocusarea.businessPlanFocusAreaId);
                    TempData["SuccessMessage"] = "Success!! Business Plan Focus Area Updated Successfully";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanfocusarea.businessPlanId });
                }
                
            }
            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName", businessplanfocusarea.businessPlanId);
            ViewBag.focusAreaId = new SelectList(db.FocusAreas, "focusAreaId", "focusAreaName", businessplanfocusarea.focusAreaId);
            return View(businessplanfocusarea);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanFocusArea/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            BusinessPlanFocusArea businessplanfocusarea = db.BusinessPlanFocusAreas.Find(id);
            return View(businessplanfocusarea);
        }

        //
        // POST: /ModBusinessPlan/BusinessPlanFocusArea/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            BusinessPlanFocusArea businessplanfocusarea = db.BusinessPlanFocusAreas.Find(id);
            db.BusinessPlanFocusAreas.Remove(businessplanfocusarea);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanfocusarea.businessPlanFocusAreaId);
            TempData["SuccessMessage"] = "Success!! Business Plan Focus Area Deleted Successfully";
            return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanfocusarea.businessPlanId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}