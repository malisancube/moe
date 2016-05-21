using Aims.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProject.Models;
using System.Reflection;

namespace Aims.Areas.ModProject.Controllers
{
    public class ProjectLessonController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProject/ProjectLesson/

        public ActionResult Index()
        {
            var projectlessons = db.ProjectLessons.Include(p => p.Projects);
            return View(projectlessons.ToList());
        }

        //
        // GET: /ModProject/ProjectLesson/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModProject/ProjectLesson/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModProject/ProjectLesson/Create

        [HttpPost]
        public ActionResult Create(ProjectLesson projectlesson)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectLessons.Where(p => p.projectLessonName == projectlesson.projectLessonName && p.projectId == projectlesson.projectId).Select(p => p.projectLessonName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Lesson with Name [" + name + "] Exists.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlesson.projectId });
                }
                else
                {
                    projectlesson.Id = Guid.NewGuid();
                    db.ProjectLessons.Add(projectlesson);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectlesson.Id);
                   // TempData["SuccessMessage"] = "Success!!  Project Lesson Added Successfully";
                    //return RedirectToAction("Edit", "ProjectDetail", new { Id = projectlesson.Id });
                }

            }

            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectlesson.projectId);
            return View(projectlesson);
        }

        [HttpPost]
        public JsonResult PostJson(ProjectLesson projectlesson)
        {
            string result = "";
            if (ModelState.IsValid)
            {
                string name = db.ProjectLessons.Where(p => p.projectLessonName == projectlesson.projectLessonName && p.projectId == projectlesson.projectId).Select(p => p.projectLessonName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    result = "Failed!! Project Lesson with Name [" + name + "] Exists.";
                    //return Json(TempData["FailMessage"],JsonRequestBehavior.AllowGet);
                }
                else
                {
                    projectlesson.Id = Guid.NewGuid();
                    db.ProjectLessons.Add(projectlesson);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectlesson.Id);
                    result = "Success!!  Project Lesson Added Successfully";
                    // return Json(TempData["SuccessMessage"],JsonRequestBehavior.AllowGet);
                }

            }

            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectlesson.projectId);
           // return RedirectToAction("Edit", "ProjectDetail", new { Id = projectlesson.Id });
            return Json(result,"json");
        }
        //
        // GET: /ModProject/ProjectLesson/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModProject/ProjectLesson/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectLesson projectlesson)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectLessons.Where(p => p.projectLessonName == projectlesson.projectLessonName && p.Id != projectlesson.Id && p.projectId == projectlesson.projectId).Select(p => p.projectLessonName).FirstOrDefault();
                string name1 = db.ProjectLessons.Where(p => p.projectLessonName == projectlesson.projectLessonName && p.Id == projectlesson.Id && p.projectId == projectlesson.projectId).Select(p => p.projectLessonName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Lesson with Name [" + name + "] Exists.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlesson.projectId });
                }
                if (!String.IsNullOrEmpty(name1))
                {
                    TempData["WarningMessage"] = "No Changes Made to Project Lesson [" + name1 + "].";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlesson.projectId });
                }
                else
                {
                    db.Entry(projectlesson).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectlesson.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Lesson Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlesson.projectId });
                }

            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectlesson.projectId);
            return View(projectlesson);
        }

        //
        // GET: /ModProject/ProjectLesson/Delete/5

        public ActionResult Delete(Guid id)
        {
            ProjectLesson projectlesson = db.ProjectLessons.Find(id);
            return View(projectlesson);
        }

        //
        // POST: /ModProject/ProjectLesson/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            ProjectLesson projectlesson = db.ProjectLessons.Find(id);
            db.ProjectLessons.Remove(projectlesson);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectlesson.Id);
            TempData["SuccessMessage"] = "Success!!  Project Lesson Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlesson.projectId }); 
        }
    }
}
