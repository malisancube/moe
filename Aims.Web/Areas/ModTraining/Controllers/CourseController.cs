using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModTraining.Models;
using Aims.Models;
using Aims.ViewModel;

namespace Aims.Areas.ModTraining.Controllers
{ 
    public class CourseController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /Training/Course/

        public ViewResult Index()
        {
            var courses = db.Courses.Include(c => c.ManagingUnits).Include(c => c.CourseTypes);
            bool authorised = usermanager.authorizeCourseAdmin(HttpContext.User.Identity.ToString(),"Index",null);
            ViewBag.authorised = authorised;
            return View(courses.ToList());
        }

        //
        // GET: /Training/Course/Details/5

        public ViewResult Details(Guid id)
        {
            Course course = db.Courses.Find(id);
            return View(course);
        }

        //
        // GET: /Training/Course/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeCourseAdmin(HttpContext.User.Identity.Name.ToString(),"Create",null);
            if (authorised == true)
            {
                ViewBag.managingUnitId = new SelectList(db.ManagingUnits, "managingUnitId", "managingUnitName");
                ViewBag.courseTypeId = new SelectList(db.CourseTypes, "courseTypeId", "courseTypeName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this course module";
                ViewBag.managingUnitId = new SelectList(db.ManagingUnits, "managingUnitId", "managingUnitName");
                ViewBag.courseTypeId = new SelectList(db.CourseTypes, "courseTypeId", "courseTypeName");
                return View();
            }
           
        } 

        //
        // POST: /Training/Course/Create

        [HttpPost]
        public ActionResult Create(Course course)
        {
            if (ModelState.IsValid)
            {
                string name = db.Courses.Where(c => c.courseName == course.courseName && c.courseCode == course.courseCode).Select(c => c.courseName).FirstOrDefault();
                string name1 = db.Courses.Where(c => c.courseCode == course.courseCode).Select(c => c.courseCode).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course with name ["+name+"] and code ["+course.courseCode+"] Exists";
                    return View("Create");
                }
                if (!String.IsNullOrEmpty(name1))
                {
                    TempData["FailMessage"] = "Failed!! Course Code [" + name1 + "] Exists";
                    return View("Create");
                }
                else
                {
                    course.courseId = Guid.NewGuid();
                    db.Courses.Add(course);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!!  Course Added Successfully";
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = course.courseId }); 
                }
               
            }

            ViewBag.managingUnitId = new SelectList(db.ManagingUnits, "managingUnitId", "managingUnitName", course.managingUnitId);
            ViewBag.courseTypeId = new SelectList(db.CourseTypes, "courseTypeId", "courseTypeName", course.courseTypeId);
            return View(course);
        }
        
        //
        // GET: /Training/Course/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeCourseAdmin(HttpContext.User.Identity.Name.ToString(), "Edit", id);
            if (authorised == true)
            {
                Course course = db.Courses.Find(id);
                ViewBag.managingUnitId = new SelectList(db.ManagingUnits, "managingUnitId", "managingUnitName", course.managingUnitId);
                ViewBag.courseTypeId = new SelectList(db.CourseTypes, "courseTypeId", "courseTypeName", course.courseTypeId);
                return View(course);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
               // ViewBag.managingUnitId = new SelectList(db.ManagingUnits, "managingUnitId", "managingUnitName", course.managingUnitId);
              //  ViewBag.courseTypeId = new SelectList(db.CourseTypes, "courseTypeId", "courseTypeName", course.courseTypeId);
                return View();
            }
           
        }

        //
        // POST: /Training/Course/Edit/5

        [HttpPost]
        public ActionResult Edit(Course course)
        {
            if (ModelState.IsValid)
            {
                string name = db.Courses.Where(c => c.courseName == course.courseName && c.courseCode == course.courseCode && c.courseId!=course.courseId).Select(c => c.courseName).FirstOrDefault();
                string name1 = db.Courses.Where(c => c.courseCode == course.courseCode && c.courseId!=course.courseId).Select(c => c.courseCode).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course with name [" + name + "] and code [" + course.courseCode + "] Exists";
                    return View("Edit");
                }
                if (!String.IsNullOrEmpty(name1))
                {
                    TempData["FailMessage"] = "Failed!! Course Code [" + name1 + "] Exists";
                    return View("Edit");
                }
                else
                {
                    db.Entry(course).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!!  Course Added Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            ViewBag.managingUnitId = new SelectList(db.ManagingUnits, "managingUnitId", "managingUnitName", course.managingUnitId);
            ViewBag.courseTypeId = new SelectList(db.CourseTypes, "courseTypeId", "courseTypeName", course.courseTypeId);
            return View(course);
        }
        public JsonResult GetCourses()
        {
            var courseList = db.Courses.ToList();
            var courseData = courseList.Select(c => new SelectListItem { Text = c.courseName.ToString(), Value = c.courseId.ToString() });
            return Json(courseData, JsonRequestBehavior.AllowGet);
        }

        //
        // GET: /Training/Course/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeCourseAdmin(HttpContext.User.Identity.Name.ToString(), "Delete", id);
            if (authorised == true)
            {
                Course course = db.Courses.Find(id);
                return View(course);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /Training/Course/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            Course course = db.Courses.Find(id);
            db.Courses.Remove(course);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!!  Course Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}