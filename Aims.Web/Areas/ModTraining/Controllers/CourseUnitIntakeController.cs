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
    public class CourseUnitIntakeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/CourseUnitIntake/

        public ViewResult Index()
        {
            return View(db.CourseUnitIntakes.ToList());
        }

        //
        // GET: /Training/CourseUnitIntake/Details/5

        public ViewResult Details(Guid id)
        {
            CourseUnitIntake courseunitintake = db.CourseUnitIntakes.Find(id);
            return View(courseunitintake);
        }

        //
        // GET: /Training/CourseUnitIntake/Create

        public ActionResult Create()
        {
            ViewBag.courseId = db.Courses.ToList();
            ViewBag.intakeId = db.CourseIntakes.ToList();
            ViewBag.courseUnitId = db.CourseUnits.ToList();
            return View();
        } 

        //
        // POST: /Training/CourseUnitIntake/Create

        [HttpPost]
        public ActionResult Create(CourseUnitIntake courseunitintake, Guid courseId)
        {
            if (ModelState.IsValid)
            {
                courseunitintake.courseUnitIntakeId = Guid.NewGuid();
                db.CourseUnitIntakes.Add(courseunitintake);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), courseunitintake.courseUnitIntakeId);
                return RedirectToAction("Edit", "CourseDetail", new { courseId = courseId });
            }

            return View(courseunitintake);
        }
        public ActionResult CreateCourse()
        {
            
            return View();
        }

        //
        // POST: /Training/CourseUnitIntake/Create

        [HttpPost]
        public ActionResult CreateCourse(CourseUnitIntake courseunitintake)
        {
            if (ModelState.IsValid)
            {
                courseunitintake.courseUnitIntakeId = Guid.NewGuid();
                db.CourseUnitIntakes.Add(courseunitintake);
                db.SaveChanges();
                return RedirectToAction("Edit", "CourseDetail", new { courseId=courseunitintake.CourseIntakes.courseId});
            }

            return View(courseunitintake);
        }
        
        //
        // GET: /Training/CourseUnitIntake/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            CourseUnitIntake courseunitintake = db.CourseUnitIntakes.Find(id);
            return View(courseunitintake);
        }

        //
        // POST: /Training/CourseUnitIntake/Edit/5

        [HttpPost]
        public ActionResult Edit(CourseUnitIntake courseunitintake)
        {
            if (ModelState.IsValid)
            {
                db.Entry(courseunitintake).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), courseunitintake.courseUnitIntakeId);
                return RedirectToAction("Edit", "CourseDetail", new { courseId = courseunitintake.CourseIntakes.courseId });
            }
            return View(courseunitintake);
        }
        [HttpPost]
        public ActionResult GetCourses()
        {


            return Json(new SelectList(db.Courses, "courseId", "courseName"));
        }

        //load all courseintakes based on course id
        public IList<CourseIntake> getCourseIntakes(Guid courseId)
        {
            var intakes = (from i in db.CourseIntakes where i.courseId.Equals(courseId) select i).ToList();

            return intakes;
        }


        //filter course intakes based on course id
        [AcceptVerbs(HttpVerbs.Get)]
        //public JsonResult LoadIntakesByCourseId(Guid courseId)
        //{
        //    var intakeList = this.getCourseIntakes(courseId);
        //    var intakeData = intakeList.Select(m => new SelectListItem() { Text = m.intakeName, Value = m.courseIntakeId.ToString() });
        //    return Json(intakeData, JsonRequestBehavior.AllowGet);
        //}
        public IList<CourseUnit> getCourseUnits(Guid courseId)
        {
            var units = (from u in db.CourseUnits where u.courseId.Equals(courseId) select u).ToList();

            return units;
        }


        public JsonResult GetCoursesList()
        {
            var courseList = db.Courses.ToList();
            var courseData = courseList.Select(c => new SelectListItem { Text = c.courseName.ToString(), Value = c.courseId.ToString() });
            return Json(courseData, JsonRequestBehavior.AllowGet);
        }
       
        //
        // GET: /Training/CourseUnitIntake/Delete/5
 
        public ActionResult Delete(Guid id,Guid courseId)
        {
            CourseUnitIntake courseunitintake = db.CourseUnitIntakes.Find(id);
            ViewBag.courseId = courseId;
            return View(courseunitintake);
        }

        //
        // POST: /Training/CourseUnitIntake/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id,Guid courseId)
        {            
            CourseUnitIntake courseunitintake = db.CourseUnitIntakes.Find(id);
            db.CourseUnitIntakes.Remove(courseunitintake);
            db.SaveChanges();
            return RedirectToAction("Edit", "CourseDetail", new { courseId = courseId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}