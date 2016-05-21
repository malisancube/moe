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
    public class ExamController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/Exam/

        public ViewResult Index()
        {
            return View(db.Exams.ToList());
        }

        //
        // GET: /Training/Exam/Details/5

        public ViewResult Details(Guid id)
        {
            Exam exam = db.Exams.Find(id);
            return View(exam);
        }

        //
        // GET: /Training/Exam/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /Training/Exam/Create

        [HttpPost]
        public ActionResult Create(Exam exam)
        {
            if (ModelState.IsValid)
            {
                exam.examId = Guid.NewGuid();
                db.Exams.Add(exam);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            return View(exam);
        }
        
        //
        // GET: /Training/Exam/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            Exam exam = db.Exams.Find(id);
            return View(exam);
        }

        //
        // POST: /Training/Exam/Edit/5

        [HttpPost]
        public ActionResult Edit(Exam exam)
        {
            if (ModelState.IsValid)
            {
                db.Entry(exam).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(exam);
        }

        //
        // GET: /Training/Exam/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            Exam exam = db.Exams.Find(id);
            return View(exam);
        }

        //
        // POST: /Training/Exam/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            Exam exam = db.Exams.Find(id);
            db.Exams.Remove(exam);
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