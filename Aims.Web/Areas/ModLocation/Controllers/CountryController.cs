using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModLocation.Models;
using Aims.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.ViewModel;
using System.Reflection;

namespace Aims.Areas.ModLocation.Controllers
{ 
    public class CountryController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModLocation/Country/

        public ViewResult Index(Guid officeId)
        {
            ViewBag.officeId = officeId;
           var countries = db.Countries.Include(c => c.CountryStatuses).OrderBy(c=>c.countryName);
            return View(countries.ToList());
        }

        //
        // GET: /ModLocation/Country/Details/5

        public ViewResult Details(Guid id)
        {
            Country country = db.Countries.Find(id);
            return View(country);
        }

        //
        // GET: /ModLocation/Country/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if(authorised==true)
            {
                ViewBag.countryStatusId = new SelectList(db.CountryStatus.Where(c => c.statusActive == true).OrderBy(c=>c.countryStatusName), "countryStatusId", "countryStatusName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }

            
        } 

        //
        // POST: /ModLocation/Country/Create

        [HttpPost]
        public ActionResult Create(Country country)
        {
            if (ModelState.IsValid)
            {
                string name = db.Countries.Where(c => c.countryName == country.countryName).Select(c => c.countryName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Country with Name [" + name + "] Exists.";
                    ViewBag.countryStatusId = new SelectList(db.CountryStatus.Where(c => c.statusActive == true), "countryStatusId", "countryStatusName");
                    return View("Create");
                }
                else
                {
                    country.Id = Guid.NewGuid();
                    db.Countries.Add(country);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), country.Id);
                    TempData["SuccessMessage"] = "Success!! Country Added Successfully";
                    return RedirectToAction("Index"); 
                }
                
            }

            ViewBag.countryStatusId = new SelectList(db.CountryStatus.Where(c=>c.statusActive==true), "countryStatusId", "countryStatusName", country.countryStatusId);
            return View(country);
        }
        public ActionResult MergeCountry()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                List<Country> countries = db.Countries.ToList();
                ViewBag.parentCountry = new SelectList(db.Countries, "Id", "countryName");
                return View(countries);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        }
        [HttpPost]
        public ActionResult MergeCountry(Guid parentCountry, List<Guid> childCountries)
        {
            Country country = db.Countries.Find(parentCountry);

            foreach (var item in childCountries)
            {
                List<ProjectCountry> pr = db.ProjectCountries.Where(pc => pc.countryId == item).ToList();
                List<Location> loc = db.Locations.Where(l => l.countryId == item).ToList();
                List<AmrefOffice> office = db.AmrefOffices.Where(a => a.countryId == item).ToList();
                

                foreach (var projectCountry in pr)
                {
                    if (projectCountry.countryId != parentCountry)
                    {
                        projectCountry.countryId = parentCountry;
                        db.Entry(projectCountry).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                    else
                    {
                        db.SaveChanges();
                    }
                   
                }
                foreach (var location in loc)
                {
                    if (location.countryId != parentCountry)
                    {
                        location.countryId = parentCountry;
                        db.Entry(location).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                    else
                    {
                        db.SaveChanges();
                    }
                    
                }
                foreach (var amrefOffice in office)
                {
                    if (amrefOffice.countryId != parentCountry)
                    {
                        amrefOffice.countryId = parentCountry;
                        db.Entry(amrefOffice).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                    else
                    {
                        db.SaveChanges();
                    }
                    
                }
                Country c = db.Countries.Find(item);
                db.Countries.Remove(c);
                db.SaveChanges();
               

            }
            return RedirectToAction("MergeCountry");
        }
        public ActionResult Deactivate(Guid countryId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Country country = db.Countries.Find(countryId);
                country.countryActive = false;
                db.Entry(country).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), country.Id);
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to deactivate";
                return View("Index");
            }
            
        }
        public ActionResult Activate(Guid countryId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Country country = db.Countries.Find(countryId);
                country.countryActive = true;
                db.Entry(country).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), country.Id);
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to activate";
                return View("Index");
            }
            
        }
        //
        // GET: /ModLocation/Country/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Country country = db.Countries.Find(id);
                ViewBag.countryStatusId = new SelectList(db.CountryStatus.Where(c => c.statusActive == true).OrderBy(c=>c.countryStatusName), "countryStatusId", "countryStatusName", country.countryStatusId);
                return View(country);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        }

        //
        // POST: /ModLocation/Country/Edit/5

        [HttpPost]
        public ActionResult Edit(Country country)
        {
            if (ModelState.IsValid)
            {
                string name = db.Countries.Where(c => c.countryName == country.countryName && c.Id!=country.Id).Select(c => c.countryName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Country with Name [" + name + "] Exists.";
                    ViewBag.countryStatusId = new SelectList(db.CountryStatus.Where(c => c.statusActive == true), "countryStatusId", "countryStatusName");
                    return View("Edit");
                }
                else
                {
                    db.Entry(country).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), country.Id);
                    TempData["SuccessMessage"] = "Success!! Country Updated Successfully";
                    return RedirectToAction("Index");
                }
               
            }
            ViewBag.countryStatusId = new SelectList(db.CountryStatus.Where(c => c.statusActive == true), "countryStatusId", "countryStatusName", country.countryStatusId);
            return View(country);
        }

        //
        // GET: /ModLocation/Country/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Country country = db.Countries.Find(id);
               // ViewBag.countryStatusId = new SelectList(db.CountryStatus.Where(c => c.statusActive == true).OrderBy(c => c.countryStatusName), "countryStatusId", "countryStatusName", country.countryStatusId);
                return View(country);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ModLocation/Country/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            Country country = db.Countries.Find(id);
            db.Countries.Remove(country);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Country Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}