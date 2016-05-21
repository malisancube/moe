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
    public class UnitSubjectController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /Training/UnitSubject/

        public ViewResult Index(Guid unitId)
        {
            var unit = db.Units.Find(unitId);
            var unitsubjects = db.UnitSubjects.Include(u => u.Units).Include(u => u.Subjects).Where(u=>u.unitId==unitId);
            ViewBag.unit = unit;
            ViewBag.subjectId = new SelectList(db.Subjects, "subjectId", "subjectName");
            return View(unitsubjects.ToList());
        }

        //
        // GET: /Training/UnitSubject/Details/5

        public ViewResult Details(Guid id)
        {
            UnitSubject unitsubject = db.UnitSubjects.Find(id);
            return View(unitsubject);
        }

        //
        // GET: /Training/UnitSubject/Create

        public ActionResult Create(Guid unitId)
        {
            var unit = db.Units.Find(unitId);
            var unitsubjects = db.UnitSubjects.Include(u => u.Units).Include(u => u.Subjects).Where(u => u.unitId == unitId).ToList();
            ViewBag.unit = unit;
            ViewBag.subjectId = new SelectList(db.Subjects, "subjectId", "subjectName");
            ViewBag.unitsubjects = unitsubjects;
            return View();
        } 

        //
        // POST: /Training/UnitSubject/Create

        [HttpPost]
        public ActionResult Create(UnitSubject unitsubject)
        {
            if (ModelState.IsValid)
            {
                string name = db.UnitSubjects.Where(u => u.unitId == unitsubject.unitId && u.subjectId == unitsubject.subjectId).Select(u => u.Subjects.subjectName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! This subject ["+name+"] is already added to this unit";
                    return RedirectToAction("Create", "UnitSubject", new { unitId = unitsubject.unitId });
                }
                else
                {
                    unitsubject.unitSubjectId = Guid.NewGuid();
                    db.UnitSubjects.Add(unitsubject);
                    db.SaveChanges();
                    return RedirectToAction("Create", "UnitSubject", new { unitId=unitsubject.unitId});  
                }
               
            }

           // ViewBag.courseUnitId = new SelectList(db.CourseUnits, "courseUnitId", "courseUnitName", unitsubject.courseUnitId);
            ViewBag.subjectId = new SelectList(db.Subjects, "subjectId", "subjectCode", unitsubject.subjectId);
            return View(unitsubject);
        }
        
        //
        // GET: /Training/UnitSubject/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            UnitSubject unitsubject = db.UnitSubjects.Find(id);
           // ViewBag.courseUnitId = new SelectList(db.CourseUnits, "courseUnitId", "courseUnitName", unitsubject.courseUnitId);
            ViewBag.subjectId = new SelectList(db.Subjects, "subjectId", "subjectCode", unitsubject.subjectId);
            return View(unitsubject);
        }

        //
        // POST: /Training/UnitSubject/Edit/5

        [HttpPost]
        public ActionResult Edit(UnitSubject unitsubject)
        {
            if (ModelState.IsValid)
            {
                db.Entry(unitsubject).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
          //  ViewBag.courseUnitId = new SelectList(db.CourseUnits, "courseUnitId", "courseUnitName", unitsubject.courseUnitId);
            ViewBag.subjectId = new SelectList(db.Subjects, "subjectId", "subjectCode", unitsubject.subjectId);
            return View(unitsubject);
        }

        //
        // GET: /Training/UnitSubject/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            UnitSubject unitsubject = db.UnitSubjects.Find(id);
            return View(unitsubject);
        }

        //
        // POST: /Training/UnitSubject/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            UnitSubject unitsubject = db.UnitSubjects.Find(id);
            db.UnitSubjects.Remove(unitsubject);
            db.SaveChanges();
            return RedirectToAction("Create", "UnitSubject", new { unitId = unitsubject.unitId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}