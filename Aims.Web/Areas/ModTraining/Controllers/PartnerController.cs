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
    public class PartnerController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/Partner/

        public ViewResult Index()
        {
            return View(db.Partners.ToList());
        }

        //
        // GET: /Training/Partner/Details/5

        public ViewResult Details(Guid id)
        {
            Partner partner = db.Partners.Find(id);
            return View(partner);
        }

        //
        // GET: /Training/Partner/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /Training/Partner/Create

        [HttpPost]
        public ActionResult Create(Partner partner)
        {
            if (ModelState.IsValid)
            {
                partner.partnerId = Guid.NewGuid();
                db.Partners.Add(partner);
                db.SaveChanges();
                return RedirectToAction("Edit", "PartnerDetail", new { partnerId=partner.partnerId});  
            }

            return View(partner);
        }
        
        //
        // GET: /Training/Partner/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            Partner partner = db.Partners.Find(id);
            return View(partner);
        }

        //
        // POST: /Training/Partner/Edit/5

        [HttpPost]
        public ActionResult Edit(Partner partner)
        {
            if (ModelState.IsValid)
            {
                db.Entry(partner).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "PartnerDetail", new { partnerId = partner.partnerId });
            }
            return View(partner);
        }

        //
        // GET: /Training/Partner/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            Partner partner = db.Partners.Find(id);
            return View(partner);
        }

        //
        // POST: /Training/Partner/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            Partner partner = db.Partners.Find(id);
            db.Partners.Remove(partner);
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