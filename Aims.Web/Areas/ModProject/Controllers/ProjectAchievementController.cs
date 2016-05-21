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
    public class ProjectAchievementController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ModProject/ProjectAchievement/

        public ViewResult Index()
        {
            var projectachievements = db.ProjectAchievements.Include(p => p.Projects);
            return View(projectachievements.ToList());
        }

        //
        // GET: /ModProject/ProjectAchievement/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectAchievement projectachievement = db.ProjectAchievements.Find(id);
            return View(projectachievement);
        }

        //
        // GET: /ModProject/ProjectAchievement/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle");
            return View();
        } 

        //
        // POST: /ModProject/ProjectAchievement/Create

        [HttpPost]
        public ActionResult Create(ProjectAchievement projectachievement)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectAchievements.Where(p => p.achievementTitle==projectachievement.achievementTitle && p.achievementDescription == projectachievement.achievementDescription && p.projectId==projectachievement.projectId).Select(p => p.achievementDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Achievement with Name [" + name + "] Exists.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectachievement.projectId });
                }
                else
                {
                    projectachievement.Id = Guid.NewGuid();
                    db.ProjectAchievements.Add(projectachievement);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectachievement.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Achievement Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectachievement.projectId });  
                }
               
            }

            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectachievement.projectId);
            return View(projectachievement);
        }
        
        //
        // GET: /ModProject/ProjectAchievement/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectAchievement projectachievement = db.ProjectAchievements.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectachievement.projectId);
            return View(projectachievement);
        }

        //
        // POST: /ModProject/ProjectAchievement/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectAchievement projectachievement)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectAchievements.Where(p => p.achievementTitle == projectachievement.achievementTitle && p.achievementDescription == projectachievement.achievementDescription && p.Id != projectachievement.Id && p.projectId == projectachievement.projectId).Select(p => p.achievementDescription).FirstOrDefault();
                string name1 = db.ProjectAchievements.Where(p => p.achievementTitle == projectachievement.achievementTitle && p.achievementDescription == projectachievement.achievementDescription && p.Id == projectachievement.Id && p.projectId == projectachievement.projectId).Select(p => p.achievementDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Achievement with Name [" + name + "] Exists.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectachievement.projectId });
                }
                if (!String.IsNullOrEmpty(name1))
                {
                    TempData["WarningMessage"] = "No Changes Made to Project Achievement [" + name1 + "].";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectachievement.projectId });
                }
                else
                {
                    db.Entry(projectachievement).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectachievement.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Achievement Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectachievement.projectId });
                }
                
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectachievement.projectId);
            return View(projectachievement);
        }

        //
        // GET: /ModProject/ProjectAchievement/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectAchievement projectachievement = db.ProjectAchievements.Find(id);
            return View(projectachievement);
        }

        //
        // POST: /ModProject/ProjectAchievement/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectAchievement projectachievement = db.ProjectAchievements.Find(id);
            db.ProjectAchievements.Remove(projectachievement);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectachievement.Id);
            TempData["SuccessMessage"] = "Success!!  Project Achievement Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectachievement.projectId }); 
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}