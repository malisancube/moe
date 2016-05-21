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
    public class LocationLevelController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModLocation/LocationLevel/

        public ViewResult Index()
        {
            var locationlevels = db.LocationLevels.Include(l => l.LocationTypes);
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(locationlevels.ToList());
        }

        //
        // GET: /ModLocation/LocationLevel/Details/5

        public ViewResult Details(Guid id)
        {
            LocationLevel locationlevel = db.LocationLevels.Find(id);
            return View(locationlevel);
        }

        //
        // GET: /ModLocation/LocationLevel/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.locationTypeId = new SelectList(db.LocationTypes.Where(l => l.locationTypeStatus == true).OrderBy(l=>l.locationTypeName), "locationTypeId", "locationTypeName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        } 

        //
        // POST: /ModLocation/LocationLevel/Create

        [HttpPost]
        public ActionResult Create(LocationLevel locationlevel)
        {
            if (ModelState.IsValid)
            {
                string name = db.LocationLevels.Where(l => l.locationLevelName == locationlevel.locationLevelName).Select(l => l.locationLevelName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Location Level with Name [" + name + "] Exists.";
                    ViewBag.locationTypeId = new SelectList(db.LocationTypes.Where(l => l.locationTypeStatus == true).OrderBy(l=>l.locationTypeName), "locationTypeId", "locationTypeName");
                    return View("Create");
                }
                else
                {
                    locationlevel.locationLevelId = Guid.NewGuid();
                    db.LocationLevels.Add(locationlevel);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Location Level Added Successfully";
                    return RedirectToAction("Index");  
                }
               
            }

            ViewBag.locationTypeId = new SelectList(db.LocationTypes.Where(l => l.locationTypeStatus == true), "locationTypeId", "locationTypeName", locationlevel.locationTypeId);
            return View(locationlevel);
        }
        public ActionResult Deactivate(Guid locationLevelId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                LocationLevel locationlevel = db.LocationLevels.Find(locationLevelId);
                locationlevel.locationLevelActive = false;
                db.Entry(locationlevel).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to deactivate";
                return View("Index");
            }
            
        }
        public ActionResult Activate(Guid locationLevelId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                LocationLevel locationlevel = db.LocationLevels.Find(locationLevelId);
                locationlevel.locationLevelActive = true;
                db.Entry(locationlevel).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to deactivate";
                return View("Index");
            }
            
        }
        //
        // GET: /ModLocation/LocationLevel/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                LocationLevel locationlevel = db.LocationLevels.Find(id);
                ViewBag.locationTypeId = new SelectList(db.LocationTypes.Where(l => l.locationTypeStatus == true).OrderBy(l=>l.locationTypeName), "locationTypeId", "locationTypeName", locationlevel.locationTypeId);
                return View(locationlevel);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /ModLocation/LocationLevel/Edit/5

        [HttpPost]
        public ActionResult Edit(LocationLevel locationlevel)
        {
            if (ModelState.IsValid)
            {

                string name = db.LocationLevels.Where(l => l.locationLevelName == locationlevel.locationLevelName && l.locationLevelId!=locationlevel.locationLevelId).Select(l => l.locationLevelName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Location Level with Name [" + name + "] Exists.";
                    ViewBag.locationTypeId = new SelectList(db.LocationTypes.Where(l => l.locationTypeStatus == true).OrderBy(l=>l.locationTypeName), "locationTypeId", "locationTypeName", locationlevel.locationTypeId);
                    return View("Edit");
                }
                else
                {
                    db.Entry(locationlevel).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Location Level Updated Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            ViewBag.locationTypeId = new SelectList(db.LocationTypes.Where(l => l.locationTypeStatus == true).OrderBy(l=>l.locationTypeName), "locationTypeId", "locationTypeName", locationlevel.locationTypeId);
            return View(locationlevel);
        }

        //
        // GET: /ModLocation/LocationLevel/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                LocationLevel locationlevel = db.LocationLevels.Find(id);
                return View(locationlevel);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        }

        //
        // POST: /ModLocation/LocationLevel/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            LocationLevel locationlevel = db.LocationLevels.Find(id);
            db.LocationLevels.Remove(locationlevel);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Location Level Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}