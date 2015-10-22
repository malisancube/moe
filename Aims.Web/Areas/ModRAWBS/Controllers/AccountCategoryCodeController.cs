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
    public class AccountCategoryCodeController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModRAWB/AccountCategoryCode/

        public ViewResult Index()
        {
            var accountcategorycodes = db.AccountCategoryCodes.Include(a => a.AccountCategories).Include(a => a.AccountCategoryCodeTypes);
            return View(accountcategorycodes.ToList());
        }

        //
        // GET: /ModRAWB/AccountCategoryCode/Details/5

        public ViewResult Details(Guid id)
        {
            AccountCategoryCode accountcategorycode = db.AccountCategoryCodes.Find(id);
            return View(accountcategorycode);
        }

        //
        // GET: /ModRAWB/AccountCategoryCode/Create

        public ActionResult Create()
        {
            ViewBag.accountCategoryId = new SelectList(db.AccountCategories, "accountCategoryId", "categoryName");
            ViewBag.accountCategoryCodeTypeId = new SelectList(db.AccountCategoryCodeTypes, "accountCategoryCodeTypeId", "accountCategoryCodeTypeName");
            return View();
        } 

        //
        // POST: /ModRAWB/AccountCategoryCode/Create

        [HttpPost]
        public ActionResult Create(AccountCategoryCode accountcategorycode)
        {
            if (ModelState.IsValid)
            {
                accountcategorycode.accountCategoryCodeId = Guid.NewGuid();
                db.AccountCategoryCodes.Add(accountcategorycode);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), accountcategorycode.accountCategoryCodeId);
                return RedirectToAction("Index");  
            }

            ViewBag.accountCategoryId = new SelectList(db.AccountCategories, "accountCategoryId", "categoryName", accountcategorycode.accountCategoryId);
            ViewBag.accountCategoryCodeTypeId = new SelectList(db.AccountCategoryCodeTypes, "accountCategoryCodeTypeId", "accountCategoryCodeTypeName", accountcategorycode.accountCategoryCodeTypeId);
            return View(accountcategorycode);
        }
        
        //
        // GET: /ModRAWB/AccountCategoryCode/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            AccountCategoryCode accountcategorycode = db.AccountCategoryCodes.Find(id);
            ViewBag.accountCategoryId = new SelectList(db.AccountCategories, "accountCategoryId", "categoryName", accountcategorycode.accountCategoryId);
            ViewBag.accountCategoryCodeTypeId = new SelectList(db.AccountCategoryCodeTypes, "accountCategoryCodeTypeId", "accountCategoryCodeTypeName", accountcategorycode.accountCategoryCodeTypeId);
            return View(accountcategorycode);
        }

        //
        // POST: /ModRAWB/AccountCategoryCode/Edit/5

        [HttpPost]
        public ActionResult Edit(AccountCategoryCode accountcategorycode)
        {
            if (ModelState.IsValid)
            {
                db.Entry(accountcategorycode).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), accountcategorycode.accountCategoryCodeId);
                return RedirectToAction("Index");
            }
            ViewBag.accountCategoryId = new SelectList(db.AccountCategories, "accountCategoryId", "categoryName", accountcategorycode.accountCategoryId);
            ViewBag.accountCategoryCodeTypeId = new SelectList(db.AccountCategoryCodeTypes, "accountCategoryCodeTypeId", "accountCategoryCodeTypeName", accountcategorycode.accountCategoryCodeTypeId);
            return View(accountcategorycode);
        }

        //
        // GET: /ModRAWB/AccountCategoryCode/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            AccountCategoryCode accountcategorycode = db.AccountCategoryCodes.Find(id);
            return View(accountcategorycode);
        }

        //
        // POST: /ModRAWB/AccountCategoryCode/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            AccountCategoryCode accountcategorycode = db.AccountCategoryCodes.Find(id);
            db.AccountCategoryCodes.Remove(accountcategorycode);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), accountcategorycode.accountCategoryCodeId);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}