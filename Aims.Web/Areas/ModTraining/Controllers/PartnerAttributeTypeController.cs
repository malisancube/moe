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
    public class PartnerAttributeTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/PartnerAttributeType/

        public ViewResult Index()
        {
            return View(db.PartnerAttributeTypes.ToList());
        }

        //
        // GET: /Training/PartnerAttributeType/Details/5

        public ViewResult Details(Guid id)
        {
            PartnerAttributeType partnerattributetype = db.PartnerAttributeTypes.Find(id);
            return View(partnerattributetype);
        }

        //
        // GET: /Training/PartnerAttributeType/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /Training/PartnerAttributeType/Create

        [HttpPost]
        public ActionResult Create(PartnerAttributeType partnerattributetype)
        {
            if (ModelState.IsValid)
            {
                partnerattributetype.partnerAttributeTypeId = Guid.NewGuid();
                db.PartnerAttributeTypes.Add(partnerattributetype);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            return View(partnerattributetype);
        }
        
        //
        // GET: /Training/PartnerAttributeType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            PartnerAttributeType partnerattributetype = db.PartnerAttributeTypes.Find(id);
            return View(partnerattributetype);
        }

        //
        // POST: /Training/PartnerAttributeType/Edit/5

        [HttpPost]
        public ActionResult Edit(PartnerAttributeType partnerattributetype)
        {
            if (ModelState.IsValid)
            {
                db.Entry(partnerattributetype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(partnerattributetype);
        }

        //
        // GET: /Training/PartnerAttributeType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            PartnerAttributeType partnerattributetype = db.PartnerAttributeTypes.Find(id);
            return View(partnerattributetype);
        }

        //
        // POST: /Training/PartnerAttributeType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            PartnerAttributeType partnerattributetype = db.PartnerAttributeTypes.Find(id);
            db.PartnerAttributeTypes.Remove(partnerattributetype);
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