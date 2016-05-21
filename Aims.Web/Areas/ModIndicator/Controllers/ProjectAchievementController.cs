using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProject.Models;
using Aims.Models;

namespace Aims.Areas.ModIndicator.Controllers
{ 
    public class ProjectAchievementController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModIndicator/ProjectAchievement/

        public ViewResult Index()
        {
            var projectachievements = db.ProjectAchievements.Include(p => p.Projects);
            return View(projectachievements.ToList());
        }

        //
        // GET: /ModIndicator/ProjectAchievement/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectAchievement projectachievement = db.ProjectAchievements.Find(id);
            return View(projectachievement);
        }

        //
        // GET: /ModIndicator/ProjectAchievement/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle");
            return View();
        } 

        //
        // POST: /ModIndicator/ProjectAchievement/Create

        [HttpPost]
        public ActionResult Create(ProjectAchievement projectachievement)
        {
            if (ModelState.IsValid)
            {
                projectachievement.Id = Guid.NewGuid();
                db.ProjectAchievements.Add(projectachievement);
                db.SaveChanges();
                return RedirectToAction("Index", "ProjectDetail", new { projectId=projectachievement.projectId});  
            }

            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectachievement.projectId);
            return View(projectachievement);
        }
        
        //
        // GET: /ModIndicator/ProjectAchievement/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectAchievement projectachievement = db.ProjectAchievements.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectachievement.projectId);
            return View(projectachievement);
        }

        //
        // POST: /ModIndicator/ProjectAchievement/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectAchievement projectachievement)
        {
            if (ModelState.IsValid)
            {
                db.Entry(projectachievement).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index", "ProjectDetail", new { projectId = projectachievement.projectId });  
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectachievement.projectId);
            return View(projectachievement);
        }

        //
        // GET: /ModIndicator/ProjectAchievement/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectAchievement projectachievement = db.ProjectAchievements.Find(id);
            return View(projectachievement);
        }

        //
        // POST: /ModIndicator/ProjectAchievement/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectAchievement projectachievement = db.ProjectAchievements.Find(id);
            db.ProjectAchievements.Remove(projectachievement);
            db.SaveChanges();
            return RedirectToAction("Index", "ProjectDetail", new { projectId = projectachievement.projectId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}