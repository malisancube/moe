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
    public class TutorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /Training/Tutor/

        public ViewResult Index()
        {
            return View(db.Tutors.ToList());
        }

        //
        // GET: /Training/Tutor/Details/5

        public ViewResult Details(Guid id)
        {
            Tutor tutor = db.Tutors.Find(id);
            return View(tutor);
        }

        //
        // GET: /Training/Tutor/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /Training/Tutor/Create

        [HttpPost]
        public ActionResult Create(Tutor tutor)
        {
            if (ModelState.IsValid)
            {
                tutor.tutorId = Guid.NewGuid();
                db.Tutors.Add(tutor);
                db.SaveChanges();
                return RedirectToAction("Edit", "TutorDetail", new { tutorId=tutor.tutorId});  
            }

            return View(tutor);
        }
        
        //
        // GET: /Training/Tutor/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            Tutor tutor = db.Tutors.Find(id);
            return View(tutor);
        }

        //
        // POST: /Training/Tutor/Edit/5

        [HttpPost]
        public ActionResult Edit(Tutor tutor)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tutor).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "TutorDetail", new { tutorId = tutor.tutorId });  
            }
            return View(tutor);
        }

        //
        // GET: /Training/Tutor/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            Tutor tutor = db.Tutors.Find(id);
            return View(tutor);
        }

        //
        // POST: /Training/Tutor/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            Tutor tutor = db.Tutors.Find(id);
            db.Tutors.Remove(tutor);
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