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
    public class FriendOfAmrefContactController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModFundraise/FriendOfAmrefContact/

        public ViewResult Index()
        {
            var friendofamrefcontacts = db.FriendOfAmrefContacts.Include(f => f.FriendsOfAmref);
            return View(friendofamrefcontacts.ToList());
        }

        //
        // GET: /ModFundraise/FriendOfAmrefContact/Details/5

        public ViewResult Details(Guid id)
        {
            FriendOfAmrefContact friendofamrefcontact = db.FriendOfAmrefContacts.Find(id);
            return View(friendofamrefcontact);
        }

        //
        // GET: /ModFundraise/FriendOfAmrefContact/Create

        public ActionResult Create()
        {
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName");
            ViewBag.friendOfAmrefContactTypeId = new SelectList(db.ContactTypes, "friendOfAmrefContactTypeId", "friendOfAmrefContactTypeName");
            return View();
        } 

        //
        // POST: /ModFundraise/FriendOfAmrefContact/Create

        [HttpPost]
        public ActionResult Create(FriendOfAmrefContact friendofamrefcontact)
        {
            if (ModelState.IsValid)
            {
                friendofamrefcontact.friendOfAmrefContactId = Guid.NewGuid();
                
                db.FriendOfAmrefContacts.Add(friendofamrefcontact);
                db.SaveChanges();
                
                return RedirectToAction("Index");  
            }

            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", friendofamrefcontact.friendOfAmrefId);
            ViewBag.friendOfAmrefContactTypeId = new SelectList(db.ContactTypes, "friendOfAmrefContactTypeId", "friendOfAmrefContactTypeName", friendofamrefcontact.contactTypeId);
            return View(friendofamrefcontact);
        }
        
        //
        // GET: /ModFundraise/FriendOfAmrefContact/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            FriendOfAmrefContact friendofamrefcontact = db.FriendOfAmrefContacts.Find(id);
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", friendofamrefcontact.friendOfAmrefId);
            ViewBag.friendOfAmrefContactTypeId = new SelectList(db.ContactTypes, "friendOfAmrefContactTypeId", "friendOfAmrefContactTypeName", friendofamrefcontact.contactTypeId);
            return View(friendofamrefcontact);
        }

        //
        // POST: /ModFundraise/FriendOfAmrefContact/Edit/5

        [HttpPost]
        public ActionResult Edit(FriendOfAmrefContact friendofamrefcontact)
        {
            if (ModelState.IsValid)
            {
                db.Entry(friendofamrefcontact).State = EntityState.Modified;
                db.SaveChanges();
               
                return RedirectToAction("Index");
            }
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", friendofamrefcontact.friendOfAmrefId);
            ViewBag.friendOfAmrefContactTypeId = new SelectList(db.ContactTypes, "friendOfAmrefContactTypeId", "friendOfAmrefContactTypeName", friendofamrefcontact.contactTypeId);
            return View(friendofamrefcontact);
        }

        //
        // GET: /ModFundraise/FriendOfAmrefContact/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            FriendOfAmrefContact friendofamrefcontact = db.FriendOfAmrefContacts.Find(id);
            return View(friendofamrefcontact);
        }

        //
        // POST: /ModFundraise/FriendOfAmrefContact/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            FriendOfAmrefContact friendofamrefcontact = db.FriendOfAmrefContacts.Find(id);
            db.FriendOfAmrefContacts.Remove(friendofamrefcontact);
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