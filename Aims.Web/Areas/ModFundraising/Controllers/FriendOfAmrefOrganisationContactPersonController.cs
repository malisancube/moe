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

namespace Aims.Areas.ModFundraise.Controllers
{ 
    public class FriendOfAmrefOrganisationContactPersonController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModFundraise/FriendOfAmrefOrganisationContactPerson/

        public ViewResult Index()
        {
            var friendofamreforganisationcontactpersons = db.FriendOfAmrefOrganisationContactPersons.Include(f => f.FriendsOfAmref);
            return View(friendofamreforganisationcontactpersons.ToList());
        }

        //
        // GET: /ModFundraise/FriendOfAmrefOrganisationContactPerson/Details/5

        public ViewResult Details(Guid id)
        {
            FriendOfAmrefOrganisationContactPerson friendofamreforganisationcontactperson = db.FriendOfAmrefOrganisationContactPersons.Find(id);
            return View(friendofamreforganisationcontactperson);
        }

        //
        // GET: /ModFundraise/FriendOfAmrefOrganisationContactPerson/Create

        public ActionResult Create()
        {
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName");
            return View();
        } 

        //
        // POST: /ModFundraise/FriendOfAmrefOrganisationContactPerson/Create

        [HttpPost]
        public ActionResult Create(FriendOfAmrefOrganisationContactPerson friendofamreforganisationcontactperson)
        {
            if (ModelState.IsValid)
            {
                friendofamreforganisationcontactperson.friendOfAmrefOrganisationContactPersonId = Guid.NewGuid();
                friendofamreforganisationcontactperson.friendOfAmrefId = friendofamreforganisationcontactperson.setFriendId();
                friendofamreforganisationcontactperson.personId = friendofamreforganisationcontactperson.setPersonId();
                db.FriendOfAmrefOrganisationContactPersons.Add(friendofamreforganisationcontactperson);
                db.SaveChanges();
                
                return RedirectToAction("Index");  
            }

            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", friendofamreforganisationcontactperson.friendOfAmrefId);
            return View(friendofamreforganisationcontactperson);
        }
        
        //
        // GET: /ModFundraise/FriendOfAmrefOrganisationContactPerson/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            FriendOfAmrefOrganisationContactPerson friendofamreforganisationcontactperson = db.FriendOfAmrefOrganisationContactPersons.Find(id);
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", friendofamreforganisationcontactperson.friendOfAmrefId);
            return View(friendofamreforganisationcontactperson);
        }

        //
        // POST: /ModFundraise/FriendOfAmrefOrganisationContactPerson/Edit/5

        [HttpPost]
        public ActionResult Edit(FriendOfAmrefOrganisationContactPerson friendofamreforganisationcontactperson)
        {
            if (ModelState.IsValid)
            {
                friendofamreforganisationcontactperson.friendOfAmrefId = friendofamreforganisationcontactperson.setFriendId();
                friendofamreforganisationcontactperson.personId = friendofamreforganisationcontactperson.setPersonId();
                db.Entry(friendofamreforganisationcontactperson).State = EntityState.Modified;
                db.SaveChanges();
               
                return RedirectToAction("Index");
            }
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", friendofamreforganisationcontactperson.friendOfAmrefId);
            return View(friendofamreforganisationcontactperson);
        }

        //
        // GET: /ModFundraise/FriendOfAmrefOrganisationContactPerson/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            FriendOfAmrefOrganisationContactPerson friendofamreforganisationcontactperson = db.FriendOfAmrefOrganisationContactPersons.Find(id);
            return View(friendofamreforganisationcontactperson);
        }

        //
        // POST: /ModFundraise/FriendOfAmrefOrganisationContactPerson/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            FriendOfAmrefOrganisationContactPerson friendofamreforganisationcontactperson = db.FriendOfAmrefOrganisationContactPersons.Find(id);
            db.FriendOfAmrefOrganisationContactPersons.Remove(friendofamreforganisationcontactperson);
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