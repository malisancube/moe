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
    public class BusinessPlanObjectiveController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();



        //
        // GET: /ModBusinessPlan/BusinessPlanObjective/

        public ViewResult Index()
        {
            var businessplanobjectives = db.BusinessPlanObjectives.Include(b => b.BusinessPlans).Include(b => b.Objectives);
            return View(businessplanobjectives.ToList());
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanObjective/Details/5

        public ViewResult Details(Guid id)
        {
            BusinessPlanObjective businessplanobjective = db.BusinessPlanObjectives.Find(id);
            return View(businessplanobjective);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanObjective/Create

        public ActionResult Create()
        {
            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName");
            ViewBag.objectiveId = new SelectList(db.Objectives, "objectiveId", "objectiveCode");
            return View();
        } 

        //
        // POST: /ModBusinessPlan/BusinessPlanObjective/Create

        [HttpPost]
        public ActionResult Create(BusinessPlanObjective businessplanobjective)
        {
            if (ModelState.IsValid)
            {
                string objName = db.Objectives.Where(o => o.objectiveName == businessplanobjective.ObjectiveName).Select(o => o.objectiveName).FirstOrDefault();
                string busObjective = db.BusinessPlanObjectives.Where(ob => ob.ObjectiveName == businessplanobjective.ObjectiveName && ob.businessPlanId==businessplanobjective.businessPlanId).Select(ob => ob.ObjectiveName).FirstOrDefault();
                string activeObjective = db.Objectives.Where(o => o.objectiveName == businessplanobjective.ObjectiveName && o.objectiveStatus == false).Select(o => o.objectiveName).FirstOrDefault();
                if (String.IsNullOrEmpty(objName))
                {
                    TempData["FailMessage"] = "Failed!! Please select a valid Objective";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanobjective.businessPlanId });  
                }
                if (!String.IsNullOrEmpty(busObjective))
                {
                    TempData["FailMessage"] = "Failed!! Business Plan Objective with name [" + busObjective + "] Exists";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanobjective.businessPlanId });
                }
                if (!String.IsNullOrEmpty(activeObjective))
                {
                    TempData["WarningMessage"] = "The Objective [" + activeObjective + "] is unavailable";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanobjective.businessPlanId });
                }
                else
                {
                    businessplanobjective.businessPlanObjectiveId = Guid.NewGuid();
                    businessplanobjective.objectiveId = businessplanobjective.setObjectiveId();
                    db.BusinessPlanObjectives.Add(businessplanobjective);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanobjective.businessPlanObjectiveId);
                    TempData["SuccessMessage"] = "Success!! Business Plan Objective Added Successfully";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanobjective.businessPlanId });
                }
                  
            }

            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName", businessplanobjective.businessPlanId);
            ViewBag.objectiveId = new SelectList(db.Objectives, "objectiveId", "objectiveCode", businessplanobjective.objectiveId);
            return View(businessplanobjective);
        }
        
        //
        // GET: /ModBusinessPlan/BusinessPlanObjective/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            BusinessPlanObjective businessplanobjective = db.BusinessPlanObjectives.Find(id);
            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName", businessplanobjective.businessPlanId);
            ViewBag.objectiveId = new SelectList(db.Objectives, "objectiveId", "objectiveCode", businessplanobjective.objectiveId);
            return View(businessplanobjective);
        }

        //
        // POST: /ModBusinessPlan/BusinessPlanObjective/Edit/5

        [HttpPost]
        public ActionResult Edit(BusinessPlanObjective businessplanobjective)
        {
            if (ModelState.IsValid)
            {
                string objName = db.Objectives.Where(o => o.objectiveName == businessplanobjective.ObjectiveName).Select(o => o.objectiveName).FirstOrDefault();
                string busObjective = db.BusinessPlanObjectives.Where(ob => ob.ObjectiveName == businessplanobjective.ObjectiveName && ob.businessPlanObjectiveId!=businessplanobjective.businessPlanObjectiveId && ob.businessPlanId==businessplanobjective.businessPlanId).Select(ob => ob.ObjectiveName).FirstOrDefault();
                string busObjective1 = db.BusinessPlanObjectives.Where(ob => ob.ObjectiveName == businessplanobjective.ObjectiveName && ob.businessPlanObjectiveId==businessplanobjective.businessPlanObjectiveId && ob.businessPlanId==businessplanobjective.businessPlanId).Select(ob => ob.ObjectiveName).FirstOrDefault();
                string activeObjective = db.Objectives.Where(o => o.objectiveName == businessplanobjective.ObjectiveName && o.objectiveStatus == false).Select(o => o.objectiveName).FirstOrDefault();
                if (String.IsNullOrEmpty(objName))
                {
                    TempData["FailMessage"] = "Failed!! Please select a valid Objective";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanobjective.businessPlanId });
                }
                if (!String.IsNullOrEmpty(busObjective))
                {
                    TempData["FailMessage"] = "Failed!! Business Plan Objective with name [" + busObjective + "] Exists";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanobjective.businessPlanId });
                }
                if (!String.IsNullOrEmpty(activeObjective))
                {
                    TempData["WarningMessage"] = "The Objective [" + activeObjective + "] is unavailable";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanobjective.businessPlanId });
                }
                if (!String.IsNullOrEmpty(busObjective1))
                {
                    TempData["WarningMessage"] = "No Changes Made to [" + busObjective1 + "]";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanobjective.businessPlanId });
                }
                else
                {
                    businessplanobjective.objectiveId = businessplanobjective.setObjectiveId();
                    db.Entry(businessplanobjective).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanobjective.businessPlanObjectiveId);
                    TempData["SuccessMessage"] = "Success!! Business Plan Objective Updated Successfully";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanobjective.businessPlanId });  
                }
               
            }
            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName", businessplanobjective.businessPlanId);
            ViewBag.objectiveId = new SelectList(db.Objectives, "objectiveId", "objectiveCode", businessplanobjective.objectiveId);
            return View(businessplanobjective);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanObjective/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            BusinessPlanObjective businessplanobjective = db.BusinessPlanObjectives.Find(id);
            return View(businessplanobjective);
        }

        //
        // POST: /ModBusinessPlan/BusinessPlanObjective/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            BusinessPlanObjective businessplanobjective = db.BusinessPlanObjectives.Find(id);
            db.BusinessPlanObjectives.Remove(businessplanobjective);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanobjective.businessPlanObjectiveId);
            TempData["SuccessMessage"] = "Success!! Business Plan Objective Deleted Successfully";
            return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanobjective.businessPlanId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}