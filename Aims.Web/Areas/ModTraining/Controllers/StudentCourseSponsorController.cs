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
    public class StudentCourseSponsorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/StudentCourseSponsor/

        public ViewResult Index()
        {
            var studentcoursesponsors = db.StudentCourseSponsors.Include(s => s.Sponsors);
            return View(studentcoursesponsors.ToList());
        }

        //
        // GET: /Training/StudentCourseSponsor/Details/5

        public ViewResult Details(Guid id)
        {
            StudentCourseSponsor studentcoursesponsor = db.StudentCourseSponsors.Find(id);
            return View(studentcoursesponsor);
        }

        //
        // GET: /Training/StudentCourseSponsor/Create

        public ActionResult Create()
        {
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName");
            ViewBag.sponsorId = new SelectList(db.Sponsors, "sponsorId", "sponsorName");
            return View();
        } 

        //
        // POST: /Training/StudentCourseSponsor/Create

        [HttpPost]
        public ActionResult Create(StudentCourseSponsor studentcoursesponsor)
        {
            if (ModelState.IsValid)
            {
                studentcoursesponsor.studentCourseSponsorId = Guid.NewGuid();
                db.StudentCourseSponsors.Add(studentcoursesponsor);
                db.SaveChanges();
                return RedirectToAction("Edit", "SponsorDetail", new { sponsorId=studentcoursesponsor.sponsorId});  
            }

          
            ViewBag.sponsorId = new SelectList(db.Sponsors, "sponsorId", "sponsorName", studentcoursesponsor.sponsorId);
            return View(studentcoursesponsor);
        }
        public JsonResult LoadAdmissionNumbers(string term)
        {
            //var admissions=db.StudentCourseAdmissions.Where(s=>s.admissionNo.StartsWith(term)).Select(s=>s.admissionNo)
            var admissions = (from st in db.StudentCourseAdmissions where st.admissionNo.StartsWith(term) && st.courseComplete==false select new { admissionNo = st.admissionNo }).Distinct().ToList();
            return Json(admissions, JsonRequestBehavior.AllowGet);
        }
        
        //
        // GET: /Training/StudentCourseSponsor/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            StudentCourseSponsor studentcoursesponsor = db.StudentCourseSponsors.Find(id);
          
            ViewBag.sponsorId = new SelectList(db.Sponsors, "sponsorId", "sponsorName", studentcoursesponsor.sponsorId);
            return View(studentcoursesponsor);
        }

        //
        // POST: /Training/StudentCourseSponsor/Edit/5

        [HttpPost]
        public ActionResult Edit(StudentCourseSponsor studentcoursesponsor)
        {
            if (ModelState.IsValid)
            {
                db.Entry(studentcoursesponsor).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "SponsorDetail", new { sponsorId = studentcoursesponsor.sponsorId });  
            }
         
            ViewBag.sponsorId = new SelectList(db.Sponsors, "sponsorId", "sponsorName", studentcoursesponsor.sponsorId);
            return View(studentcoursesponsor);
        }

        //
        // GET: /Training/StudentCourseSponsor/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            StudentCourseSponsor studentcoursesponsor = db.StudentCourseSponsors.Find(id);
            return View(studentcoursesponsor);
        }

        //
        // POST: /Training/StudentCourseSponsor/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            StudentCourseSponsor studentcoursesponsor = db.StudentCourseSponsors.Find(id);
            db.StudentCourseSponsors.Remove(studentcoursesponsor);
            db.SaveChanges();
            return RedirectToAction("Edit", "SponsorDetail", new { sponsorId = studentcoursesponsor.sponsorId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}