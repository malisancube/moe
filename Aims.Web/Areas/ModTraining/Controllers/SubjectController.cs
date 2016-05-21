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
    public class SubjectController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/Subject/

        public ViewResult Index()
        {
            return View(db.Subjects.ToList());
        }

        //
        // GET: /Training/Subject/Details/5

        public ViewResult Details(Guid id)
        {
            Subject subject = db.Subjects.Find(id);
            return View(subject);
        }

        //
        // GET: /Training/Subject/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /Training/Subject/Create

        [HttpPost]
        public ActionResult Create(Subject subject)
        {
            if (ModelState.IsValid)
            {
                subject.subjectId = Guid.NewGuid();
                db.Subjects.Add(subject);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            return View(subject);
        }
        
        //
        // GET: /Training/Subject/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            Subject subject = db.Subjects.Find(id);
            return View(subject);
        }

        //
        // POST: /Training/Subject/Edit/5

        [HttpPost]
        public ActionResult Edit(Subject subject)
        {
            if (ModelState.IsValid)
            {
                db.Entry(subject).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(subject);
        }

        //
        // GET: /Training/Subject/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            Subject subject = db.Subjects.Find(id);
            return View(subject);
        }

        //
        // POST: /Training/Subject/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            Subject subject = db.Subjects.Find(id);
            db.Subjects.Remove(subject);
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