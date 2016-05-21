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
    public class CourseIntakeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/CourseIntake/

        public ViewResult Index()
        {
            var courseintakes = db.CourseIntakes.Include(c => c.Courses);
            return View(courseintakes.ToList());
        }

        //
        // GET: /Training/CourseIntake/Details/5

        public ViewResult Details(Guid id)
        {
            CourseIntake courseintake = db.CourseIntakes.Find(id);
            return View(courseintake);
        }

        //
        // GET: /Training/CourseIntake/Create

        public ActionResult Create()
        {
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName");
            return View();
        }

        public ActionResult CloseIntake(Guid intakeId, Guid courseId)
        {
            CourseIntake ci = db.CourseIntakes.Find(intakeId);
            ci.closed = true;
            db.Entry(ci).State = EntityState.Modified;
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), intakeId);
            return RedirectToAction("Edit", "CourseDetail", new { courseId = courseId });
        }

        //
        // POST: /Training/CourseIntake/Create

        [HttpPost]
        public ActionResult Create(CourseIntake courseintake)
        {
            if (ModelState.IsValid)
            {
                string name = db.CourseIntakes.Where(ci => ci.courseIntakeName == courseintake.courseIntakeName && ci.courseId == courseintake.courseId).Select(ci => ci.courseIntakeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Intake with name [" + name + "] for this course exists";
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = courseintake.courseId });  
                }
                else
                {
                    courseintake.courseIntakeId = Guid.NewGuid();
                    db.CourseIntakes.Add(courseintake);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), courseintake.courseIntakeId);
                    TempData["SuccessMessage"] = "Success!! Course Intake Added Successfully";
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = courseintake.courseId });  
                }
                
            }

            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", courseintake.courseId);
            return View(courseintake);
        }

        public string DeleteData(Guid id)
        {
            try
            {
                CourseIntake ci = db.CourseIntakes.Find(id);
                if (ci == null)
                    return "Course Intake cannot be found";
                db.CourseIntakes.Remove(ci);
                db.SaveChanges();
                return "Successfully deleted course Intake";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        
        //
        // GET: /Training/CourseIntake/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            CourseIntake courseintake = db.CourseIntakes.Find(id);
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", courseintake.courseId);
            return View(courseintake);
        }

        //
        // POST: /Training/CourseIntake/Edit/5

        [HttpPost]
        public ActionResult Edit(CourseIntake courseintake)
        {
            if (ModelState.IsValid)
            {
                string name = db.CourseIntakes.Where(ci => ci.courseIntakeName == courseintake.courseIntakeName && ci.courseId == courseintake.courseId && ci.courseIntakeId != courseintake.courseIntakeId).Select(ci => ci.courseIntakeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Intake with name [" + name + "] for this course exists";
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = courseintake.courseId });  
                }
                else
                {
                    db.Entry(courseintake).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), courseintake.courseIntakeId);
                    TempData["SuccessMessage"] = "Success!! Course Intake Edited Successfully";
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = courseintake.courseId });
                }
               
            }
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", courseintake.courseId);
            return View(courseintake);
        }

        //
        // GET: /Training/CourseIntake/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            CourseIntake courseintake = db.CourseIntakes.Find(id);
            return View(courseintake);
        }

        //
        // POST: /Training/CourseIntake/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            CourseIntake courseintake = db.CourseIntakes.Find(id);
            db.CourseIntakes.Remove(courseintake);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Course Intake Deleted Successfully";
            return RedirectToAction("Edit", "CourseDetail", new { courseId = courseintake.courseId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}