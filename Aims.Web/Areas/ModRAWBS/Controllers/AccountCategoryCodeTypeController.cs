using System;
using System.Collections.Generic;
using System.Data;
usingusing System;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;mespace Aims.Areas.ModRAWB.Controllers
{ 
    public class AccountCategoryCodeTypeController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModRAWB/AccountCategoryCodeType/

        public ViewResult Index()
        {
            return View(db.AccountCategoryCodeTypes.ToList());
        }

        //
        // GET: /ModRAWB/AccountCategoryCodeType/Details/5

        public ViewResult Details(Guid id)
        {
            AccountCategoryCodeType accountcategorycodetype = db.AccountCategoryCodeTypes.Find(id);
            return View(accountcategorycodetype);
        }

        //
        // GET: /ModRAWB/AccountCategoryCodeType/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /ModRAWB/AccountCategoryCodeType/Create

        [HttpPost]
        public ActionResult Create(AccountCategoryCodeType accountcategorycodetype)
        {
            if (ModelState.IsValid)
            {
                accountcategorycodetype.accountCategoryCodeTypeId = Guid.NewGuid();
                db.AccountCategoryCodeTypes.Add(accountcategorycodetype);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), accountcategorycodetype.accountCategoryCodeTypeId);
                return RedirectToAction("Index");  
            }

            return View(accountcategorycodetype);
        }
        
        //
        // GET: /ModRAWB/AccountCategoryCodeType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            AccountCategoryCodeType accountcategorycodetype = db.AccountCategoryCodeTypes.Find(id);
            return View(accountcategorycodetype);
        }

        //
        // POST: /ModRAWB/AccountCategoryCodeType/Edit/5

        [HttpPost]
        public ActionResult Edit(AccountCategoryCodeType accountcategorycodetype)
        {
            if (ModelState.IsValid)
            {
                db.Entry(accountcategorycodetype).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), accountcategorycodetype.accountCategoryCodeTypeId);
                return RedirectToAction("Index");
            }
            return View(accountcategorycodetype);
        }

        //
        // GET: /ModRAWB/AccountCategoryCodeType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            AccountCategoryCodeType accountcategorycodetype = db.AccountCategoryCodeTypes.Find(id);
            return View(accountcategorycodetype);
        }

        //
        // POST: /ModRAWB/AccountCategoryCodeType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            AccountCategoryCodeType accountcategorycodetype = db.AccountCategoryCodeTypes.Find(id);
            db.AccountCategoryCodeTypes.Remove(accountcategorycodetype);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), accountcategorycodetype.accountCategoryCodeTypeId);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}