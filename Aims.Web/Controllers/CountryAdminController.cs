using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Models;
using Aims.ViewModel;
using System.Reflection;
using System.Data;

namespace Aims.Controllers
{
    public class CountryAdminController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /CountryAdmin/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                var countryadmins = db.CountryAdmins.Include(c => c.Persons).Include(c => c.AmrefOffices).OrderBy(c => c.Persons.FullName);
                return View(countryadmins.ToList());
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // GET: /CountryAdmin/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /CountryAdmin/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName");
                ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a=>a.amrefOfficeName), "Id", "amrefOfficeName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
               // ViewBag.Id = new SelectList(db.AmrefOffices, "Id", "amrefOfficeName");
                return View();
            }
        }

        //
        // POST: /CountryAdmin/Create

        [HttpPost]
        public ActionResult Create(CountryAdmin countryadmin)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(countryadmin.personId);
                bool hqAdmin = usermanager.checkHQAdmin(countryadmin.personId);
             //   bool countrAdmin = usermanager.checkCountryAdmin(countryadmin.Id);
                bool indicatorManager = usermanager.checkIndicatorManager(countryadmin.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(countryadmin.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(countryadmin.personId);

                string p = db.People.Find(countryadmin.personId).FullName;
                if (userSuperAdmin == true)
                {
                    usermanager.deleteFromSuperAdmin(countryadmin.personId);
                    countryadmin.countryAdminId = Guid.NewGuid();
                    db.CountryAdmins.Add(countryadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), countryadmin.countryAdminId);
                    if (usermanager.checkGuest(countryadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(countryadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Country Admin Added. [" + p + "] Priviledges Revoked from Super Administrator";
                    return RedirectToAction("Index");
                }
                else if (hqAdmin == true)
                {
                    usermanager.deleteFromHQAdmin(countryadmin.personId);
                    countryadmin.countryAdminId = Guid.NewGuid();
                    db.CountryAdmins.Add(countryadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), countryadmin.countryAdminId);
                    if (usermanager.checkGuest(countryadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(countryadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Country Admin Added. [" + p + "] Priviledges Revoked from HQ Administrator";
                    return RedirectToAction("Index");
                }
                else if (indicatorManager == true)
                {
                    usermanager.deleteFromIndicatorManager(countryadmin.personId);
                    countryadmin.countryAdminId = Guid.NewGuid();
                    db.CountryAdmins.Add(countryadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), countryadmin.countryAdminId);
                    if (usermanager.checkGuest(countryadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(countryadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Country Admin Added. [" + p + "] Priviledges Revoked from Indicator Manager";
                    return RedirectToAction("Index");
                }
                else if (trainingAdmin == true)
                {
                    usermanager.deleteFromTrainingAdmin(countryadmin.personId);
                    countryadmin.countryAdminId = Guid.NewGuid();
                    db.CountryAdmins.Add(countryadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), countryadmin.countryAdminId);
                    if (usermanager.checkGuest(countryadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(countryadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Country Admin Added. [" + p + "] Priviledges Revoked from Training Admin";
                    return RedirectToAction("Index");
                }
                else if (managingUnitAdmin == true)
                {
                    usermanager.deleteFromCourseManagement(countryadmin.personId);
                    countryadmin.countryAdminId = Guid.NewGuid();
                    db.CountryAdmins.Add(countryadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), countryadmin.countryAdminId);
                    if (usermanager.checkGuest(countryadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(countryadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Country Admin Added. [" + p + "] Priviledges Revoked from Management Unit Admin";
                    return RedirectToAction("Index");
                }

                else
                {
                    string name = db.CountryAdmins.Where(c => c.personId == countryadmin.personId).Select(c => c.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person[" + name + "] is already a Country Admin";
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                        ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName), "Id", "amrefOfficeName");
                        return View("Create");
                    }
                    else
                    {
                        countryadmin.countryAdminId = Guid.NewGuid();
                        db.CountryAdmins.Add(countryadmin);
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), countryadmin.countryAdminId);
                        if (usermanager.checkGuest(countryadmin.personId) == true)
                        {
                            usermanager.deleteFromGuest(countryadmin.personId);
                        }
                        TempData["SuccessMessage"] = "Success!! Country Admin Added";
                        return RedirectToAction("Index");

                    }
                }
                


            }
            ViewBag.personId = new SelectList(db.People, "Id", "FullName", countryadmin.personId);
            return View(countryadmin);
        }

        //
        // GET: /CountryAdmin/Edit/5

        public ActionResult Edit(Guid id)
        {
            CountryAdmin countryadmin = db.CountryAdmins.Find(id);
            if (countryadmin == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName",countryadmin.personId);
                ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName), "Id", "amrefOfficeName",countryadmin.amrefOfficeId);
                return View(countryadmin);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }

        }

        //
        // POST: /CountryAdmin/Edit/5

        [HttpPost]
        public ActionResult Edit(CountryAdmin countryadmin)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(countryadmin.personId);
                bool hqAdmin = usermanager.checkHQAdmin(countryadmin.personId);
                //   bool countrAdmin = usermanager.checkCountryAdmin(countryadmin.Id);
                bool indicatorManager = usermanager.checkIndicatorManager(countryadmin.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(countryadmin.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(countryadmin.personId);

                string p = db.People.Find(countryadmin.personId).FullName;
                if (userSuperAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Super Administrator Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", countryadmin.personId);
                    ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName), "Id", "amrefOfficeName", countryadmin.amrefOfficeId);
                    return View("Edit");
                }
                else if (hqAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a HQ Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", countryadmin.personId);
                    ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName), "Id", "amrefOfficeName", countryadmin.amrefOfficeId);
                    return View("Edit");
                }
                else if (indicatorManager == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is an Indicator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", countryadmin.personId);
                    ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName), "Id", "amrefOfficeName", countryadmin.amrefOfficeId);
                    return View("Edit");
                }
                else if (trainingAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Training Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", countryadmin.personId);
                    ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName), "Id", "amrefOfficeName", countryadmin.amrefOfficeId);
                    return View("Edit");
                }
                else if (managingUnitAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Course Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People, "Id", "FullName", countryadmin.personId);
                    ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices, "Id", "amrefOfficeName", countryadmin.amrefOfficeId);
                    return View("Edit");
                }

                else
                {
                    string name = db.CountryAdmins.Where(hq => hq.personId == countryadmin.personId && hq.countryAdminId != countryadmin.countryAdminId).Select(hq => hq.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person is already a Country Admin";
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", countryadmin.personId);
                        ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName), "Id", "amrefOfficeName", countryadmin.amrefOfficeId);
                        return View("Edit");
                    }
                    else
                    {
                        db.Entry(countryadmin).State = EntityState.Modified;
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), countryadmin.countryAdminId);
                        if (usermanager.checkGuest(countryadmin.personId) == true)
                        {
                            usermanager.deleteFromGuest(countryadmin.personId);
                        }
                        TempData["SuccessMessage"] = "Success!! Country Admin Updated";
                        return RedirectToAction("Index");
                    }
                }
                

            }
            ViewBag.personId = new SelectList(db.People, "Id", "FullName", countryadmin.personId);
            return View(countryadmin);
        }

        //
        // GET: /CountryAdmin/Delete/5

        public ActionResult Delete(Guid id)
        {
            CountryAdmin countryadmin = db.CountryAdmins.Find(id);
            if (countryadmin == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                
                return View(countryadmin);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /CountryAdmin/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            CountryAdmin countryadmin = db.CountryAdmins.Find(id);
            db.CountryAdmins.Remove(countryadmin);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
