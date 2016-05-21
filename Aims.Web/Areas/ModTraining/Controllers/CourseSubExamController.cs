using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Models;
using Aims.Areas.ModTraining.Models;
using System.Data;
using System.Reflection;
using System.Data.Entity;

namespace Aims.Areas.ModTraining.Controllers
{
    public class CourseSubExamController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModTraining/CourseSubExam/

        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /ModTraining/CourseSubExam/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModTraining/CourseSubExam/Create

        public ActionResult Create(Guid courseExamId)
        {
            ViewBag.courseExamId = courseExamId;
            ViewBag.examName = db.CourseExams.Find(courseExamId).Exams.examName;
            return View();
        }

        //
        // POST: /ModTraining/CourseSubExam/Create

        [HttpPost]
        public ActionResult Create(CourseSubExam coursesubexam)
        {

            if (ModelState.IsValid)
            {
                string name = db.CourseSubExams.Where(cs => cs.subExamName == coursesubexam.subExamName && cs.courseExamId == coursesubexam.courseExamId).Select(cs => cs.subExamName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Sub Exam [" + name + "] for this course exam exists";
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = db.CourseExams.Find(coursesubexam.courseExamId).courseId });
                }
                else
                {
                    coursesubexam.courseSubExamId = Guid.NewGuid();
                    db.CourseSubExams.Add(coursesubexam);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), coursesubexam.courseSubExamId);
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = db.CourseExams.Find(coursesubexam.courseExamId).courseId });
                }
               
            }
            return View();
        }

        //
        // GET: /ModTraining/CourseSubExam/Edit/5

        public ActionResult Edit(Guid id)
        {
            CourseSubExam cse = db.CourseSubExams.Find(id);
            ViewBag.courseExamId = cse.courseExamId;
            ViewBag.examName = db.CourseExams.Find(cse.courseExamId).Exams.examName;
            return View(cse);
        }

        //
        // POST: /ModTraining/CourseSubExam/Edit/5

        [HttpPost]
        public ActionResult Edit(CourseSubExam coursesubexam)
        {
            if (ModelState.IsValid)
            {
                string name = db.CourseSubExams.Where(cs => cs.subExamName == coursesubexam.subExamName && cs.courseExamId == coursesubexam.courseExamId && cs.courseSubExamId!=coursesubexam.courseSubExamId).Select(cs => cs.subExamName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Sub Exam [" + name + "] for this course exam exists";
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = db.CourseExams.Find(coursesubexam.courseExamId).courseId });
                }
                else
                {
                    db.Entry(coursesubexam).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), coursesubexam.courseSubExamId);
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = db.CourseExams.Find(coursesubexam.courseExamId).courseId });
                }
                
            }
            return View(coursesubexam);
        }

        //
        // GET: /ModTraining/CourseSubExam/Delete/5

        public ActionResult Delete(Guid id)
        {
            CourseSubExam cse = db.CourseSubExams.Find(id);
            return View(cse);
        }

        //
        // POST: /ModTraining/CourseSubExam/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            CourseSubExam cse = db.CourseSubExams.Find(id);
            db.CourseSubExams.Remove(cse);
            db.SaveChanges();
            return RedirectToAction("Edit", "CourseDetail", new { courseId = db.CourseExams.Find(cse.courseExamId).courseId });
        }
    }
}
