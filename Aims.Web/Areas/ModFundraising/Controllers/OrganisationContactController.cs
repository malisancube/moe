using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModFundraise.Models;
using Aims.Models;
using System.Reflection;
using Aims.Areas.ModFundraising.Models;

namespace Aims.Areas.ModFundraise.Controllers
{ 
    public class OrganisationContactController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModFundraise/OrganisationContact/

        public ViewResult Index()
        {
            var organisationcontacts = db.OrganisationContacts.Include(o => o.Organisations);
            return View(organisationcontacts.ToList());
        }

        //
        // GET: /ModFundraise/OrganisationContact/Details/5

        public ViewResult Details(Guid id)
        {
            OrganisationContact organisationcontact = db.OrganisationContacts.Find(id);
            return View(organisationcontact);
        }

        //
        // GET: /ModFundraise/OrganisationContact/Create

        public ActionResult Create()
        {
            ViewBag.organisationId = new SelectList(db.Organisations, "organisationId", "organisationName");
            ViewBag.contactTypeId = new SelectList(db.ContactTypes, "contactTypeId", "friendOfAmrefContactTypeName");
            return View();
        } 

        //
        // POST: /ModFundraise/OrganisationContact/Create

        [HttpPost]
        public ActionResult Create(OrganisationContact organisationcontact)
        {
            if (ModelState.IsValid)
            {
                organisationcontact.organisationContactId = Guid.NewGuid();
                db.OrganisationContacts.Add(organisationcontact);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), organisationcontact.organisationContactId);
                return RedirectToAction("Index");  
            }

            ViewBag.organisationId = new SelectList(db.Organisations, "organisationId", "organisationName", organisationcontact.organisationId);
            ViewBag.contactTypeId = new SelectList(db.ContactTypes, "contactTypeId", "friendOfAmrefContactTypeName", organisationcontact.contactTypeId);
            return View(organisationcontact);
        }
        
        //
        // GET: /ModFundraise/OrganisationContact/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            OrganisationContact organisationcontact = db.OrganisationContacts.Find(id);
            ViewBag.organisationId = new SelectList(db.Organisations, "organisationId", "organisationName", organisationcontact.organisationId);
            ViewBag.contactTypeId = new SelectList(db.ContactTypes, "contactTypeId", "friendOfAmrefContactTypeName", organisationcontact.contactTypeId);
            return View(organisationcontact);
        }

        //
        // POST: /ModFundraise/OrganisationContact/Edit/5

        [HttpPost]
        public ActionResult Edit(OrganisationContact organisationcontact)
        {
            if (ModelState.IsValid)
            {
                db.Entry(organisationcontact).State = EntityState.Modified;
                db.SaveChanges();
               
                return RedirectToAction("Index");
            }
            ViewBag.organisationId = new SelectList(db.Organisations, "organisationId", "organisationName", organisationcontact.organisationId);
            ViewBag.contactTypeId = new SelectList(db.ContactTypes, "contactTypeId", "friendOfAmrefContactTypeName", organisationcontact.contactTypeId);
            return View(organisationcontact);
        }

        //
        // GET: /ModFundraise/OrganisationContact/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            OrganisationContact organisationcontact = db.OrganisationContacts.Find(id);
            return View(organisationcontact);
        }

        //
        // POST: /ModFundraise/OrganisationContact/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            OrganisationContact organisationcontact = db.OrganisationContacts.Find(id);
            db.OrganisationContacts.Remove(organisationcontact);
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