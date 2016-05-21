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
    public class StudentCertificateController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/StudentCertificate/

        public ViewResult Index()
        {
            var studentcertificates = db.StudentCertificates;
            return View(studentcertificates.ToList());
        }

        //
        // GET: /Training/StudentCertificate/Details/5

        public ViewResult Details(Guid id)
        {
            StudentCertificate studentcertificate = db.StudentCertificates.Find(id);
            return View(studentcertificate);
        }

        //
        // GET: /Training/StudentCertificate/Create

        public ActionResult Create(Guid studentCourceAdmissionId, string courseTitle)
        {
            var studentAdmission = db.StudentCourseAdmissions.Find(studentCourceAdmissionId);
            ViewBag.studentAdmission = studentAdmission;
            ViewBag.courseTitle = courseTitle;
            return View();
        } 

        //
        // POST: /Training/StudentCertificate/Create

        [HttpPost]
        public ActionResult Create(StudentCertificate studentcertificate)
        {
            if (ModelState.IsValid)
            {
             //   Guid studentAdmissionId=db.StudentCourseAdmissions.Where()
                studentcertificate.studentCertficateId = Guid.NewGuid();
                studentcertificate.dateCollected = DateTime.Now;
                db.StudentCertificates.Add(studentcertificate);
                db.SaveChanges();
                return RedirectToAction("Edit", "StudentDetail", new { studentId=studentcertificate.studentId});  
            }

           // ViewBag.courseAdmissionId = new SelectList(db.StudentCourseAdmissions, "courseAdmissionId", "courseId", studentcertificate.courseAdmissionId);
            return View(studentcertificate);
        }
        
        //
        // GET: /Training/StudentCertificate/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            StudentCertificate studentcertificate = db.StudentCertificates.Find(id);
           // ViewBag.courseAdmissionId = new SelectList(db.StudentCourseAdmissions, "courseAdmissionId", "courseId", studentcertificate.courseAdmissionId);
            return View(studentcertificate);
        }

        //
        // POST: /Training/StudentCertificate/Edit/5

        [HttpPost]
        public ActionResult Edit(StudentCertificate studentcertificate)
        {
            if (ModelState.IsValid)
            {
                db.Entry(studentcertificate).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
           // ViewBag.courseAdmissionId = new SelectList(db.StudentCourseAdmissions, "courseAdmissionId", "courseId", studentcertificate.courseAdmissionId);
            return View(studentcertificate);
        }

        //
        // GET: /Training/StudentCertificate/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            StudentCertificate studentcertificate = db.StudentCertificates.Find(id);
            return View(studentcertificate);
        }

        //
        // POST: /Training/StudentCertificate/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            StudentCertificate studentcertificate = db.StudentCertificates.Find(id);
            db.StudentCertificates.Remove(studentcertificate);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}