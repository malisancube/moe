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
    public class IndicatorManagerController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();
        //
        //
        // GET: /IndicatorManager/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                var indicatormanagers=db.IndicatorManagers.Include(i=>i.Persons).OrderBy(i=>i.Persons.FullName);
                return View(indicatormanagers.ToList());
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // GET: /IndicatorManager/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /IndicatorManager/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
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
        // POST: /CountryAdmin/Create

        [HttpPost]
        public ActionResult Create(IndicatorManager indicatormanager)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(indicatormanager.personId);
                bool countrAdmin = usermanager.checkCountryAdmin(indicatormanager.personId);
                bool proposalManager = usermanager.checkProposalManager(indicatormanager.personId);
                bool hqAdmin = usermanager.checkHQAdmin(indicatormanager.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(indicatormanager.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(indicatormanager.personId);
               // bool projectUser = usermanager.checkProjectUser(indicatormanager.Id);
                string p = db.People.Find(indicatormanager.personId).FullName;
                if (userSuperAdmin == true)
                {
                    usermanager.deleteFromSuperAdmin(indicatormanager.personId);
                    indicatormanager.indicatorManagerId = Guid.NewGuid();
                    db.IndicatorManagers.Add(indicatormanager);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), indicatormanager.indicatorManagerId);
                    if (usermanager.checkGuest(indicatormanager.personId) == true)
                    {
                        usermanager.deleteFromGuest(indicatormanager.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Indicator Manager Added. [" + p + "] Priviledges Revoked from Super Administrator";
                    return RedirectToAction("Index");
                }
                else if (countrAdmin == true)
                {
                    usermanager.deleteFromCountryAdmin(indicatormanager.personId);
                    indicatormanager.indicatorManagerId = Guid.NewGuid();
                    db.IndicatorManagers.Add(indicatormanager);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), indicatormanager.indicatorManagerId);
                    if (usermanager.checkGuest(indicatormanager.personId) == true)
                    {
                        usermanager.deleteFromGuest(indicatormanager.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Indicator Manager Added. [" + p + "] Priviledges Revoked from Country Manager";
                    return RedirectToAction("Index");
                }
                //else if (proposalManager == true)
                //{
                //    usermanager.deleteFromSuperAdmin(indicatormanager.Id);
                //    indicatormanager.indicatorManagerId = Guid.NewGuid();
                //    db.IndicatorManagers.Add(indicatormanager);
                //    db.SaveChanges();
                //    al.saveActivityLog(this.GetType().Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), indicatormanager.indicatorManagerId);
                //    if (usermanager.checkGuest(indicatormanager.Id) == true)
                //    {
                //        usermanager.deleteFromGuest(indicatormanager.Id);
                //    }
                //    TempData["SuccessMessage"] = "Success!! Indicator Manager Added. [" + p + "] Priviledges Revoked from Proposal Manager";
                //    return RedirectToAction("Index");
                //}
                else if (hqAdmin == true)
                {
                    usermanager.deleteFromHQAdmin(indicatormanager.personId);
                    indicatormanager.indicatorManagerId = Guid.NewGuid();
                    db.IndicatorManagers.Add(indicatormanager);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), indicatormanager.indicatorManagerId);
                    if (usermanager.checkGuest(indicatormanager.personId) == true)
                    {
                        usermanager.deleteFromGuest(indicatormanager.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Indicator Manager Added. [" + p + "] Priviledges Revoked from HQ Admin";
                    return RedirectToAction("Index");
                }
                else if (managingUnitAdmin == true)
                {
                    usermanager.deleteFromCourseManagement(indicatormanager.personId);
                    indicatormanager.indicatorManagerId = Guid.NewGuid();
                    db.IndicatorManagers.Add(indicatormanager);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), indicatormanager.indicatorManagerId);
                    if (usermanager.checkGuest(indicatormanager.personId) == true)
                    {
                        usermanager.deleteFromGuest(indicatormanager.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Indicator Manager Added. [" + p + "] Priviledges Revoked from Management Unit Admin";
                    return RedirectToAction("Index");
                }
                else if (trainingAdmin == true)
                {
                    usermanager.deleteFromTrainingAdmin(indicatormanager.personId);
                    indicatormanager.indicatorManagerId = Guid.NewGuid();
                    db.IndicatorManagers.Add(indicatormanager);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), indicatormanager.indicatorManagerId);
                    if (usermanager.checkGuest(indicatormanager.personId) == true)
                    {
                        usermanager.deleteFromGuest(indicatormanager.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Indicator Manager Added. [" + p + "] Priviledges Revoked from Training Admin";
                    return RedirectToAction("Index");
                }
               
                else
                {
                    string name = db.IndicatorManagers.Where(im => im.personId == indicatormanager.personId).Select(im => im.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person is already an Indicator Manager";
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                        return View("Create");
                    }
                    else
                    {
                        indicatormanager.indicatorManagerId = Guid.NewGuid();
                        db.IndicatorManagers.Add(indicatormanager);
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), indicatormanager.indicatorManagerId);
                        if (usermanager.checkGuest(indicatormanager.personId) == true)
                        {
                            usermanager.deleteFromGuest(indicatormanager.personId);
                        }
                        TempData["SuccessMessage"] = "Success!! Indicator Manager Added";
                        return RedirectToAction("Index");

                    }
                }
                


            }
            ViewBag.personId = new SelectList(db.People, "Id", "FullName", indicatormanager.personId);
            return View(indicatormanager);
        }

        //
        // GET: /CountryAdmin/Edit/5

        public ActionResult Edit(Guid id)
        {
            IndicatorManager indicatormanager = db.IndicatorManagers.Find(id);
            if (indicatormanager == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People, "Id", "FullName", indicatormanager.personId);
                return View(indicatormanager);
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
        public ActionResult Edit(IndicatorManager indicatormanager)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(indicatormanager.personId);
                bool countrAdmin = usermanager.checkCountryAdmin(indicatormanager.personId);
                bool proposalManager = usermanager.checkProposalManager(indicatormanager.personId);
                bool hqAdmin = usermanager.checkHQAdmin(indicatormanager.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(indicatormanager.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(indicatormanager.personId);
               // bool projectUser = usermanager.checkProjectUser(indicatormanager.Id);
                string p = db.People.Find(indicatormanager.personId).FullName;
                if (userSuperAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Super Administrator Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", indicatormanager.personId);
                    return View("Edit");
                }
                else if (countrAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Country Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", indicatormanager.personId);
                    return View("Edit");
                }
                else if (proposalManager == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Proposal Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", indicatormanager.personId);
                    return View("Edit");
                }
                else if (hqAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a HQ Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", indicatormanager.personId);
                    return View("Edit");
                }
                else if (managingUnitAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Course Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", indicatormanager.personId);
                    return View("Edit");
                }
                else if (trainingAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Training Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", indicatormanager.personId);
                    return View("Edit");
                }
               
                else
                {
                    string name = db.IndicatorManagers.Where(im => im.personId == indicatormanager.personId && im.indicatorManagerId != indicatormanager.indicatorManagerId).Select(im => im.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person is already an Indicator Manager";
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", indicatormanager.personId);
                        return View("Edit");
                    }
                    else
                    {
                        db.Entry(indicatormanager).State = EntityState.Modified;
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), indicatormanager.indicatorManagerId);
                        if (usermanager.checkGuest(indicatormanager.personId) == true)
                        {
                            usermanager.deleteFromGuest(indicatormanager.personId);
                        }
                        TempData["SuccessMessage"] = "Success!! Indicator Manager Edited";
                        return RedirectToAction("Index");
                    }
                }
                

            }
            ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", indicatormanager.personId);
            return View(indicatormanager);
        }

        //
        // GET: /CountryAdmin/Delete/5

        public ActionResult Delete(Guid id)
        {

            IndicatorManager indicatormanager = db.IndicatorManagers.Find(id);
            if (indicatormanager == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
              //  ViewBag.Id = new SelectList(db.People, "Id", "FullName", indicatormanager.Id);
                return View(indicatormanager);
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
            IndicatorManager indicatormanager = db.IndicatorManagers.Find(id);
            db.IndicatorManagers.Remove(indicatormanager);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
