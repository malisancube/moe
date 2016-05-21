using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModLocation.Models;
using Aims.Models;
using Aims.ViewModel;

namespace Aims.Areas.ModLocation.Controllers
{ 
    public class CountryStatusController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModLocation/CountryStatus/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            
            ViewBag.authorised = authorised;
            return View(db.CountryStatus.ToList().OrderBy(c=>c.countryStatusName));
        }

        //
        // GET: /ModLocation/CountryStatus/Details/5

        public ViewResult Details(Guid id)
        {
            CountryStatus countrystatus = db.CountryStatus.Find(id);
            return View(countrystatus);
        }

        //
        // GET: /ModLocation/CountryStatus/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
               // ViewBag.countryStatusId = new SelectList(db.CountryStatus.Where(c => c.statusActive == true).OrderBy(c => c.countryStatusName), "countryStatusId", "countryStatusName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        } 

        //
        // POST: /ModLocation/CountryStatus/Create

        [HttpPost]
        public ActionResult Create(CountryStatus countrystatus)
        {
            if (ModelState.IsValid)
            {
                string name = db.CountryStatus.Where(c => c.countryStatusName == countrystatus.countryStatusName).Select(c => c.countryStatusName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Country Status with Name [" + name + "] Exists.";
                    return View("Create");
                }
                else
                {
                    countrystatus.countryStatusId = Guid.NewGuid();
                    db.CountryStatus.Add(countrystatus);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Country Status Added Successfully";
                    return RedirectToAction("Index"); 
                }
                
            }

            return View(countrystatus);
        }
        public ActionResult Deactivate(Guid countryStatusId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                CountryStatus countrystatus = db.CountryStatus.Find(countryStatusId);
                countrystatus.statusActive = false;
                db.Entry(countrystatus).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to deactivate";
                return View("Index");
            }
            
        }
        public ActionResult Activate(Guid countryStatusId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                CountryStatus countrystatus = db.CountryStatus.Find(countryStatusId);
                countrystatus.statusActive = true;
                db.Entry(countrystatus).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to deactivate";
                return View("Index");
            }
            
        }
        //
        // GET: /ModLocation/CountryStatus/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                CountryStatus countrystatus = db.CountryStatus.Find(id);
                return View(countrystatus);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /ModLocation/CountryStatus/Edit/5

        [HttpPost]
        public ActionResult Edit(CountryStatus countrystatus)
        {
            if (ModelState.IsValid)
            {
                string name = db.CountryStatus.Where(c => c.countryStatusName == countrystatus.countryStatusName && c.countryStatusId!=countrystatus.countryStatusId).Select(c => c.countryStatusName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Country Status with Name [" + name + "] Exists.";
                    return View("Edit");
                }
                else
                {
                    db.Entry(countrystatus).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Country Status Updated Successfully";
                    return RedirectToAction("Index");
                }
               
            }
            return View(countrystatus);
        }

        //
        // GET: /ModLocation/CountryStatus/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                CountryStatus countrystatus = db.CountryStatus.Find(id);
                return View(countrystatus);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ModLocation/CountryStatus/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            CountryStatus countrystatus = db.CountryStatus.Find(id);
            db.CountryStatus.Remove(countrystatus);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Country Status Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}