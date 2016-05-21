using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModIndicator.Models;
using Aims.Models;

namespace Aims.Areas.ModIndicator.Controllers
{ 
    public class DataFrequencyController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModIndicator/DataFrequency/

        public ViewResult Index()
        {
            return View(db.DataFrequencies.ToList());
        }

        //
        // GET: /ModIndicator/DataFrequency/Details/5

        public ViewResult Details(Guid id)
        {
            DataFrequency datafrequency = db.DataFrequencies.Find(id);
            return View(datafrequency);
        }

        //
        // GET: /ModIndicator/DataFrequency/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /ModIndicator/DataFrequency/Create

        [HttpPost]
        public ActionResult Create(DataFrequency datafrequency)
        {
            if (ModelState.IsValid)
            {
                datafrequency.dataFrequencyId = Guid.NewGuid();
                db.DataFrequencies.Add(datafrequency);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            return View(datafrequency);
        }
        
        //
        // GET: /ModIndicator/DataFrequency/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            DataFrequency datafrequency = db.DataFrequencies.Find(id);
            return View(datafrequency);
        }

        //
        // POST: /ModIndicator/DataFrequency/Edit/5

        [HttpPost]
        public ActionResult Edit(DataFrequency datafrequency)
        {
            if (ModelState.IsValid)
            {
                db.Entry(datafrequency).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(datafrequency);
        }

        //
        // GET: /ModIndicator/DataFrequency/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            DataFrequency datafrequency = db.DataFrequencies.Find(id);
            return View(datafrequency);
        }

        //
        // POST: /ModIndicator/DataFrequency/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            DataFrequency datafrequency = db.DataFrequencies.Find(id);
            db.DataFrequencies.Remove(datafrequency);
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