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
    public class LocationController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModLocation/Location/

        public ViewResult Index()
        {
            var locations = db.Locations.Include(l => l.Countries).Include(l => l.LocationLevels).OrderBy(l=>l.locationName);
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(locations.ToList());
        }

        //
        // GET: /ModLocation/Location/Details/5

        public ViewResult Details(Guid id)
        {
            Location location = db.Locations.Find(id);
            return View(location);
        }
        public JsonResult GetLocations()
        {
            var loclist = db.Locations.ToList();
            var locdata = loclist.Select(ld => new SelectListItem { Text = ld.locationName, Value = ld.locationId.ToString() });
            return Json(locdata, JsonRequestBehavior.AllowGet);
        }
        //
        // GET: /ModLocation/Location/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.countryId = new SelectList(db.Countries.Where(c => c.countryActive == true).OrderBy(c=>c.countryName), "Id", "countryName");
                ViewBag.locationLevelId = new SelectList(db.LocationLevels.Where(l => l.locationLevelActive == true).OrderBy(l=>l.locationLevelName), "locationLevelId", "locationLevelName");
                
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        } 

        //
        // POST: /ModLocation/Location/Create

        [HttpPost]
        public ActionResult Create(Location location)
        {
            if (ModelState.IsValid)
            {
                string name = db.Locations.Where(l => l.locationName == location.locationName).Select(l => l.locationName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Location with Name [" + name + "] Exists.";
                    ViewBag.countryId = new SelectList(db.Countries.Where(c => c.countryActive == true).OrderBy(c => c.countryName), "Id", "countryName");
                    ViewBag.locationLevelId = new SelectList(db.LocationLevels.Where(l => l.locationLevelActive == true).OrderBy(l => l.locationLevelName), "locationLevelId", "locationLevelName");
                
                    return View("Create");
                }
                else
                {
                    location.locationId = Guid.NewGuid();
                    db.Locations.Add(location);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Location Added Successfully";
                    return RedirectToAction("Index"); 
                }
               
            }

            ViewBag.countryId = new SelectList(db.Countries.Where(c=>c.countryActive==true), "Id", "countryName", location.countryId);
            ViewBag.locationLevelId = new SelectList(db.LocationLevels.Where(l=>l.locationLevelActive==true), "locationLevelId", "locationLevelName", location.locationLevelId);
            return View(location);
        }
        public ActionResult Deactivate(Guid locationId)
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Location location = db.Locations.Find(locationId);
                location.locationStatus = false;
                db.Entry(location).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to deactivate";
                return View("Index");
            }
            
        }
        public ActionResult Activate(Guid locationId)
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Location location = db.Locations.Find(locationId);
                location.locationStatus = true;
                db.Entry(location).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to activate";
                return View("Index");
            }
            
        }
        //
        // GET: /ModLocation/Location/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Location location = db.Locations.Find(id);
                ViewBag.countryId = new SelectList(db.Countries.Where(c => c.countryActive == true).OrderBy(c=>c.countryName), "Id", "countryName", location.countryId);
                ViewBag.locationLevelId = new SelectList(db.LocationLevels.Where(l => l.locationLevelActive == true).OrderBy(l=>l.locationLevelName), "locationLevelId", "locationLevelName", location.locationLevelId);
                return View(location);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        }

        //
        // POST: /ModLocation/Location/Edit/5

        [HttpPost]
        public ActionResult Edit(Location location)
        {
            if (ModelState.IsValid)
            {
                string name = db.Locations.Where(l => l.locationName == location.locationName&&l.locationId!=location.locationId).Select(l => l.locationName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Location with Name [" + name + "] Exists.";
                    ViewBag.countryId = new SelectList(db.Countries.Where(c => c.countryActive == true).OrderBy(c=>c.countryName), "Id", "countryName", location.countryId);
                    ViewBag.locationLevelId = new SelectList(db.LocationLevels.Where(l => l.locationLevelActive == true).OrderBy(l=>l.locationLevelName), "locationLevelId", "locationLevelName", location.locationLevelId);
                    return View("Edit");
                }
                else
                {
                    db.Entry(location).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Location Updated Successfully";
                    return RedirectToAction("Index");
                }
               
            }
            ViewBag.countryId = new SelectList(db.Countries.Where(c => c.countryActive == true), "Id", "countryName", location.countryId);
            ViewBag.locationLevelId = new SelectList(db.LocationLevels.Where(l => l.locationLevelActive == true), "locationLevelId", "locationLevelName", location.locationLevelId);
            return View(location);
        }

        //
        // GET: /ModLocation/Location/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Location location = db.Locations.Find(id);
                return View(location);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /ModLocation/Location/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            Location location = db.Locations.Find(id);
            db.Locations.Remove(location);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Location Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}