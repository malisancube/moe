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
    public class StudentCourseAdmissionController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/StudentCourseAdmission/

        public ViewResult Index()
        {
            var studentcourseadmissions = db.StudentCourseAdmissions.Include(s => s.Students);
            return View(studentcourseadmissions.ToList());
        }

        //
        // GET: /Training/StudentCourseAdmission/Details/5

        public ViewResult Details(Guid id)
        {
            StudentCourseAdmission studentcourseadmission = db.StudentCourseAdmissions.Find(id);
            return View(studentcourseadmission);
        }

        //
        // GET: /Training/StudentCourseAdmission/Create

        public ActionResult Create()
        {
            ViewBag.courseId = db.Courses.ToList();
            ViewBag.intakeId = db.CourseIntakes.ToList();
            ViewBag.studentId = new SelectList(db.Students, "studentId", "FullName");
            return View();
        } 

        //
        // POST: /Training/StudentCourseAdmission/Create

        [HttpPost]
        public ActionResult Create(StudentCourseAdmission studentcourseadmission)
        {
            if (ModelState.IsValid)
            {
                //Course course = db.Courses.Find(Guid.Parse(studentcourseadmission.courseId));
                studentcourseadmission.studentCourseAdmissionId = Guid.NewGuid();
              //  studentcourseadmission.courseId = courseName;
                db.StudentCourseAdmissions.Add(studentcourseadmission);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), studentcourseadmission.studentCourseAdmissionId);
                return RedirectToAction("Edit", "StudentDetail", new { studentId=studentcourseadmission.studentId});  
            }

            ViewBag.studentId = new SelectList(db.Students, "studentId", "lastName", studentcourseadmission.studentId);
            return View(studentcourseadmission);
        }
        public ActionResult Complete(Guid studentCourseAdmissionId)
        {
            StudentCourseAdmission sca = db.StudentCourseAdmissions.Find(studentCourseAdmissionId);
            sca.courseComplete = true;
            db.Entry(sca).State = EntityState.Modified;
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), studentCourseAdmissionId);
            return RedirectToAction("Edit", "StudentDetail", new { studentId = sca.studentId }); 
        }
        
        
        //
        // GET: /Training/StudentCourseAdmission/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            StudentCourseAdmission studentcourseadmission = db.StudentCourseAdmissions.Find(id);
            ViewBag.studentId = new SelectList(db.Students, "studentId", "lastName", studentcourseadmission.studentId);
            return View(studentcourseadmission);
        }

        //
        // POST: /Training/StudentCourseAdmission/Edit/5

        [HttpPost]
        public ActionResult Edit(StudentCourseAdmission studentcourseadmission)
        {
            if (ModelState.IsValid)
            {
                db.Entry(studentcourseadmission).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.studentId = new SelectList(db.Students, "studentId", "lastName", studentcourseadmission.studentId);
            return View(studentcourseadmission);
        }

        //
        // GET: /Training/StudentCourseAdmission/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            StudentCourseAdmission studentcourseadmission = db.StudentCourseAdmissions.Find(id);
            return View(studentcourseadmission);
        }
        [HttpPost]
        public ActionResult GetCourses()
        {
           

            return Json(new SelectList(db.Courses, "courseId", "courseName"));
        }

        //load all courseintakes based on course id
        public IList<CourseIntake> getCourseIntakes(Guid courseId)
        {
            var intakes = (from i in db.CourseIntakes where i.courseId.Equals(courseId) && i.closed==false
                           select i).Distinct().ToList();

            return intakes;
        }


        //filter course intakes based on course id
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult LoadIntakesByCourseId(string courseId)
        {
            var intakeList = this.getCourseIntakes(Guid.Parse(courseId));
            var intakeData = intakeList.Select(m => new SelectListItem() { Text = m.courseIntakeName, Value = m.courseIntakeId.ToString() });
            return Json(intakeData, JsonRequestBehavior.AllowGet);
        }
        // POST: /Training/StudentCourseAdmission/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            StudentCourseAdmission studentcourseadmission = db.StudentCourseAdmissions.Find(id);
            db.StudentCourseAdmissions.Remove(studentcourseadmission);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), studentcourseadmission.studentCourseAdmissionId);
            return RedirectToAction("Edit", "StudentDetail", new { studentId = studentcourseadmission.studentId }); 
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}