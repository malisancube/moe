using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Models;
using Aims.ViewModel;
using System.Reflection;

namespace Aims.Controllers
{
    public class ManagementUnitAdminController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ManagementUnitAdmin/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                var managementunitadmins = db.ManagementUnitAdmins.Include(m => m.Persons).Include(m=>m.ManagingUnits).OrderBy(m=>m.Persons.FullName);
                return View(managementunitadmins.ToList());
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        }

        //
        // GET: /ManagementUnitAdmin/Details/5

        public ActionResult Details(Guid id)
        {
            ManagementUnitAdmin managementunitadmin = db.ManagementUnitAdmins.Find(id);
            if (managementunitadmin == null)
            {
                return HttpNotFound();
            }
            return View(managementunitadmin);
        }

        //
        // GET: /ManagementUnitAdmin/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m=>m.managingUnitName), "managingUnitId", "managingUnitName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ManagementUnitAdmin/Create

        [HttpPost]
        public ActionResult Create(ManagementUnitAdmin managementunitadmin)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(managementunitadmin.personId);
                bool countrAdmin = usermanager.checkCountryAdmin(managementunitadmin.personId);
                bool indicatorManager = usermanager.checkIndicatorManager(managementunitadmin.personId);
                bool hqAdmin = usermanager.checkHQAdmin(managementunitadmin.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(managementunitadmin.personId);

                string p = db.People.Find(managementunitadmin.personId).FullName;
                if (userSuperAdmin == true)
                {
                    usermanager.deleteFromSuperAdmin(managementunitadmin.personId);
                    managementunitadmin.managementUnitAdminId = Guid.NewGuid();
                    db.ManagementUnitAdmins.Add(managementunitadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), managementunitadmin.managementUnitAdminId);
                    if (usermanager.checkGuest(managementunitadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(managementunitadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Management Unit Admin Added. [" + p + "] Priviledges Revoked from Super Administrator";
                    return RedirectToAction("Index");
                }
                else if (countrAdmin == true)
                {
                    usermanager.deleteFromCountryAdmin(managementunitadmin.personId);
                    managementunitadmin.managementUnitAdminId = Guid.NewGuid();
                    db.ManagementUnitAdmins.Add(managementunitadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), managementunitadmin.managementUnitAdminId);
                    if (usermanager.checkGuest(managementunitadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(managementunitadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Management Unit Admin Added. [" + p + "] Priviledges Revoked from Country Manager";
                    return RedirectToAction("Index");
                }
                else if (indicatorManager == true)
                {
                    usermanager.deleteFromIndicatorManager(managementunitadmin.personId);
                    managementunitadmin.managementUnitAdminId = Guid.NewGuid();
                    db.ManagementUnitAdmins.Add(managementunitadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), managementunitadmin.managementUnitAdminId);
                    if (usermanager.checkGuest(managementunitadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(managementunitadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Management Unit Admin Added. [" + p + "] Priviledges Revoked from Indicator Manager";
                    return RedirectToAction("Index");
                }
                else if (hqAdmin == true)
                {
                    usermanager.deleteFromHQAdmin(managementunitadmin.personId);
                    managementunitadmin.managementUnitAdminId = Guid.NewGuid();
                    db.ManagementUnitAdmins.Add(managementunitadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), managementunitadmin.managementUnitAdminId);
                    if (usermanager.checkGuest(managementunitadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(managementunitadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Management Unit Admin Added. [" + p + "] Priviledges Revoked from HQ Admin";
                    return RedirectToAction("Index");
                }
                else if (trainingAdmin == true)
                {
                    usermanager.deleteFromTrainingAdmin(managementunitadmin.personId);
                    managementunitadmin.managementUnitAdminId = Guid.NewGuid();
                    db.ManagementUnitAdmins.Add(managementunitadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), managementunitadmin.managementUnitAdminId);
                    if (usermanager.checkGuest(managementunitadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(managementunitadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Management Unit Admin Added. [" + p + "] Priviledges Revoked from Training Admin";
                    return RedirectToAction("Index");
                }

                else
                {
                    string name = db.ManagementUnitAdmins.Where(t => t.personId == managementunitadmin.personId && t.managingUnitId==managementunitadmin.managingUnitId).Select(t => t.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person [" + name + "] is already a Course Admin to this Department" + managementunitadmin.ManagingUnits.managingUnitName;
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                        ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName), "managingUnitId", "managingUnitName");
                        return View("Create");
                    }
                    else
                    {
                        managementunitadmin.managementUnitAdminId = Guid.NewGuid();
                        db.ManagementUnitAdmins.Add(managementunitadmin);
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), managementunitadmin.managementUnitAdminId);
                        if (usermanager.checkGuest(managementunitadmin.personId) == true)
                        {
                            usermanager.deleteFromGuest(managementunitadmin.personId);
                        }
                        return RedirectToAction("Index");
                    }
                }
                
            }

            ViewBag.personId = new SelectList(db.People, "Id", "LastName", managementunitadmin.personId);
            return View(managementunitadmin);
        }

        //
        // GET: /ManagementUnitAdmin/Edit/5

        public ActionResult Edit(Guid id)
        {
            ManagementUnitAdmin managementunitadmin = db.ManagementUnitAdmins.Find(id);
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.Name.ToString());
           
            if (managementunitadmin == null)
            {
                return HttpNotFound();
            }
            if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName",managementunitadmin.personId);
                ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName), "managingUnitId", "managingUnitName",managementunitadmin.managingUnitId);
                return View(managementunitadmin);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        }

        //
        // POST: /ManagementUnitAdmin/Edit/5

        [HttpPost]
        public ActionResult Edit(ManagementUnitAdmin managementunitadmin)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(managementunitadmin.personId);
                bool countrAdmin = usermanager.checkCountryAdmin(managementunitadmin.personId);
                bool indicatorManager = usermanager.checkIndicatorManager(managementunitadmin.personId);
                bool hqAdmin = usermanager.checkHQAdmin(managementunitadmin.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(managementunitadmin.personId);

                string p = db.People.Find(managementunitadmin.personId).FullName;
                if (userSuperAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Super Administrator Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", managementunitadmin.personId);
                    ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName), "managingUnitId", "managingUnitName", managementunitadmin.managingUnitId);
                    return View("Edit");
                }
                else if (countrAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Country Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", managementunitadmin.personId);
                    ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName), "managingUnitId", "managingUnitName", managementunitadmin.managingUnitId);
                    return View("Edit");
                }
                else if (indicatorManager == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is an Indicator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", managementunitadmin.personId);
                    ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName), "managingUnitId", "managingUnitName", managementunitadmin.managingUnitId);
                    return View("Edit");
                }
                else if (hqAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a HQ Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", managementunitadmin.personId);
                    ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName), "managingUnitId", "managingUnitName", managementunitadmin.managingUnitId);
                    return View("Edit");
                }
                else if (trainingAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Training Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", managementunitadmin.personId);
                    ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName), "managingUnitId", "managingUnitName", managementunitadmin.managingUnitId);
                    return View("Edit");
                }

                else
                {
                    string name = db.ManagementUnitAdmins.Where(m => m.personId == managementunitadmin.personId&&m.managingUnitId==managementunitadmin.managingUnitId && m.managementUnitAdminId!=managementunitadmin.managementUnitAdminId).Select(m => m.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person [" + name + "] is already a Course Admin to this department"+managementunitadmin.ManagingUnits.managingUnitName;
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", managementunitadmin.personId);
                        ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName), "managingUnitId", "managingUnitName", managementunitadmin.managingUnitId);
                        return View("Edit");
                    }
                    else
                    {
                        db.Entry(managementunitadmin).State = EntityState.Modified;
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), managementunitadmin.managementUnitAdminId);
                        if (usermanager.checkGuest(managementunitadmin.personId) == true)
                        {
                            usermanager.deleteFromGuest(managementunitadmin.personId);
                        }
                        return RedirectToAction("Index");
                    }
                }
                
            }
            ViewBag.personId = new SelectList(db.People, "Id", "LastName", managementunitadmin.personId);
            return View(managementunitadmin);
        }

        //
        // GET: /ManagementUnitAdmin/Delete/5

        public ActionResult Delete(Guid id)
        {
            ManagementUnitAdmin managementunitadmin = db.ManagementUnitAdmins.Find(id);
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.Name.ToString());

            if (managementunitadmin == null)
            {
                return HttpNotFound();
            }
            if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People, "Id", "LastName", managementunitadmin.personId);
                return View(managementunitadmin);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ManagementUnitAdmin/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            ManagementUnitAdmin managementunitadmin = db.ManagementUnitAdmins.Find(id);
            db.ManagementUnitAdmins.Remove(managementunitadmin);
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