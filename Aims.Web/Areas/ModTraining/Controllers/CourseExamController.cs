using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModTraining.Models;
using Aims.Models;
using System.Reflection;

namespace Aims.Areas.ModTraining.Controllers
{ 
    public class CourseExamController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/CourseExam/

        public ViewResult Index()
        {
            var courseexams = db.CourseExams.Include(c => c.Courses).Include(c => c.Exams);
            return View(courseexams.ToList());
        }
        public JsonResult GetExams()
        {
            var examList = db.Exams.ToList();
            var examData = examList.Select(e => new SelectListItem { Text = e.examName.ToString(), Value = e.examId.ToString() });
            return Json(examData, JsonRequestBehavior.AllowGet);
        }
        //
        //
        // GET: /Training/CourseExam/Details/5

        public ViewResult Details(Guid id)
        {
            CourseExam courseexam = db.CourseExams.Find(id);
            return View(courseexam);
        }

        //
        // GET: /Training/CourseExam/Create

        public ActionResult Create()
        {
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName");
            ViewBag.examId = new SelectList(db.Exams, "examId", "examName");
            return View();
        } 

        //
        // POST: /Training/CourseExam/Create

        [HttpPost]
        public ActionResult Create(CourseExam courseexam)
        {
            if (ModelState.IsValid)
            {
                string name = db.CourseExams.Where(ce => ce.courseId == courseexam.courseId && ce.examId == courseexam.examId).Select(ce => ce.Exams.examName).FirstOrDefault();
              if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Exam with name [" + name + "] for this course exists";
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = courseexam.courseId }); 
                }
              else
              {
                  courseexam.courseExamId = Guid.NewGuid();
                  db.CourseExams.Add(courseexam);
                  db.SaveChanges();
                  al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), courseexam.courseExamId);
                  TempData["SuccessMessage"] = "Success!! Course Exam Added Successfully";
                  return RedirectToAction("Edit", "CourseDetail", new { courseId = courseexam.courseId }); 
              }
                 
            }

            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", courseexam.courseId);
            ViewBag.examId = new SelectList(db.Exams, "examId", "examName", courseexam.examId);
            return View(courseexam);
        }

        public string DeleteData(Guid id)
        {
            try
            {
                CourseExam ce = db.CourseExams.Find(id);
                if (ce == null)
                    return "Course Exam cannot be found";
                db.CourseExams.Remove(ce);
                db.SaveChanges();
                return "Successfully deleted course exam";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        
        //
        // GET: /Training/CourseExam/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            CourseExam courseexam = db.CourseExams.Find(id);
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", courseexam.courseId);
            ViewBag.examId = new SelectList(db.Exams, "examId", "examName", courseexam.examId);
            return View(courseexam);
        }

        //
        // POST: /Training/CourseExam/Edit/5

        [HttpPost]
        public ActionResult Edit(CourseExam courseexam)
        {
            if (ModelState.IsValid)
            {
                db.Entry(courseexam).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), courseexam.courseExamId);
                return RedirectToAction("Edit", "CourseDetail", new { courseId=courseexam.courseId});  
            }
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", courseexam.courseId);
            ViewBag.examId = new SelectList(db.Exams, "examId", "examName", courseexam.examId);
            return View(courseexam);
        }

        //
        // GET: /Training/CourseExam/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            CourseExam courseexam = db.CourseExams.Find(id);
            return View(courseexam);
        }

        //
        // POST: /Training/CourseExam/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            CourseExam courseexam = db.CourseExams.Find(id);
            db.CourseExams.Remove(courseexam);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), courseexam.courseExamId);
            TempData["SuccessMessage"] = "Success!! Course Exam Deleted Successfully";
            return RedirectToAction("Edit", "CourseDetail", new { courseId=courseexam.courseId});  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}