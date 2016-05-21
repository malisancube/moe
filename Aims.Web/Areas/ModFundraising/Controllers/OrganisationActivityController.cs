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
    public class OrganisationActivityController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModFundraise/OrganisationActivity/

        public ViewResult Index()
        {
            var organisationactivities = db.OrganisationActivities.Include(o => o.FriendsOfAmref).Include(o => o.Organisations);
            return View(organisationactivities.ToList());
        }

        //
        // GET: /ModFundraise/OrganisationActivity/Details/5

        public ViewResult Details(Guid id)
        {
            OrganisationActivity organisationactivity = db.OrganisationActivities.Find(id);
            return View(organisationactivity);
        }

        //
        // GET: /ModFundraise/OrganisationActivity/Create

        public ActionResult Create()
        {
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName");
            ViewBag.organisationId = new SelectList(db.Organisations, "organisationId", "organisationName");
            return View();
        } 

        //
        // POST: /ModFundraise/OrganisationActivity/Create

        [HttpPost]
        public ActionResult Create(OrganisationActivity organisationactivity)
        {
            if (ModelState.IsValid)
            {
                organisationactivity.organisationActivityId = Guid.NewGuid();
                organisationactivity.personId = organisationactivity.setPersonId();
                organisationactivity.friendOfAmrefId = organisationactivity.setFriendId();
                db.OrganisationActivities.Add(organisationactivity);
                db.SaveChanges();
                
                return RedirectToAction("Index", "OrganisationDetail", new { organisationId=organisationactivity.organisationId});  
            }

            //ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", organisationactivity.FriendOfAmrefName);
           // ViewBag.organisationId = new SelectList(db.Organisations, "organisationId", "organisationName", organisationactivity.organisationId);
            return View(organisationactivity);
        }
        
        //
        // GET: /ModFundraise/OrganisationActivity/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            OrganisationActivity organisationactivity = db.OrganisationActivities.Find(id);
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", organisationactivity.FriendOfAmrefName);
            ViewBag.organisationId = new SelectList(db.Organisations, "organisationId", "organisationName", organisationactivity.organisationId);
            return View(organisationactivity);
        }

        //
        // POST: /ModFundraise/OrganisationActivity/Edit/5

        [HttpPost]
        public ActionResult Edit(OrganisationActivity organisationactivity)
        {
            if (ModelState.IsValid)
            {
                organisationactivity.personId = organisationactivity.setPersonId();
                organisationactivity.friendOfAmrefId = organisationactivity.setFriendId();
                db.Entry(organisationactivity).State = EntityState.Modified;
                db.SaveChanges();
               
                return RedirectToAction("Index", "OrganisationDetail", new { organisationId = organisationactivity.organisationId }); 
            }
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", organisationactivity.FriendOfAmrefName);
            ViewBag.organisationId = new SelectList(db.Organisations, "organisationId", "organisationName", organisationactivity.organisationId);
            return View(organisationactivity);
        }

        //
        // GET: /ModFundraise/OrganisationActivity/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            OrganisationActivity organisationactivity = db.OrganisationActivities.Find(id);
            return View(organisationactivity);
        }

        //
        // POST: /ModFundraise/OrganisationActivity/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            OrganisationActivity organisationactivity = db.OrganisationActivities.Find(id);
            db.OrganisationActivities.Remove(organisationactivity);
            db.SaveChanges();
            
            return RedirectToAction("Index", "OrganisationDetail", new { organisationId = organisationactivity.organisationId }); 
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}