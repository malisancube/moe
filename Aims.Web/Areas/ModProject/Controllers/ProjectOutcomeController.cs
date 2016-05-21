using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProject.Models;
using Aims.Models;
using System.Reflection;

namespace Aims.Areas.ModProject.Controllers
{ 
    public class ProjectOutcomeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ModProject/ProjectOutcome/

        public ViewResult Index()
        {
            var projectoutcomes = db.ProjectOutcomes.Include(p => p.Projects);
            return View(projectoutcomes.ToList());
        }

        //
        // GET: /ModProject/ProjectOutcome/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectOutcome projectoutcome = db.ProjectOutcomes.Find(id);
            return View(projectoutcome);
        }

        //
        // GET: /ModProject/ProjectOutcome/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle");
            return View();
        } 

        //
        // POST: /ModProject/ProjectOutcome/Create

        [HttpPost]
        public ActionResult Create(ProjectOutcome projectoutcome)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectOutcomes.Where(po =>po.outcomeTitle==projectoutcome.outcomeTitle && po.outcomeDescription == projectoutcome.outcomeDescription && po.projectId==projectoutcome.projectId).Select(po => po.outcomeDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Outcome with name [" + name + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectoutcome.projectId });
                }
                else
                {
                    projectoutcome.Id = Guid.NewGuid();
                    db.ProjectOutcomes.Add(projectoutcome);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectoutcome.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Outcome Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectoutcome.projectId });
                }
               
            }

            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectoutcome.projectId);
            return View(projectoutcome);
        }
        
        //
        // GET: /ModProject/ProjectOutcome/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectOutcome projectoutcome = db.ProjectOutcomes.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectoutcome.projectId);
            return View(projectoutcome);
        }

        //
        // POST: /ModProject/ProjectOutcome/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectOutcome projectoutcome)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectOutcomes.Where(po => po.outcomeTitle == projectoutcome.outcomeTitle && po.outcomeDescription == projectoutcome.outcomeDescription && po.Id != projectoutcome.Id && po.projectId == projectoutcome.projectId).Select(po => po.outcomeDescription).FirstOrDefault();
                string noChanges = db.ProjectOutcomes.Where(po => po.outcomeTitle == projectoutcome.outcomeTitle && po.outcomeDescription == projectoutcome.outcomeDescription && po.Id == projectoutcome.Id && po.projectId == projectoutcome.projectId).Select(po => po.outcomeDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Outcome with name [" + name + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectoutcome.projectId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to Project Outcome [" + noChanges + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectoutcome.projectId });
                }
                else
                {
                    db.Entry(projectoutcome).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectoutcome.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Outcome Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectoutcome.projectId });
                }
               
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectoutcome.projectId);
            return View(projectoutcome);
        }

        //
        // GET: /ModProject/ProjectOutcome/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectOutcome projectoutcome = db.ProjectOutcomes.Find(id);
            return View(projectoutcome);
        }

        //
        // POST: /ModProject/ProjectOutcome/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectOutcome projectoutcome = db.ProjectOutcomes.Find(id);
            db.ProjectOutcomes.Remove(projectoutcome);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectoutcome.Id);
            TempData["SuccessMessage"] = "Success!!  Project Outcome Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectoutcome.projectId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}