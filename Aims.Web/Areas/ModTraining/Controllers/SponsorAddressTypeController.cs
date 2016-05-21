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
    public class SponsorAddressTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/SponsorAddressType/

        public ViewResult Index()
        {
            return View(db.SponsorAddressTypes.ToList());
        }

        //
        // GET: /Training/SponsorAddressType/Details/5

        public ViewResult Details(Guid id)
        {
            SponsorAddressType sponsoraddresstype = db.SponsorAddressTypes.Find(id);
            return View(sponsoraddresstype);
        }

        //
        // GET: /Training/SponsorAddressType/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /Training/SponsorAddressType/Create

        [HttpPost]
        public ActionResult Create(SponsorAddressType sponsoraddresstype)
        {
            if (ModelState.IsValid)
            {
                sponsoraddresstype.sponsorAddressTypeId = Guid.NewGuid();
                db.SponsorAddressTypes.Add(sponsoraddresstype);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            return View(sponsoraddresstype);
        }
        
        //
        // GET: /Training/SponsorAddressType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            SponsorAddressType sponsoraddresstype = db.SponsorAddressTypes.Find(id);
            return View(sponsoraddresstype);
        }

        //
        // POST: /Training/SponsorAddressType/Edit/5

        [HttpPost]
        public ActionResult Edit(SponsorAddressType sponsoraddresstype)
        {
            if (ModelState.IsValid)
            {
                db.Entry(sponsoraddresstype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(sponsoraddresstype);
        }

        //
        // GET: /Training/SponsorAddressType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            SponsorAddressType sponsoraddresstype = db.SponsorAddressTypes.Find(id);
            return View(sponsoraddresstype);
        }

        //
        // POST: /Training/SponsorAddressType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            SponsorAddressType sponsoraddresstype = db.SponsorAddressTypes.Find(id);
            db.SponsorAddressTypes.Remove(sponsoraddresstype);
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