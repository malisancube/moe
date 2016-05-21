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
    public class AgencyController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();

        //
        // GET: /ModIndicator/Agency/

        public ActionResult Index()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorized = authorized;
            var agencies = db.Agencies.Include(a => a.AgencyStatuses);
            return View(agencies.ToList());
        }

        //
        // GET: /ModIndicator/Agency/Details/5

        public ActionResult Details(Guid id)
        {
            Agency agency = db.Agencies.Find(id);
            if (agency == null)
            {
                return HttpNotFound();
            }
            return View(agency);
        }

        //
        // GET: /ModIndicator/Agency/Create

        public ActionResult Create()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                ViewBag.agencyStatusId = new SelectList(db.AgencyStatus, "agencyStatusId", "agencyStatusName");
                
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /ModIndicator/Agency/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Agency agency)
        {
            if (ModelState.IsValid)
            {
                string name = db.Agencies.Where(a => a.agencyName == agency.agencyName).Select(a => a.agencyName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Agency Name Exists";
                    ViewBag.agencyStatusId = new SelectList(db.AgencyStatus, "agencyStatusId", "agencyStatusName");
                    return View("Create");
                }else
                {
                    agency.agencyId = Guid.NewGuid();
                    db.Agencies.Add(agency);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Agency Name Added";
                    return RedirectToAction("Index");
                }
               
            }

            ViewBag.agencyStatusId = new SelectList(db.AgencyStatus, "agencyStatusId", "agencyStatusName", agency.agencyStatusId);
            return View(agency);
        }

        //
        // GET: /ModIndicator/Agency/Edit/5

        public ActionResult Edit(Guid id)
        {
            Agency agency = db.Agencies.Find(id);
            if (agency == null)
            {
                return HttpNotFound();
            }
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                ViewBag.agencyStatusId = new SelectList(db.AgencyStatus, "agencyStatusId", "agencyStatusName", agency.agencyStatusId);
                return View(agency);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
          
        }

        //
        // POST: /ModIndicator/Agency/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Agency agency)
        {
            if (ModelState.IsValid)
            {
                string name = db.Agencies.Where(a => a.agencyName == agency.agencyName && a.agencyId!=agency.agencyId).Select(a => a.agencyName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Agency Name Exists";
                    ViewBag.agencyStatusId = new SelectList(db.AgencyStatus, "agencyStatusId", "agencyStatusName",agency.agencyStatusId);
                    return View("Edit");
                }
                else
                {
                    db.Entry(agency).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Agency Name Edited";
                    return RedirectToAction("Index");
                }
                
            }
            ViewBag.agencyStatusId = new SelectList(db.AgencyStatus, "agencyStatusId", "agencyStatusName", agency.agencyStatusId);
            return View(agency);
        }

        //
        // GET: /ModIndicator/Agency/Delete/5

        public ActionResult Delete(Guid id)
        {
            Agency agency = db.Agencies.Find(id);
            if (agency == null)
            {
                return HttpNotFound();
            }
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
               // ViewBag.agencyStatusId = new SelectList(db.AgencyStatus, "agencyStatusId", "agencyStatusName", agency.agencyStatusId);
                return View(agency);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ModIndicator/Agency/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            Agency agency = db.Agencies.Find(id);
            db.Agencies.Remove(agency);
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