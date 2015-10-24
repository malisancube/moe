using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using System.Reflection;
namespace Aims.Areas.ModProject.Controllers
{ 
    public class ProjectResearchQuestionController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ModProject/ProjectResearchQuestion/

        public ViewResult Index()
        {
            var projectresearchquestions = db.ProjectResearchQuestions.Include(p => p.Projects);
            return View(projectresearchquestions.ToList());
        }

        //
        // GET: /ModProject/ProjectResearchQuestion/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectResearchQuestion projectresearchquestion = db.ProjectResearchQuestions.Find(id);
            return View(projectresearchquestion);
        }

        //
        // GET: /ModProject/ProjectResearchQuestion/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle");
            return View();
        } 

        //
        // POST: /ModProject/ProjectResearchQuestion/Create

        [HttpPost]
        public ActionResult Create(ProjectResearchQuestion projectresearchquestion)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectResearchQuestions.Where(pr =>pr.researchQuestionTitle==projectresearchquestion.researchQuestionTitle && pr.researchQuestionDescription == projectresearchquestion.researchQuestionDescription && pr.projectId==projectresearchquestion.projectId).Select(pr => pr.researchQuestionDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Research Question with name [" + name + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectresearchquestion.projectId });
                }
                else
                {
                    projectresearchquestion.projectResearchQuestionId = Guid.NewGuid();
                    db.ProjectResearchQuestions.Add(projectresearchquestion);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectresearchquestion.projectResearchQuestionId);
                    TempData["SuccessMessage"] = "Success!!  Project Research Question Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectresearchquestion.projectId });
                }
                  
            }

            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle", projectresearchquestion.projectId);
            return View(projectresearchquestion);
        }
        
        //
        // GET: /ModProject/ProjectResearchQuestion/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectResearchQuestion projectresearchquestion = db.ProjectResearchQuestions.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle", projectresearchquestion.projectId);
            return View(projectresearchquestion);
        }

        //
        // POST: /ModProject/ProjectResearchQuestion/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectResearchQuestion projectresearchquestion)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectResearchQuestions.Where(pr => pr.researchQuestionTitle == projectresearchquestion.researchQuestionTitle && pr.researchQuestionDescription == projectresearchquestion.researchQuestionDescription && pr.projectResearchQuestionId != projectresearchquestion.projectResearchQuestionId && pr.projectId == projectresearchquestion.projectId).Select(pr => pr.researchQuestionDescription).FirstOrDefault();
                string noChanges = db.ProjectResearchQuestions.Where(pr => pr.researchQuestionTitle == projectresearchquestion.researchQuestionTitle && pr.researchQuestionDescription == projectresearchquestion.researchQuestionDescription && pr.projectResearchQuestionId == projectresearchquestion.projectResearchQuestionId && pr.projectId == projectresearchquestion.projectId).Select(pr => pr.researchQuestionDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Research Question with name [" + name + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectresearchquestion.projectId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Maade to Project Research Question [" + noChanges + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectresearchquestion.projectId });
                }
                else
                {
                    db.Entry(projectresearchquestion).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectresearchquestion.projectResearchQuestionId);
                    TempData["SuccessMessage"] = "Success!!  Project Research Question Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectresearchquestion.projectId });
                }
               
            }
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle", projectresearchquestion.projectId);
            return View(projectresearchquestion);
        }

        //
        // GET: /ModProject/ProjectResearchQuestion/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectResearchQuestion projectresearchquestion = db.ProjectResearchQuestions.Find(id);
            return View(projectresearchquestion);
        }

        //
        // POST: /ModProject/ProjectResearchQuestion/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectResearchQuestion projectresearchquestion = db.ProjectResearchQuestions.Find(id);
            db.ProjectResearchQuestions.Remove(projectresearchquestion);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectresearchquestion.projectResearchQuestionId);
            TempData["SuccessMessage"] = "Success!!  Project Research Question Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectresearchquestion.projectId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}