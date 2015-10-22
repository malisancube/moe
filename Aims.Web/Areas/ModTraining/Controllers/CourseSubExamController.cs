namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;

    public class CourseSubExamController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly ActivityLog al = new ActivityLog();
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
                var name =
                    db.CourseSubExams.Where(
                        cs =>
                            cs.subExamName == coursesubexam.subExamName && cs.courseExamId == coursesubexam.courseExamId)
                        .Select(cs => cs.subExamName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Sub Exam [" + name + "] for this course exam exists";
                    return RedirectToAction("Edit", "CourseDetail",
                        new {db.CourseExams.Find(coursesubexam.courseExamId).courseId});
                }
                coursesubexam.courseSubExamId = Guid.NewGuid();
                db.CourseSubExams.Add(coursesubexam);
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    coursesubexam.courseSubExamId);
                return RedirectToAction("Edit", "CourseDetail",
                    new {db.CourseExams.Find(coursesubexam.courseExamId).courseId});
            }
            return View();
        }

        //
        // GET: /ModTraining/CourseSubExam/Edit/5

        public ActionResult Edit(Guid id)
        {
            var cse = db.CourseSubExams.Find(id);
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
                var name =
                    db.CourseSubExams.Where(
                        cs =>
                            cs.subExamName == coursesubexam.subExamName && cs.courseExamId == coursesubexam.courseExamId &&
                            cs.courseSubExamId != coursesubexam.courseSubExamId)
                        .Select(cs => cs.subExamName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Sub Exam [" + name + "] for this course exam exists";
                    return RedirectToAction("Edit", "CourseDetail",
                        new {db.CourseExams.Find(coursesubexam.courseExamId).courseId});
                }
                db.Entry(coursesubexam).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    coursesubexam.courseSubExamId);
                return RedirectToAction("Edit", "CourseDetail",
                    new {db.CourseExams.Find(coursesubexam.courseExamId).courseId});
            }
            return View(coursesubexam);
        }

        //
        // GET: /ModTraining/CourseSubExam/Delete/5

        public ActionResult Delete(Guid id)
        {
            var cse = db.CourseSubExams.Find(id);
            return View(cse);
        }

        //
        // POST: /ModTraining/CourseSubExam/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var cse = db.CourseSubExams.Find(id);
            db.CourseSubExams.Remove(cse);
            db.SaveChanges();
            return RedirectToAction("Edit", "CourseDetail", new {db.CourseExams.Find(cse.courseExamId).courseId});
        }
    }
}