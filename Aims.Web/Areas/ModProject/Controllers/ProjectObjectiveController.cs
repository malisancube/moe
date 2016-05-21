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
    public class ProjectObjectiveController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProject/ProjectObjective/

        public ViewResult Index()
        {
            var projectobjectives = db.ProjectObjectives.Include(p => p.Projects);
            return View(projectobjectives.ToList());
        }

        //
        // GET: /ModProject/ProjectObjective/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectObjective projectobjective = db.ProjectObjectives.Find(id);
            return View(projectobjective);
        }

        //
        // GET: /ModProject/ProjectObjective/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle");
            return View();
        } 

        //
        // POST: /ModProject/ProjectObjective/Create

        [HttpPost]
        public ActionResult Create(ProjectObjective projectobjective)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectObjectives.Where(po => po.projectObjectiveName == projectobjective.projectObjectiveName && po.projectId==projectobjective.projectId).Select(po => po.projectObjectiveName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Objective with name [" + name + "] Exists";
                    return RedirectToAction("projectSetup", "Project", new { projectId = projectobjective.projectId });
                }
                else
                {
                    projectobjective.Id = Guid.NewGuid();
                    db.ProjectObjectives.Add(projectobjective);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectobjective.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Objective Added Successfully";
                    return RedirectToAction("projectSetup", "Project", new { projectId = projectobjective.projectId }); 

                }
                
            }

            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectobjective.projectId);
            return View(projectobjective);
        }
        
        //
        // GET: /ModProject/ProjectObjective/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectObjective projectobjective = db.ProjectObjectives.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectobjective.projectId);
            return View(projectobjective);
        }

        //
        // POST: /ModProject/ProjectObjective/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectObjective projectobjective)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectObjectives.Where(po => po.projectObjectiveName == projectobjective.projectObjectiveName && po.Id!=projectobjective.Id && po.projectId==projectobjective.projectId).Select(po => po.projectObjectiveName).FirstOrDefault();
                string noChanges = db.ProjectObjectives.Where(po => po.projectObjectiveName == projectobjective.projectObjectiveName && po.Id==projectobjective.Id && po.projectId==projectobjective.projectId).Select(po => po.projectObjectiveName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Objective with name [" + name + "] Exists";
                    return RedirectToAction("projectSetup", "Project", new { projectId = projectobjective.projectId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to Project Objective [" + noChanges + "]";
                    return RedirectToAction("projectSetup", "Project", new { projectId = projectobjective.projectId });
                }
                else
                {
                    db.Entry(projectobjective).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectobjective.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Objective Updated Successfully";
                    return RedirectToAction("projectSetup", "Project", new { projectId = projectobjective.projectId });
                }
                
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectobjective.projectId);
            return View(projectobjective);
        }

        //
        // GET: /ModProject/ProjectObjective/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectObjective projectobjective = db.ProjectObjectives.Find(id);
            return View(projectobjective);
        }

        //
        // POST: /ModProject/ProjectObjective/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectObjective projectobjective = db.ProjectObjectives.Find(id);
            db.ProjectObjectives.Remove(projectobjective);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectobjective.Id);
            TempData["SuccessMessage"] = "Success!!  Project Objective Deleted Successfully";
            return RedirectToAction("projectSetup", "Project", new { projectId = projectobjective.projectId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}