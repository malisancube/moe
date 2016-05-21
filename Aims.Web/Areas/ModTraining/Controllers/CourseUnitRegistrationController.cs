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
    public class CourseUnitRegistrationController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/CourseUnitRegistration/

        public ViewResult Index()
        {
            
            var courseunitregistrations = db.CourseUnitRegistrations.Include(c => c.CourseIntakes).Include(c=>c.Units);
            return View(courseunitregistrations.ToList());
        }

        //
        // GET: /Training/CourseUnitRegistration/Details/5

        public ViewResult Details(Guid id)
        {
            CourseUnitRegistration courseunitregistration = db.CourseUnitRegistrations.Find(id);
            return View(courseunitregistration);
        }

        //
        // GET: /Training/CourseUnitRegistration/Create

        public ActionResult Create(Guid intakeId, string admissionNo)
        {
            ViewBag.intakeName = db.CourseIntakes.Find(intakeId).courseIntakeName;
            var courseId = db.CourseIntakes.Find(intakeId).courseId;
            ViewBag.admissionNo = admissionNo;
            ViewBag.intakeId = intakeId;
            List<Unit> units = db.CourseUnits.Where(cu => cu.courseId == courseId).Select(cu => cu.Units).ToList();
            List<Unit> registeredUnits = db.CourseUnitRegistrations.Where(cu => cu.admissionNo == admissionNo).Select(cu=>cu.Units).ToList();
           // List<Unit> unregisteredUnits = units.
            ViewBag.units = units;
            return View();
        } 

        //
        // POST: /Training/CourseUnitRegistration/Create

        [HttpPost]
        public ActionResult Create(Guid intakeId, string admissionNo, List<Guid> unitId)
        {
            if (unitId.Count>0)
            {
                foreach (var item in unitId)
                {
                    string name = db.CourseUnitRegistrations.Where(cu => cu.admissionNo == admissionNo && cu.unitId == item).Select(cu=>cu.Units.unitName).FirstOrDefault();
                    if (String.IsNullOrEmpty(name))
                    {
                        CourseUnitRegistration cur = new CourseUnitRegistration();
                        cur.courseUnitRegistrationId = Guid.NewGuid();
                        cur.admissionNo = admissionNo;
                        cur.courseIntakeId = intakeId;
                        cur.unitId = item;
                        db.CourseUnitRegistrations.Add(cur);
                        db.SaveChanges();
                    }
                    
                }
                //TempData["SuccessMessage"] = "Success!!  Course Units Registered Successfully";
                return RedirectToAction("Edit", "StudentDetail", new {studentId=db.StudentCourseAdmissions.Where(sc=>sc.admissionNo==admissionNo).Select(sc=>sc.studentId).FirstOrDefault() });  
            }

           // ViewBag.studentId = new SelectList(db.Students, "studentId", "lastName", courseunitregistration.studentId);
            return View();
        }

        // GET: /Training/CourseUnitRegistration/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            CourseUnitRegistration courseunitregistration = db.CourseUnitRegistrations.Find(id);
           // ViewBag.studentId = new SelectList(db.Students, "studentId", "lastName", courseunitregistration.studentId);
            return View(courseunitregistration);
        }

        public ActionResult Invoice(Guid courseUnitId, string admissionNo)
        {
            ViewBag.admissionNo = admissionNo;

            List<FeeItem> fee = db.FeeItems.Where(f => f.CourseUnits.unitId == courseUnitId).ToList();
            var totalAmount = db.FeeItems.Where(f => f.CourseUnits.unitId == courseUnitId).Select(f=>f.amount).Sum();
            var currencyCode = db.StudentCourseAdmissions.Where(s => s.admissionNo == admissionNo).Select(s => s.CourseIntakes.Courses.currencyType).FirstOrDefault();
            //var currencyCode = db.CourseUnits.Find(courseUnitId).Courses.currencyType;
            ViewBag.fee = fee;
            ViewBag.totalAmount = totalAmount;
            ViewBag.currencyCode = currencyCode;
            return View();
        }

        public ActionResult ClearUnit(Guid id, Guid studentId)
        {
            CourseUnitRegistration cur = db.CourseUnitRegistrations.Find(id);
            cur.unitComplete = true;
            db.Entry(cur).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Edit", "StudentDetail", new { studentId=studentId});
        }
        //
        // POST: /Training/CourseUnitRegistration/Edit/5

        [HttpPost]
        public ActionResult Edit(CourseUnitRegistration courseunitregistration)
        {
            if (ModelState.IsValid)
            {
                db.Entry(courseunitregistration).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "StudentDetail", new {});
            }
          //  ViewBag.studentId = new SelectList(db.Students, "studentId", "lastName", courseunitregistration.stud);
            return View(courseunitregistration);
        }

        //
        // GET: /Training/CourseUnitRegistration/Delete/5
 
        public ActionResult Delete(Guid id, Guid studentId)
        {
            CourseUnitRegistration courseunitregistration = db.CourseUnitRegistrations.Find(id);
            ViewBag.studentId = studentId;
            return View(courseunitregistration);
        }

        //
        // POST: /Training/CourseUnitRegistration/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id, Guid studentId)
        {            
            CourseUnitRegistration courseunitregistration = db.CourseUnitRegistrations.Find(id);
            db.CourseUnitRegistrations.Remove(courseunitregistration);
            db.SaveChanges();
            return RedirectToAction("Edit", "StudentDetail", new { studentId = studentId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}