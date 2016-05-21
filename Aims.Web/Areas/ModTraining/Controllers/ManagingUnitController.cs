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
    public class ManagingUnitController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/ManagingUnit/

        public ViewResult Index()
        {
            return View(db.ManagingUnits.ToList());
        }

        //
        // GET: /Training/ManagingUnit/Details/5

        public ViewResult Details(Guid id)
        {
            ManagingUnit managingunit = db.ManagingUnits.Find(id);
            return View(managingunit);
        }

        //
        // GET: /Training/ManagingUnit/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /Training/ManagingUnit/Create

        [HttpPost]
        public ActionResult Create(ManagingUnit managingunit)
        {
            if (ModelState.IsValid)
            {
                managingunit.managingUnitId = Guid.NewGuid();
                db.ManagingUnits.Add(managingunit);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            return View(managingunit);
        }
        
        //
        // GET: /Training/ManagingUnit/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ManagingUnit managingunit = db.ManagingUnits.Find(id);
            return View(managingunit);
        }

        //
        // POST: /Training/ManagingUnit/Edit/5

        [HttpPost]
        public ActionResult Edit(ManagingUnit managingunit)
        {
            if (ModelState.IsValid)
            {
                db.Entry(managingunit).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(managingunit);
        }

        //
        // GET: /Training/ManagingUnit/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ManagingUnit managingunit = db.ManagingUnits.Find(id);
            return View(managingunit);
        }

        //
        // POST: /Training/ManagingUnit/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ManagingUnit managingunit = db.ManagingUnits.Find(id);
            db.ManagingUnits.Remove(managingunit);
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