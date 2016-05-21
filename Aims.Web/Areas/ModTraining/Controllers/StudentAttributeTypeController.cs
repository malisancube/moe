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
    public class StudentAttributeTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModTraining/StudentAttributeType/

        public ActionResult Index()
        {
            return View(db.StudentAttributeTypes.ToList());
        }

        //
        // GET: /ModTraining/StudentAttributeType/Details/5

        public ActionResult Details(Guid id )
        {
            StudentAttributeType studentattributetype = db.StudentAttributeTypes.Find(id);
            if (studentattributetype == null)
            {
                return HttpNotFound();
            }
            return View(studentattributetype);
        }

        //
        // GET: /ModTraining/StudentAttributeType/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModTraining/StudentAttributeType/Create

        [HttpPost]
   
        public ActionResult Create(StudentAttributeType studentattributetype)
        {
            if (ModelState.IsValid)
            {
                studentattributetype.studentAttributeTypeId = Guid.NewGuid();
                db.StudentAttributeTypes.Add(studentattributetype);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(studentattributetype);
        }

        //
        // GET: /ModTraining/StudentAttributeType/Edit/5

        public ActionResult Edit(Guid id )
        {
            StudentAttributeType studentattributetype = db.StudentAttributeTypes.Find(id);
            if (studentattributetype == null)
            {
                return HttpNotFound();
            }
            return View(studentattributetype);
        }

        //
        // POST: /ModTraining/StudentAttributeType/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(StudentAttributeType studentattributetype)
        {
            if (ModelState.IsValid)
            {
                db.Entry(studentattributetype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(studentattributetype);
        }

        //
        // GET: /ModTraining/StudentAttributeType/Delete/5

        public ActionResult Delete(Guid id)
        {
            StudentAttributeType studentattributetype = db.StudentAttributeTypes.Find(id);
            if (studentattributetype == null)
            {
                return HttpNotFound();
            }
            return View(studentattributetype);
        }

        //
        // POST: /ModTraining/StudentAttributeType/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            StudentAttributeType studentattributetype = db.StudentAttributeTypes.Find(id);
            db.StudentAttributeTypes.Remove(studentattributetype);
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