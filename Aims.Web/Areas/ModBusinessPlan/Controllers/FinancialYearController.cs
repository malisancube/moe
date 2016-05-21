using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using System.Reflection;
using Aims.ViewModel;

namespace Aims.Areas.ModBusinessPlan.Controllers
{ 
    public class FinancialYearController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModBusinessPlan/FinancialYear/

        public ViewResult Index()
        {
            
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(db.FinancialYears.ToList().OrderBy(f => f.financialYearName));
        }

        //
        // GET: /ModBusinessPlan/FinancialYear/Details/5

        public ViewResult Details(Guid id)
        {
            FinancialYear financialyear = db.FinancialYears.Find(id);
            return View(financialyear);
        }

        //
        // GET: /ModBusinessPlan/FinancialYear/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add a finiancial year";
                return View();
            }
            
        } 

        //
        // POST: /ModBusinessPlan/FinancialYear/Create

        [HttpPost]
        public ActionResult Create(FinancialYear financialyear)
        {
            if (ModelState.IsValid)
            {
                string yearName = db.FinancialYears.Where(f => f.financialYearName == financialyear.financialYearName).Select(f => f.financialYearName).FirstOrDefault();
                if (!String.IsNullOrEmpty(yearName))
                {
                    TempData["FailMessage"] = "Failed!! Financial Year with Name [" + yearName + "] Exists.";
                    return View("Create");
                }
                else
                {
                    financialyear.Id = Guid.NewGuid();
                    db.FinancialYears.Add(financialyear);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), financialyear.Id);
                    TempData["SuccessMessage"] = "Financial Year Added Successfully";
                    return RedirectToAction("Index"); 
                }
                 
            }

            return View(financialyear);
        }
        public ActionResult Deactivate(Guid fincancialYearId)
        {
            FinancialYear financialyear = db.FinancialYears.Find(fincancialYearId);
            financialyear.financialYearStatus = false;
            db.Entry(financialyear).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Activate(Guid fincancialYearId)
        {
            FinancialYear financialyear = db.FinancialYears.Find(fincancialYearId);
            financialyear.financialYearStatus = true;
            db.Entry(financialyear).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        //
        // GET: /ModBusinessPlan/FinancialYear/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                FinancialYear financialyear = db.FinancialYears.Find(id);
                return View(financialyear);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit a finiancial year";
                return View();
            }
            
           
        }

        //
        // POST: /ModBusinessPlan/FinancialYear/Edit/5

        [HttpPost]
        public ActionResult Edit(FinancialYear financialyear)
        {
            if (ModelState.IsValid)
            {
                string yearName = db.FinancialYears.Where(f => f.financialYearName == financialyear.financialYearName && f.Id!=financialyear.Id).Select(f => f.financialYearName).FirstOrDefault();
                if (!String.IsNullOrEmpty(yearName))
                {
                    TempData["FailMessage"] = "Failed!! Financial Year with Name [" + yearName + "] Exists.";
                    return View("Edit");
                }
                else
                {
                    db.Entry(financialyear).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), financialyear.Id);
                    TempData["SuccessMessage"] = "Financial Year Updated Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            return View(financialyear);
        }

        //
        // GET: /ModBusinessPlan/FinancialYear/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                FinancialYear financialyear = db.FinancialYears.Find(id);
                return View(financialyear);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete a finiancial year";
                return View();
            }
            
        }

        //
        // POST: /ModBusinessPlan/FinancialYear/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            FinancialYear financialyear = db.FinancialYears.Find(id);
            db.FinancialYears.Remove(financialyear);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), financialyear.Id);
            TempData["SuccessMessage"] = "Financial Year Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}