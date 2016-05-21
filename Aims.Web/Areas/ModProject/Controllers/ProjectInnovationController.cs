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
    public class ProjectInnovationController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ModProject/ProjectInnovation/

        public ViewResult Index()
        {
            var projectinnovations = db.ProjectInnovations.Include(p => p.Projects);
            return View(projectinnovations.ToList());
        }

        //
        // GET: /ModProject/ProjectInnovation/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectInnovation projectinnovation = db.ProjectInnovations.Find(id);
            return View(projectinnovation);
        }

        //
        // GET: /ModProject/ProjectInnovation/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle");
            return View();
        } 

        //
        // POST: /ModProject/ProjectInnovation/Create

        [HttpPost]
        public ActionResult Create(ProjectInnovation projectinnovation)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectInnovations.Where(pi => pi.innovationTitle==projectinnovation.innovationTitle && pi.innovationDescription == projectinnovation.innovationDescription && pi.projectId==projectinnovation.projectId).Select(pi => pi.innovationDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Innovation with name [" + name + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectinnovation.projectId });
                }
                else
                {
                    projectinnovation.Id = Guid.NewGuid();
                    db.ProjectInnovations.Add(projectinnovation);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectinnovation.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Innovation Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectinnovation.projectId });  
                }
                
            }

            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle", projectinnovation.projectId);
            return View(projectinnovation);
        }
        
        //
        // GET: /ModProject/ProjectInnovation/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectInnovation projectinnovation = db.ProjectInnovations.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectinnovation.projectId);
            return View(projectinnovation);
        }

        //
        // POST: /ModProject/ProjectInnovation/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectInnovation projectinnovation)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectInnovations.Where(pi => pi.innovationTitle == projectinnovation.innovationTitle && pi.innovationDescription == projectinnovation.innovationDescription && pi.Id != projectinnovation.Id && pi.projectId == projectinnovation.projectId).Select(pi => pi.innovationDescription).FirstOrDefault();
                string noChanges = db.ProjectInnovations.Where(pi => pi.innovationTitle == projectinnovation.innovationTitle && pi.innovationDescription == projectinnovation.innovationDescription && pi.Id == projectinnovation.Id && pi.projectId == projectinnovation.projectId).Select(pi => pi.innovationDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Innovation with name [" + name + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectinnovation.projectId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to Project Innovation [" + noChanges + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectinnovation.projectId });
                }
                else
                {
                    db.Entry(projectinnovation).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectinnovation.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Innovation Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectinnovation.projectId });  
                }
                
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectinnovation.projectId);
            return View(projectinnovation);
        }

        //
        // GET: /ModProject/ProjectInnovation/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectInnovation projectinnovation = db.ProjectInnovations.Find(id);
            return View(projectinnovation);
        }

        //
        // POST: /ModProject/ProjectInnovation/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectInnovation projectinnovation = db.ProjectInnovations.Find(id);
            db.ProjectInnovations.Remove(projectinnovation);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectinnovation.Id);
            TempData["SuccessMessage"] = "Success!!  Project Innovation Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectinnovation.projectId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}