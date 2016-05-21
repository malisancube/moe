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
    public class SubjectTutorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/SubjectTutor/

        public ViewResult Index()
        {
            var subjecttutors = db.SubjectTutors.Include(s => s.Tutors).Include(s => s.Subjects);
            return View(subjecttutors.ToList());
        }

        //
        // GET: /Training/SubjectTutor/Details/5

        public ViewResult Details(Guid id)
        {
            SubjectTutor subjecttutor = db.SubjectTutors.Find(id);
            return View(subjecttutor);
        }

        //
        // GET: /Training/SubjectTutor/Create

        public ActionResult Create()
        {
            ViewBag.tutorId = new SelectList(db.Tutors, "tutorId", "lastName");
            ViewBag.subjectId = new SelectList(db.Subjects, "subjectId", "subjectCode");
            return View();
        } 

        //
        // POST: /Training/SubjectTutor/Create

        [HttpPost]
        public ActionResult Create(SubjectTutor subjecttutor)
        {
            if (ModelState.IsValid)
            {
                subjecttutor.subjectTutorId = Guid.NewGuid();
                db.SubjectTutors.Add(subjecttutor);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            ViewBag.tutorId = new SelectList(db.Tutors, "tutorId", "lastName", subjecttutor.tutorId);
            ViewBag.subjectId = new SelectList(db.Subjects, "subjectId", "subjectCode", subjecttutor.subjectId);
            return View(subjecttutor);
        }
        
        //
        // GET: /Training/SubjectTutor/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            SubjectTutor subjecttutor = db.SubjectTutors.Find(id);
            ViewBag.tutorId = new SelectList(db.Tutors, "tutorId", "lastName", subjecttutor.tutorId);
            ViewBag.subjectId = new SelectList(db.Subjects, "subjectId", "subjectCode", subjecttutor.subjectId);
            return View(subjecttutor);
        }

        //
        // POST: /Training/SubjectTutor/Edit/5

        [HttpPost]
        public ActionResult Edit(SubjectTutor subjecttutor)
        {
            if (ModelState.IsValid)
            {
                db.Entry(subjecttutor).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.tutorId = new SelectList(db.Tutors, "tutorId", "lastName", subjecttutor.tutorId);
            ViewBag.subjectId = new SelectList(db.Subjects, "subjectId", "subjectCode", subjecttutor.subjectId);
            return View(subjecttutor);
        }

        //
        // GET: /Training/SubjectTutor/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            SubjectTutor subjecttutor = db.SubjectTutors.Find(id);
            return View(subjecttutor);
        }

        //
        // POST: /Training/SubjectTutor/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            SubjectTutor subjecttutor = db.SubjectTutors.Find(id);
            db.SubjectTutors.Remove(subjecttutor);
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