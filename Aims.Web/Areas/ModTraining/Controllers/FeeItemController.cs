using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModTraining.Models;
using Aims.Models;

namespace Aims.Areas.ModTraining.Controllers
{ 
    public class FeeItemController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/FeeItem/

        public ViewResult Index(Guid courseId)
        {
            var feeitems = db.FeeItems.Where(f=>f.CourseUnits.courseId.Equals(courseId));
            Course course=db.Courses.Find(courseId);
          ViewBag.courseName = course.courseName;
          ViewBag.courseId = courseId;
            return View(feeitems.ToList());
        }

        //
        // GET: /Training/FeeItem/Details/5

        public ViewResult Details(Guid id)
        {
            FeeItem feeitem = db.FeeItems.Find(id);
            return View(feeitem);
        }

        //
        // GET: /Training/FeeItem/Create

        public ActionResult Create(Guid courseUnitId)
        {
            ViewBag.courseUnitId = courseUnitId;
            ViewBag.courseUnitName = db.CourseUnits.Find(courseUnitId).Units.unitName;
            return View();
        } 

        //
        // POST: /Training/FeeItem/Create

        [HttpPost]
        public ActionResult Create(FeeItem feeitem)
        {
            if (ModelState.IsValid)
            {
                feeitem.courseFeeId = Guid.NewGuid();
                db.FeeItems.Add(feeitem);
                db.SaveChanges();
                return RedirectToAction("Edit", "CourseDetail", new { courseId=db.CourseUnits.Find(feeitem.courseUnitId).courseId});  
            }

            ViewBag.courseUnitId = new SelectList(db.CourseUnits, "courseUnitId", "courseUnitName", feeitem.courseUnitId);
            return View(feeitem);
        }
        
        //
        // GET: /Training/FeeItem/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            FeeItem feeitem = db.FeeItems.Find(id);
            ViewBag.courseUnitId = feeitem.courseUnitId;
            ViewBag.courseUnitName = db.CourseUnits.Find(feeitem.courseUnitId).Units.unitName;
           // ViewBag.courseUnitId = new SelectList(db.CourseUnits, "courseUnitId", "courseUnitName", feeitem.courseUnitId);
            return View(feeitem);
        }

        //
        // POST: /Training/FeeItem/Edit/5

        [HttpPost]
        public ActionResult Edit(FeeItem feeitem)
        {
            if (ModelState.IsValid)
            {
                db.Entry(feeitem).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "CourseDetail", new { courseId = db.CourseUnits.Find(feeitem.courseUnitId).courseId }); 
            }
            ViewBag.courseUnitId = new SelectList(db.CourseUnits, "courseUnitId", "courseUnitName", feeitem.courseUnitId);
            return View(feeitem);
        }

        //
        // GET: /Training/FeeItem/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            FeeItem feeitem = db.FeeItems.Find(id);
            return View(feeitem);
        }

        //
        // POST: /Training/FeeItem/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            FeeItem feeitem = db.FeeItems.Find(id);
            db.FeeItems.Remove(feeitem);
            db.SaveChanges();
            return RedirectToAction("Edit", "CourseDetail", new { courseId = db.CourseUnits.Find(feeitem.courseUnitId).courseId }); 
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}