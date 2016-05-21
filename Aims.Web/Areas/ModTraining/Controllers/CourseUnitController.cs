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
    public class CourseUnitController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/CourseUnit/

        public ViewResult Index()
        {
            var courseunits = db.CourseUnits.Include(c => c.Courses).Include(c => c.Units);
            return View(courseunits.ToList());
        }

        //
        // GET: /Training/CourseUnit/Details/5

        public ViewResult Details(Guid id)
        {
            CourseUnit courseunit = db.CourseUnits.Find(id);
            return View(courseunit);
        }

        //
        // GET: /Training/CourseUnit/Create

        public ActionResult Create()
        {
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName");
            ViewBag.courseUnitTypeId = new SelectList(db.CourseUnitTypes, "courseUnitTypeId", "courseUnitTypeName");
            return View();
        } 

        //
        // POST: /Training/CourseUnit/Create

        [HttpPost]
        public ActionResult Create(CourseUnit courseunit)
        {
            if (ModelState.IsValid)
            {
                string unitName = db.CourseUnits.Where(cu => cu.unitId == courseunit.unitId && cu.courseId==courseunit.courseId).Select(cu => cu.Units.unitName).FirstOrDefault();
                if (!String.IsNullOrEmpty(unitName))
                {
                    TempData["FailMessage"] = "Failed!! The course unit [" + unitName + "] has already been added to this course";
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = courseunit.courseId }); 
                }
                else
                {
                    courseunit.courseUnitId = Guid.NewGuid();
                    db.CourseUnits.Add(courseunit);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Course Unit Added Successfully";
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), courseunit.courseUnitId);
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = courseunit.courseId }); 
                }
                
            }

            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", courseunit.courseId);
           // ViewBag.courseUnitTypeId = new SelectList(db.CourseUnitTypes, "courseUnitTypeId", "courseUnitTypeName", courseunit.courseUnitTypeId);
            return View(courseunit);
        }
        
        //
        // GET: /Training/CourseUnit/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            CourseUnit courseunit = db.CourseUnits.Find(id);
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", courseunit.courseId);
          //  ViewBag.courseUnitTypeId = new SelectList(db.CourseUnitTypes, "courseUnitTypeId", "courseUnitTypeName", courseunit.courseUnitTypeId);
            return View(courseunit);
        }

        //
        // POST: /Training/CourseUnit/Edit/5

        [HttpPost]
        public ActionResult Edit(CourseUnit courseunit)
        {
            if (ModelState.IsValid)
            {
                db.Entry(courseunit).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "CourseDetail", new { courseId = courseunit.courseId }); 
            }
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", courseunit.courseId);
           // ViewBag.courseUnitTypeId = new SelectList(db.CourseUnitTypes, "courseUnitTypeId", "courseUnitTypeName", courseunit.courseUnitTypeId);
            return View(courseunit);
        }
        public JsonResult GetCourseUnitTypes()
        {
            var courseUnitTypeList = db.CourseUnitTypes.ToList();
            var courseUnitTypeData = courseUnitTypeList.Select(cut => new SelectListItem { Text = cut.courseUnitTypeName.ToString(), Value = cut.courseUnitTypeId.ToString() });
            return Json(courseUnitTypeData, JsonRequestBehavior.AllowGet);
        }
        public string DeleteData(Guid id)
        {
            try
            {
                CourseUnit cu = db.CourseUnits.Find(id);
                if (cu == null)
                    return "Course Unit cannot be found";
                db.CourseUnits.Remove(cu);
                db.SaveChanges();
                return "Successfully deleted course unit";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        

        //
        // GET: /Training/CourseUnit/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            CourseUnit courseunit = db.CourseUnits.Find(id);
            return View(courseunit);
        }

        //
        // POST: /Training/CourseUnit/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            CourseUnit courseunit = db.CourseUnits.Find(id);
            db.CourseUnits.Remove(courseunit);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), courseunit.courseUnitId);
            TempData["SuccessMessage"] = "Success!! Course Unit Deleted Successfully";
            return RedirectToAction("Edit", "CourseDetail", new { courseId = courseunit.courseId }); 
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}