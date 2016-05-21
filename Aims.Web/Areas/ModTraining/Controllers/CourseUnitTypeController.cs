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
    public class CourseUnitTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/CourseUnitType/

        public ViewResult Index()
        {
            return View(db.CourseUnitTypes.ToList());
        }

        //
        // GET: /Training/CourseUnitType/Details/5

        public ViewResult Details(Guid id)
        {
            CourseUnitType courseunittype = db.CourseUnitTypes.Find(id);
            return View(courseunittype);
        }

        //
        // GET: /Training/CourseUnitType/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /Training/CourseUnitType/Create

        [HttpPost]
        public ActionResult Create(CourseUnitType courseunittype)
        {
            if (ModelState.IsValid)
            {
                courseunittype.courseUnitTypeId = Guid.NewGuid();
                db.CourseUnitTypes.Add(courseunittype);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            return View(courseunittype);
        }
        
        //
        // GET: /Training/CourseUnitType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            CourseUnitType courseunittype = db.CourseUnitTypes.Find(id);
            return View(courseunittype);
        }

        //
        // POST: /Training/CourseUnitType/Edit/5

        [HttpPost]
        public ActionResult Edit(CourseUnitType courseunittype)
        {
            if (ModelState.IsValid)
            {
                db.Entry(courseunittype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(courseunittype);
        }

        //
        // GET: /Training/CourseUnitType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            CourseUnitType courseunittype = db.CourseUnitTypes.Find(id);
            return View(courseunittype);
        }

        //
        // POST: /Training/CourseUnitType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            CourseUnitType courseunittype = db.CourseUnitTypes.Find(id);
            db.CourseUnitTypes.Remove(courseunittype);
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