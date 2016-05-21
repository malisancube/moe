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
    public class FrActionController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModFundraise/FrAction/

        public ViewResult Index()
        {
            var fractions = db.FrActions.Include(f => f.FriendsOfAmref);
            return View(fractions.ToList());
        }

        //
        // GET: /ModFundraise/FrAction/Details/5

        public ViewResult Details(Guid id)
        {
            FrAction fraction = db.FrActions.Find(id);
            return View(fraction);
        }

        //
        // GET: /ModFundraise/FrAction/Create

        public ActionResult Create()
        {
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName");
            return View();
        } 

        //
        // POST: /ModFundraise/FrAction/Create

        [HttpPost]
        public ActionResult Create(FrAction fraction)
        {
            if (ModelState.IsValid)
            {
                fraction.actionId = Guid.NewGuid();
                db.FrActions.Add(fraction);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), fraction.actionId);
                return RedirectToAction("Index");  
            }

            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", fraction.friendOfAmrefId);
            return View(fraction);
        }
        
        //
        // GET: /ModFundraise/FrAction/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            FrAction fraction = db.FrActions.Find(id);
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", fraction.friendOfAmrefId);
            return View(fraction);
        }

        //
        // POST: /ModFundraise/FrAction/Edit/5

        [HttpPost]
        public ActionResult Edit(FrAction fraction)
        {
            if (ModelState.IsValid)
            {
                db.Entry(fraction).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), fraction.actionId);
                return RedirectToAction("Index");
            }
            ViewBag.friendOfAmrefId = new SelectList(db.FriendOfAmrefs, "friendOfAmrefId", "friendOfAmrefName", fraction.friendOfAmrefId);
            return View(fraction);
        }

        //
        // GET: /ModFundraise/FrAction/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            FrAction fraction = db.FrActions.Find(id);
            return View(fraction);
        }

        //
        // POST: /ModFundraise/FrAction/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            FrAction fraction = db.FrActions.Find(id);
            db.FrActions.Remove(fraction);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), fraction.actionId);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}