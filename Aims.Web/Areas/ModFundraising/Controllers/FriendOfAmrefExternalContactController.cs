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
    public class FriendOfAmrefExternalContactController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModFundraise/FriendOfAmrefExternalContact/

        public ViewResult Index()
        {
            var friendofamrefexternalcontacts = db.FriendOfAmrefExternalContacts.Include(f => f.FriendsOfAmref);
            return View(friendofamrefexternalcontacts.ToList());
        }

        //
        // GET: /ModFundraise/FriendOfAmrefExternalContact/Details/5

        public ViewResult Details(Guid id)
        {
            FriendOfAmrefExternalContact friendofamrefexternalcontact = db.FriendOfAmrefExternalContacts.Find(id);
            return View(friendofamrefexternalcontact);
        }

        //
        // GET: /ModFundraise/FriendOfAmrefExternalContact/Create

        public ActionResult Create()
        {
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName");
            return View();
        } 

        //
        // POST: /ModFundraise/FriendOfAmrefExternalContact/Create

        [HttpPost]
        public ActionResult Create(FriendOfAmrefExternalContact friendofamrefexternalcontact)
        {
            if (ModelState.IsValid)
            {
                friendofamrefexternalcontact.friendOfAmrefExternalContactId = Guid.NewGuid();
                db.FriendOfAmrefExternalContacts.Add(friendofamrefexternalcontact);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), friendofamrefexternalcontact.friendOfAmrefExternalContactId);
                return RedirectToAction("Index");  
            }

            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", friendofamrefexternalcontact.friendOfAmrefId);
            return View(friendofamrefexternalcontact);
        }
        
        //
        // GET: /ModFundraise/FriendOfAmrefExternalContact/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            FriendOfAmrefExternalContact friendofamrefexternalcontact = db.FriendOfAmrefExternalContacts.Find(id);
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", friendofamrefexternalcontact.friendOfAmrefId);
            return View(friendofamrefexternalcontact);
        }

        //
        // POST: /ModFundraise/FriendOfAmrefExternalContact/Edit/5

        [HttpPost]
        public ActionResult Edit(FriendOfAmrefExternalContact friendofamrefexternalcontact)
        {
            if (ModelState.IsValid)
            {
                db.Entry(friendofamrefexternalcontact).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), friendofamrefexternalcontact.friendOfAmrefExternalContactId);
                return RedirectToAction("Index");
            }
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", friendofamrefexternalcontact.friendOfAmrefId);
            return View(friendofamrefexternalcontact);
        }

        //
        // GET: /ModFundraise/FriendOfAmrefExternalContact/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            FriendOfAmrefExternalContact friendofamrefexternalcontact = db.FriendOfAmrefExternalContacts.Find(id);
            return View(friendofamrefexternalcontact);
        }

        //
        // POST: /ModFundraise/FriendOfAmrefExternalContact/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            FriendOfAmrefExternalContact friendofamrefexternalcontact = db.FriendOfAmrefExternalContacts.Find(id);
            db.FriendOfAmrefExternalContacts.Remove(friendofamrefexternalcontact);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), friendofamrefexternalcontact.friendOfAmrefExternalContactId);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}