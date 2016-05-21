using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModRAWB.Models;
using Aims.Models;
using System.Reflection;

namespace Aims.Areas.ModRAWB.Controllers
{ 
    public class AccountCategoryController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModRAWB/AccountCategory/

        public ViewResult Index()
        {
            return View(db.AccountCategories.ToList());
        }

        //
        // GET: /ModRAWB/AccountCategory/Details/5

        public ViewResult Details(Guid id)
        {
            AccountCategory accountcategory = db.AccountCategories.Find(id);
            return View(accountcategory);
        }

        //
        // GET: /ModRAWB/AccountCategory/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /ModRAWB/AccountCategory/Create

        [HttpPost]
        public ActionResult Create(AccountCategory accountcategory)
        {
            if (ModelState.IsValid)
            {
                accountcategory.accountCategoryId = Guid.NewGuid();
                db.AccountCategories.Add(accountcategory);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), accountcategory.accountCategoryId);
                return RedirectToAction("Index");  
            }

            return View(accountcategory);
        }
        
        //
        // GET: /ModRAWB/AccountCategory/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            AccountCategory accountcategory = db.AccountCategories.Find(id);
            return View(accountcategory);
        }

        //
        // POST: /ModRAWB/AccountCategory/Edit/5

        [HttpPost]
        public ActionResult Edit(AccountCategory accountcategory)
        {
            if (ModelState.IsValid)
            {
                db.Entry(accountcategory).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), accountcategory.accountCategoryId);
                return RedirectToAction("Index");
            }
            return View(accountcategory);
        }

        //
        // GET: /ModRAWB/AccountCategory/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            AccountCategory accountcategory = db.AccountCategories.Find(id);
            return View(accountcategory);
        }

        //
        // POST: /ModRAWB/AccountCategory/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            AccountCategory accountcategory = db.AccountCategories.Find(id);
            db.AccountCategories.Remove(accountcategory);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), accountcategory.accountCategoryId);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}