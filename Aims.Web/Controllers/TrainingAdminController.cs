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
    public class TrainingAdminController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /TrainingAdmin/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                var trainingadmins = db.TrainingAdmins.Include(t => t.Persons).OrderBy(t=>t.Persons.FullName);
                return View(trainingadmins.ToList());
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // GET: /TrainingAdmin/Details/5

        public ActionResult Details(Guid id)
        {
            TrainingAdmin trainingadmin = db.TrainingAdmins.Find(id);
            if (trainingadmin == null)
            {
                return HttpNotFound();
            }
            return View(trainingadmin);
        }

        //
        // GET: /TrainingAdmin/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /TrainingAdmin/Create

        [HttpPost]
        public ActionResult Create(TrainingAdmin trainingadmin)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(trainingadmin.personId);
                bool countrAdmin = usermanager.checkCountryAdmin(trainingadmin.personId);
                bool indicatorManager = usermanager.checkIndicatorManager(trainingadmin.personId);
                bool hqAdmin = usermanager.checkHQAdmin(trainingadmin.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(trainingadmin.personId);
   
                string p = db.People.Find(trainingadmin.personId).FullName;
                if (userSuperAdmin == true)
                {
                    usermanager.deleteFromSuperAdmin(trainingadmin.personId);
                    trainingadmin.trainingAdminId = Guid.NewGuid();
                    db.TrainingAdmins.Add(trainingadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), trainingadmin.trainingAdminId);
                    if (usermanager.checkGuest(trainingadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(trainingadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Training Admin Added. [" + p + "] Priviledges Revoked from Super Administrator";
                    return RedirectToAction("Index");
                }
                else if (countrAdmin == true)
                {
                    usermanager.deleteFromCountryAdmin(trainingadmin.personId);
                    trainingadmin.trainingAdminId = Guid.NewGuid();
                    db.TrainingAdmins.Add(trainingadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), trainingadmin.trainingAdminId);
                    if (usermanager.checkGuest(trainingadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(trainingadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Training Admin Added. [" + p + "] Priviledges Revoked from Country Manager";
                    return RedirectToAction("Index");
                }
                else if (indicatorManager == true)
                {
                    usermanager.deleteFromIndicatorManager(trainingadmin.personId);
                    trainingadmin.trainingAdminId = Guid.NewGuid();
                    db.TrainingAdmins.Add(trainingadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), trainingadmin.trainingAdminId);
                    if (usermanager.checkGuest(trainingadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(trainingadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Training Admin Added. [" + p + "] Priviledges Revoked from Indicator Manager";
                    return RedirectToAction("Index");
                }
                else if (hqAdmin == true)
                {
                    usermanager.deleteFromHQAdmin(trainingadmin.personId);
                    trainingadmin.trainingAdminId = Guid.NewGuid();
                    db.TrainingAdmins.Add(trainingadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), trainingadmin.trainingAdminId);
                    if (usermanager.checkGuest(trainingadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(trainingadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Training Admin Added. [" + p + "] Priviledges Revoked from HQ Admin";
                    return RedirectToAction("Index");
                }
                else if (managingUnitAdmin == true)
                {
                    usermanager.deleteFromCourseManagement(trainingadmin.personId);
                    trainingadmin.trainingAdminId = Guid.NewGuid();
                    db.TrainingAdmins.Add(trainingadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), trainingadmin.trainingAdminId);
                    if (usermanager.checkGuest(trainingadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(trainingadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Training Admin Added. [" + p + "] Priviledges Revoked from Management Unit Admin";
                    return RedirectToAction("Index");
                }

                else
                {
                    string name = db.TrainingAdmins.Where(t => t.personId == trainingadmin.personId).Select(t => t.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person [" + name + "] is already a Training Admin";
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                        return View("Create");
                    }
                    else
                    {
                        trainingadmin.trainingAdminId = Guid.NewGuid();
                        db.TrainingAdmins.Add(trainingadmin);
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), trainingadmin.trainingAdminId);
                        if (usermanager.checkGuest(trainingadmin.personId) == true)
                        {
                            usermanager.deleteFromGuest(trainingadmin.personId);
                        }
                        TempData["SuccessMessage"] = "Success!! Training Admin Added";
                        return RedirectToAction("Index");
                    }
                   
                }
                
            }

            ViewBag.personId = new SelectList(db.People, "Id", "LastName", trainingadmin.personId);
            return View(trainingadmin);
        }

        //
        // GET: /TrainingAdmin/Edit/5

        public ActionResult Edit(Guid id)
        {
            TrainingAdmin trainingadmin = db.TrainingAdmins.Find(id);
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (trainingadmin == null)
            {
                return HttpNotFound();
            } if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", trainingadmin.personId);
                return View(trainingadmin);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /TrainingAdmin/Edit/5

        [HttpPost]
        public ActionResult Edit(TrainingAdmin trainingadmin)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(trainingadmin.personId);
                bool countrAdmin = usermanager.checkCountryAdmin(trainingadmin.personId);
                bool indicatorManager = usermanager.checkIndicatorManager(trainingadmin.personId);
                bool hqAdmin = usermanager.checkHQAdmin(trainingadmin.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(trainingadmin.personId);

                string p = db.People.Find(trainingadmin.personId).FullName;
                if (userSuperAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Super Administrator Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", trainingadmin.personId);
                    return View("Edit");
                }
                else if (countrAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Country Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", trainingadmin.personId);
                    return View("Edit");
                }
                else if (indicatorManager == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is an Indicator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", trainingadmin.personId);
                    return View("Edit");
                }
                else if (hqAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a HQ Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", trainingadmin.personId);
                    return View("Edit");
                }
                else if (managingUnitAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Course Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", trainingadmin.personId);
                    return View("Edit");
                }

                else
                {
                    string name = db.TrainingAdmins.Where(t => t.personId == trainingadmin.personId && t.trainingAdminId!=trainingadmin.trainingAdminId).Select(t => t.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person [" + name + "] is already a Training Admin";
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", trainingadmin.personId);
                        return View("Edit");
                    }
                    else
                    {
                        db.Entry(trainingadmin).State = EntityState.Modified;
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), trainingadmin.trainingAdminId);
                        if (usermanager.checkGuest(trainingadmin.personId) == true)
                        {
                            usermanager.deleteFromGuest(trainingadmin.personId);
                        }
                        TempData["SuccessMessage"] = "Success!! Training Admin Updated";
                        return RedirectToAction("Index");
                    }
                    
                }
            }
            ViewBag.personId = new SelectList(db.People, "Id", "LastName", trainingadmin.personId);
            return View(trainingadmin);
        }

        //
        // GET: /TrainingAdmin/Delete/5

        public ActionResult Delete(Guid id)
        {
            TrainingAdmin trainingadmin = db.TrainingAdmins.Find(id);
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (trainingadmin == null)
            {
                return HttpNotFound();
            } if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People, "Id", "LastName", trainingadmin.personId);
                return View(trainingadmin);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /TrainingAdmin/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            TrainingAdmin trainingadmin = db.TrainingAdmins.Find(id);
            db.TrainingAdmins.Remove(trainingadmin);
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