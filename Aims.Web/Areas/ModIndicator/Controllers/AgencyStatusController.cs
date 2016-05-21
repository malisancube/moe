using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using Aims.ViewModel;

namespace Aims.Areas.ModIndicator.Controllers
{ 
    public class AgencyStatusController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModIndicator/AgencyStatus/

        public ViewResult Index()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorized = authorized;
            return View(db.AgencyStatus.ToList());
        }

        //
        // GET: /ModIndicator/AgencyStatus/Details/5

        public ViewResult Details(Guid id)
        {
            AgencyStatus agencystatus = db.AgencyStatus.Find(id);
            return View(agencystatus);
        }

        //
        // GET: /ModIndicator/AgencyStatus/Create

        public ActionResult Create()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        } 

        //
        // POST: /ModIndicator/AgencyStatus/Create

        [HttpPost]
        public ActionResult Create(AgencyStatus agencystatus)
        {
            if (ModelState.IsValid)
            {
                string name = db.AgencyStatus.Where(a => a.agencyStatusName == agencystatus.agencyStatusName).Select(a => a.agencyStatusName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Agency Status Name [" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    agencystatus.agencyStatusId = Guid.NewGuid();
                    db.AgencyStatus.Add(agencystatus);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Agency Status Added Successfully";
                    return RedirectToAction("Index"); 
                }
                 
            }

            return View(agencystatus);
        }
        
        //
        // GET: /ModIndicator/AgencyStatus/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                AgencyStatus agencystatus = db.AgencyStatus.Find(id);
                return View(agencystatus);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /ModIndicator/AgencyStatus/Edit/5

        [HttpPost]
        public ActionResult Edit(AgencyStatus agencystatus)
        {
            if (ModelState.IsValid)
            {
                 string name = db.AgencyStatus.Where(a => a.agencyStatusName == agencystatus.agencyStatusName && a.agencyStatusId!=agencystatus.agencyStatusId).Select(a => a.agencyStatusName).FirstOrDefault();
                 if (!String.IsNullOrEmpty(name))
                 {
                     TempData["FailMessage"] = "Failed!! Agency Status Name [" + name + "] Exists";
                     return View("Edit");
                 }
                 else
                 {
                     db.Entry(agencystatus).State = EntityState.Modified;
                     db.SaveChanges();
                     TempData["SuccessMessage"] = "Success!! Agency Status Edited Successfully";
                     return RedirectToAction("Index");
                 }
            }
            return View(agencystatus);
        }

        //
        // GET: /ModIndicator/AgencyStatus/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                AgencyStatus agencystatus = db.AgencyStatus.Find(id);
                return View(agencystatus);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ModIndicator/AgencyStatus/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            AgencyStatus agencystatus = db.AgencyStatus.Find(id);
            db.AgencyStatus.Remove(agencystatus);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Agency Status Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}