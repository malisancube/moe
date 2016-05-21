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
    public class LocationTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModLocation/LocationType/

        public ViewResult Index()
        {
            return View(db.LocationTypes.ToList().OrderBy(l=>l.locationTypeName));
        }

        //
        // GET: /ModLocation/LocationType/Details/5

        public ViewResult Details(Guid id)
        {
            LocationType locationtype = db.LocationTypes.Find(id);
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(locationtype);
        }

        //
        // GET: /ModLocation/LocationType/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                //ViewBag.locationTypeId = new SelectList(db.LocationTypes.Where(l => l.locationTypeStatus == true).OrderBy(l => l.locationTypeName), "locationTypeId", "locationTypeName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }

            
        } 

        //
        // POST: /ModLocation/LocationType/Create

        [HttpPost]
        public ActionResult Create(LocationType locationtype)
        {
            if (ModelState.IsValid)
            {
                string name = db.LocationTypes.Where(l => l.locationTypeName == locationtype.locationTypeName && l.locationTypeId!=locationtype.locationTypeId).Select(l => l.locationTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Location Type with Name [" + name + "] Exists.";
                    return View("Create");
                }
                else
                {
                    locationtype.locationTypeId = Guid.NewGuid();
                    db.LocationTypes.Add(locationtype);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Location Type Added Successfully";
                    return RedirectToAction("Index"); 
                }
                
            }

            return View(locationtype);
        }
        public ActionResult Deactivate(Guid locationTypeId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                LocationType locationtype = db.LocationTypes.Find(locationTypeId);
                locationtype.locationTypeStatus = false;
                db.Entry(locationtype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to deactivate";
                return View("Index");
            }
            
        }
        public ActionResult Activate(Guid locationTypeId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                LocationType locationtype = db.LocationTypes.Find(locationTypeId);
                locationtype.locationTypeStatus = true;
                db.Entry(locationtype).State = EntityState.Modified;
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
        // GET: /ModLocation/LocationType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                LocationType locationtype = db.LocationTypes.Find(id);
                return View(locationtype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /ModLocation/LocationType/Edit/5

        [HttpPost]
        public ActionResult Edit(LocationType locationtype)
        {
            if (ModelState.IsValid)
            {
                string name = db.LocationTypes.Where(l => l.locationTypeName == locationtype.locationTypeName).Select(l => l.locationTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Location Type with Name [" + name + "] Exists.";
                    return View("Create");
                }
                else
                {
                    db.Entry(locationtype).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Location Type Updated Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            return View(locationtype);
        }

        //
        // GET: /ModLocation/LocationType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                LocationType locationtype = db.LocationTypes.Find(id);
                return View(locationtype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ModLocation/LocationType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            LocationType locationtype = db.LocationTypes.Find(id);
            db.LocationTypes.Remove(locationtype);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Location Type Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}