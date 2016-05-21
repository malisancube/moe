using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using Aims.ViewModel;

namespace Aims.Areas.ModBusinessPlan.Controllers
{ 
    public class ObjectiveController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();

        //
        // GET: /ModBusinessPlan/Objective/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            var objectives = db.Objectives.Include(o => o.FocusAreas);
            return View(objectives.ToList().OrderBy(o=>o.objectiveName));
        }

        //
        // GET: /ModBusinessPlan/Objective/Details/5

        public ViewResult Details(Guid id)
        {
            Objective objective = db.Objectives.Find(id);
            return View(objective);
        }
        public JsonResult LoadFocusAreas(string term)
        {
            var falist = (from fa in db.FocusAreas where fa.focusAreaName.ToLower().Contains(term.ToLower()) && fa.focusAreaStatus == true select new { faName = fa.focusAreaName });
            return Json(falist, JsonRequestBehavior.AllowGet);
        }
        //
        // GET: /ModBusinessPlan/Objective/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.focusAreaId = new SelectList(db.FocusAreas.Where(f=>f.focusAreaStatus==true).OrderBy(f=>f.focusAreaName), "focusAreaId", "focusAreaName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add an objective";
                return View();
            }
            
        } 

        //
        // POST: /ModBusinessPlan/Objective/Create

        [HttpPost]
        public ActionResult Create(Objective objective)
        {
            if (ModelState.IsValid)
            {
                string faName = db.FocusAreas.Where(f => f.focusAreaName == objective.FocusAreaName).Select(f => f.focusAreaName).FirstOrDefault();
                string objName = db.Objectives.Where(o => o.objectiveName == objective.objectiveName).Select(o => o.objectiveName).FirstOrDefault();
                string activeFa = db.FocusAreas.Where(f => f.focusAreaName == objective.FocusAreaName && f.focusAreaStatus == false).Select(f => f.focusAreaName).FirstOrDefault();
                if (String.IsNullOrEmpty(faName))
                {
                    TempData["FailMessage"] = "Failed!! Please select a valid Focus Area";
                    return View("Create");
                }
                if (!String.IsNullOrEmpty(objName))
                {
                    TempData["FailMessage"] = "Failed!! Objective with Name [" + objName + "] Exists.";
                    return View("Create");
                }
                if (!String.IsNullOrEmpty(activeFa))
                {
                    TempData["WarningMessage"] = "Focus Area [" + activeFa + "] is Unavailable.";
                    return View("Create");
                }
                else
                {
                    objective.objectiveId = Guid.NewGuid();
                    objective.focusAreaId = objective.setFocusAreaId();
                    db.Objectives.Add(objective);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Objective Added Successfully";
                    return RedirectToAction("Index");
                }
                 
            }

            ViewBag.focusAreaId = new SelectList(db.FocusAreas, "focusAreaId", "focusAreaName", objective.focusAreaId);
            return View(objective);
        }
        public ActionResult Deactivate(Guid objectiveId)
        {
            Objective objective = db.Objectives.Find(objectiveId);
            objective.objectiveStatus = false;
            db.Entry(objective).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Activate(Guid objectiveId)
        {
            Objective objective = db.Objectives.Find(objectiveId);
            objective.objectiveStatus = true;
            db.Entry(objective).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        //
        // GET: /ModBusinessPlan/Objective/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Objective objective = db.Objectives.Find(id);
                ViewBag.focusAreaId = new SelectList(db.FocusAreas.Where(f => f.focusAreaStatus == true).OrderBy(f => f.focusAreaName), "focusAreaId", "focusAreaName", objective.focusAreaId);
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit an objective";
                return View();
            }
           
        }

        //
        // POST: /ModBusinessPlan/Objective/Edit/5

        [HttpPost]
        public ActionResult Edit(Objective objective)
        {
            if (ModelState.IsValid)
            {
                string faName = db.FocusAreas.Where(f => f.focusAreaName == objective.FocusAreaName).Select(f => f.focusAreaName).FirstOrDefault();
                string objName = db.Objectives.Where(o => o.objectiveName == objective.objectiveName && o.objectiveId!=o.objectiveId).Select(o => o.objectiveName).FirstOrDefault();
                string activeFa = db.FocusAreas.Where(f => f.focusAreaName == objective.FocusAreaName && f.focusAreaStatus == false).Select(f => f.focusAreaName).FirstOrDefault();
                if (String.IsNullOrEmpty(faName))
                {
                    TempData["FailMessage"] = "Failed!! Please select a valid Focus Area";
                    return View("Edit");
                }
                if (!String.IsNullOrEmpty(objName))
                {
                    TempData["FailMessage"] = "Failed!! Objective with Name [" + objName + "] Exists.";
                    return View("Edit");
                }
                if (!String.IsNullOrEmpty(activeFa))
                {
                    TempData["WarningMessage"] = "Focus Area [" + activeFa + "] is Unavailable.";
                    return View("Edit");
                }
                else
                {
                    objective.focusAreaId = objective.setFocusAreaId();
                    db.Entry(objective).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Objective Updated Successfully";
                    return RedirectToAction("Index");
                }
               
            }
            ViewBag.focusAreaId = new SelectList(db.FocusAreas, "focusAreaId", "focusAreaName", objective.focusAreaId);
            return View(objective);
        }

        //
        // GET: /ModBusinessPlan/Objective/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Objective objective = db.Objectives.Find(id);
                ViewBag.focusAreaId = new SelectList(db.FocusAreas.Where(f => f.focusAreaStatus == true).OrderBy(f => f.focusAreaName), "focusAreaId", "focusAreaName", objective.focusAreaId);
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete an objective";
                return View();
            }
        }

        //
        // POST: /ModBusinessPlan/Objective/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            Objective objective = db.Objectives.Find(id);
            db.Objectives.Remove(objective);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Objective Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}