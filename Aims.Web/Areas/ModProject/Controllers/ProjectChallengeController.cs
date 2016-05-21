using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProject.Models;
using Aims.Models;
using Aims.ViewModel;
using System.Reflection;

namespace Aims.Areas.ModProject.Controllers
{ 
    public class ProjectChallengeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ModProject/ProjectChallenge/

        public ViewResult Index()
        {
           
            var projectchallenges = db.ProjectChallenges.Include(p => p.Projects);
            return View(projectchallenges.ToList());
        }

        //
        // GET: /ModProject/ProjectChallenge/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectChallenge projectchallenge = db.ProjectChallenges.Find(id);
            return View(projectchallenge);
        }

        //
        // GET: /ModProject/ProjectChallenge/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle");
            return View();
        } 

        //
        // POST: /ModProject/ProjectChallenge/Create

        [HttpPost]
        public ActionResult Create(ProjectChallenge projectchallenge)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectChallenges.Where(p => p.challengeTitle==projectchallenge.challengeTitle && p.challengeDescription == projectchallenge.challengeDescription && p.projectId==projectchallenge.projectId).Select(p => p.challengeDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Challenge with Name [" + name + "] Exists.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectchallenge.projectId });
                }
                else
                {
                    projectchallenge.Id = Guid.NewGuid();
                    db.ProjectChallenges.Add(projectchallenge);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectchallenge.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Challenge Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectchallenge.projectId });
                }
                }
                

            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectchallenge.projectId);
            return View(projectchallenge);
        }
        
        //
        // GET: /ModProject/ProjectChallenge/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectChallenge projectchallenge = db.ProjectChallenges.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectchallenge.projectId);
            return View(projectchallenge);
        }

        //
        // POST: /ModProject/ProjectChallenge/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectChallenge projectchallenge)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectChallenges.Where(p => p.challengeTitle == projectchallenge.challengeTitle && p.challengeDescription == projectchallenge.challengeDescription && p.Id != projectchallenge.Id && p.projectId == projectchallenge.projectId).Select(p => p.challengeDescription).FirstOrDefault();
                string name1 = db.ProjectChallenges.Where(p => p.challengeTitle == projectchallenge.challengeTitle && p.challengeDescription == projectchallenge.challengeDescription && p.Id == projectchallenge.Id && p.projectId == projectchallenge.projectId).Select(p => p.challengeDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Challenge with Name [" + name + "] Exists.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectchallenge.projectId });
                }
                if (!String.IsNullOrEmpty(name1))
                {
                    TempData["WarningMessage"] = "No changes made to Project Challenge [" + name1 + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectchallenge.projectId });
                }
                else
                {
                    db.Entry(projectchallenge).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectchallenge.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Challenge Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectchallenge.projectId });
                }
               
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectchallenge.projectId);
            return View(projectchallenge);
        }

        //
        // GET: /ModProject/ProjectChallenge/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectChallenge projectchallenge = db.ProjectChallenges.Find(id);
            return View(projectchallenge);
        }

        //
        // POST: /ModProject/ProjectChallenge/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectChallenge projectchallenge = db.ProjectChallenges.Find(id);
            db.ProjectChallenges.Remove(projectchallenge);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectchallenge.Id);
            TempData["SuccessMessage"] = "Success!!  Project Challenge Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectchallenge.projectId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}