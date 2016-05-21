using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModTraining.ViewModels;
using Aims.Models;
using Aims.Areas.ModTraining.Models;
using System.Data;
using System.Data.Entity;

namespace Aims.Areas.ModTraining.Controllers
{
    public class StudentDetailController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        //
        // GET: /Training/StudentDetail/

        public ActionResult Index(Guid studentId)
        {
            StudentDetail sd = new StudentDetail();
            sd.student = sd.getStudentById(studentId);
            sd.studentAttributes = sd.getStudentAttributeById(studentId);
            sd.studentCourseAdmissions = sd.getStudentCourseAdmissionById(studentId);
            sd.studentCertificates = sd.getCertificateById(studentId);
            sd.studentContacts = sd.getStudentContactsById(studentId);
            //sd.courseUnitRegistations = sd.getUnitRegistrationById(studentId);

           
            return View(sd);
        }

        //
        // GET: /Training/StudentDetail/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /Training/StudentDetail/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /Training/StudentDetail/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
        
        //
        // GET: /Training/StudentDetail/Edit/5
 
        public ActionResult Edit(Guid studentId)
        {
            StudentDetail sd = new StudentDetail();
            sd.student = sd.getStudentById(studentId);
            sd.studentAttributes = sd.getStudentAttributeById(studentId);
            sd.studentCourseAdmissions = sd.getStudentCourseAdmissionById(studentId);
            sd.studentCertificates = sd.getCertificateById(studentId);
           // sd.courseUnitRegistations = sd.getUnitRegistrationById(studentId);
            sd.studentAttributeTypes = sd.getStudentAttributeType();
            sd.studentContacts = sd.getStudentContactsById(studentId);
            ViewBag.studentAttributeTypeId = new SelectList(db.StudentAttributeTypes, "studentAttributeTypeId", "attributeName");
            ViewBag.studentContactTypeId = new SelectList(db.StudentContactTypes, "studentContactTypeId", "studentContactTypeName");
            ViewBag.courseIntakeId = new SelectList(db.CourseIntakes.Where(ci => ci.closed != true || ci.endDate < DateTime.Now), "courseIntakeId", "courseIntakeName");
            ViewBag.courseAdmissions = new SelectList(db.StudentCourseAdmissions.Where(sc => sc.studentId == studentId && sc.courseComplete == true).Select(sc => sc.CourseIntakes.Courses), "courseId", "courseName");
            ViewBag.contactTypeId = new SelectList(db.ContactTypes, "contactTypeId", "contactTypeName");
            foreach (var item in sd.studentCourseAdmissions)
            {
                if (item.courseComplete == false)
                {
                    CourseCompleted(item.studentCourseAdmissionId);
                }
                
            }
            return View(sd);
        }

        public void CourseCompleted(Guid studentCourseAdmissionId)
        {
            StudentCourseAdmission sca = db.StudentCourseAdmissions.Find(studentCourseAdmissionId);
            int a = db.CourseUnits.Where(cu => cu.courseId == sca.CourseIntakes.courseId).Count();
            int b = db.CourseUnitRegistrations.Where(cu => cu.admissionNo == sca.admissionNo && cu.unitComplete==true).Count();
            if (a == b)
            {
                sca.courseComplete = true;
                db.Entry(sca).State = EntityState.Modified;
                db.SaveChanges();
            }

        }
        //
        // POST: /Training/StudentDetail/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here
 
                return RedirectToAction("Index");
             }
            catch
            {
                return View();
            }
        }

        //
        // GET: /Training/StudentDetail/Delete/5
 
        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /Training/StudentDetail/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here
 
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
