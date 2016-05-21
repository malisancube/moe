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
    public class HQAdminController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /HQAdmin/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                return View(db.HQAdmins.Include(h=>h.Persons).ToList().OrderBy(h=>h.Persons.FullName));
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // GET: /HQAdmin/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /HQAdmin/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /HQAdmin/Create

        [HttpPost]
        public ActionResult Create(HQAdmin hqadmin)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(hqadmin.personId);
                bool countrAdmin = usermanager.checkCountryAdmin(hqadmin.personId);
                bool indicatorManager=usermanager.checkIndicatorManager(hqadmin.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(hqadmin.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(hqadmin.personId);

                string p = db.People.Find(hqadmin.personId).FullName;
                if (userSuperAdmin == true)
                {
                    usermanager.deleteFromSuperAdmin(hqadmin.personId);
                    hqadmin.Id = Guid.NewGuid();
                    db.HQAdmins.Add(hqadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), hqadmin.Id);
                    if (usermanager.checkGuest(hqadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(hqadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! HQ Admin Added. [" + p + "] Priviledges Revoked from Super Administrator";
                    return RedirectToAction("Index");
                }
                else if (countrAdmin == true)
                {
                    usermanager.deleteFromCountryAdmin(hqadmin.personId);
                    hqadmin.Id = Guid.NewGuid();
                    db.HQAdmins.Add(hqadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), hqadmin.Id);
                    if (usermanager.checkGuest(hqadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(hqadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! HQ Admin Added. [" + p + "] Priviledges Revoked from Country Manager";
                    return RedirectToAction("Index");
                }
                else if (indicatorManager == true)
                {
                    usermanager.deleteFromIndicatorManager(hqadmin.personId);
                    hqadmin.Id = Guid.NewGuid();
                    db.HQAdmins.Add(hqadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), hqadmin.Id);
                    if (usermanager.checkGuest(hqadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(hqadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! HQ Admin Added. [" + p + "] Priviledges Revoked from Indicator Manager";
                    return RedirectToAction("Index");
                }
                else if (trainingAdmin == true)
                {
                    usermanager.deleteFromTrainingAdmin(hqadmin.personId);
                    hqadmin.Id = Guid.NewGuid();
                    db.HQAdmins.Add(hqadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), hqadmin.Id);
                    if (usermanager.checkGuest(hqadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(hqadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! HQ Admin Added. [" + p + "] Priviledges Revoked from Training Admin";
                    return RedirectToAction("Index");
                }
                else if (managingUnitAdmin == true)
                {
                    usermanager.deleteFromCourseManagement(hqadmin.personId);
                    hqadmin.Id = Guid.NewGuid();
                    db.HQAdmins.Add(hqadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), hqadmin.Id);
                    if (usermanager.checkGuest(hqadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(hqadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! HQ Admin Added. [" + p + "] Priviledges Revoked from Management Unit Admin";
                    return RedirectToAction("Index");
                }

                else
                {
                    string name = db.HQAdmins.Where(hq => hq.personId == hqadmin.personId).Select(hq => hq.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person[" + name + "] is already a HQ Admin";
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                        return View("Create");
                    }
                    else
                    {
                        hqadmin.Id = Guid.NewGuid();
                        db.HQAdmins.Add(hqadmin);
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), hqadmin.Id);
                        if (usermanager.checkGuest(hqadmin.personId) == true)
                        {
                            usermanager.deleteFromGuest(hqadmin.personId);
                        }
                        TempData["SuccessMessage"] = "Success!! HQ Admin Added";
                        return RedirectToAction("Index");

                    }
                }
                
                
                
            }
            ViewBag.personId = new SelectList(db.People, "Id", "FullName", hqadmin.personId);
            return View(hqadmin);
        }

        //
        // GET: /HQAdmin/Edit/5

        public ActionResult Edit(Guid id)
        {
            HQAdmin hqadmin = db.HQAdmins.Find(id);
            if (hqadmin == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName",hqadmin.personId);
                return View(hqadmin);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        }

        //
        // POST: /HQAdmin/Edit/5

        [HttpPost]
        public ActionResult Edit(HQAdmin hqadmin)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(hqadmin.personId);
                bool countrAdmin = usermanager.checkCountryAdmin(hqadmin.personId);
                bool indicatorManager = usermanager.checkIndicatorManager(hqadmin.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(hqadmin.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(hqadmin.personId);

                string p = db.People.Find(hqadmin.personId).FullName;
                if (userSuperAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Super Administrator Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", hqadmin.personId);
                    return View("Edit");
                }
                else if (countrAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Country Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", hqadmin.personId);
                    return View("Edit");
                }
                else if (indicatorManager == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is an Indicator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", hqadmin.personId);
                    return View("Edit");
                }
                else if (trainingAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Training Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", hqadmin.personId);
                    return View("Edit");
                }
                else if (managingUnitAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Course Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", hqadmin.personId);
                    return View("Edit");
                }

                else
                {
                    string name = db.HQAdmins.Where(hq => hq.personId == hqadmin.personId && hq.Id != hqadmin.Id).Select(hq => hq.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person is already a HQ Admin";
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", hqadmin.personId);
                        return View("Edit");
                    }
                    else
                    {
                        db.Entry(hqadmin).State = EntityState.Modified;
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), hqadmin.Id);
                        if (usermanager.checkGuest(hqadmin.personId) == true)
                        {
                            usermanager.deleteFromGuest(hqadmin.personId);
                        }
                        TempData["SuccessMessage"] = "Success!! HQ Admin Edited";
                        return RedirectToAction("Index");
                    }
                }
                
                
            }
            ViewBag.personId = new SelectList(db.People, "Id", "FullName", hqadmin.personId);
            return View(hqadmin);
        }

        //
        // GET: /HQAdmin/Delete/5

        public ActionResult Delete(Guid id)
        {
            HQAdmin hqadmin = db.HQAdmins.Find(id);
            if (hqadmin == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
               // ViewBag.Id = new SelectList(db.People, "Id", "FullName", hqadmin.Id);
                return View(hqadmin);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /HQAdmin/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            HQAdmin hqadmin = db.HQAdmins.Find(id);
            db.HQAdmins.Remove(hqadmin);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), hqadmin.Id);
            return RedirectToAction("Index");
        }
    }
}
