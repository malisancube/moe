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
    public class ProposalManagerController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ProposalManager/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                var proposalmanagers = db.ProposalManagers.Include(p => p.Persons).OrderBy(p=>p.Persons.FullName);
                return View(proposalmanagers.ToList());
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        }

        //
        // GET: /ProposalManager/Details/5

        public ActionResult Details(Guid id)
        {
            ProposalManager proposalmanager = db.ProposalManagers.Find(id);
            if (proposalmanager == null)
            {
                return HttpNotFound();
            }
            return View(proposalmanager);
        }

        //
        // GET: /ProposalManager/Create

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
        // POST: /ProposalManager/Create

        [HttpPost]
        public ActionResult Create(ProposalManager proposalmanager)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(proposalmanager.personId);
                bool countrAdmin = usermanager.checkCountryAdmin(proposalmanager.personId);
                bool indicatorManager = usermanager.checkIndicatorManager(proposalmanager.personId);
                bool hqAdmin = usermanager.checkHQAdmin(proposalmanager.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(proposalmanager.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(proposalmanager.personId);
               // bool projectUser = usermanager.checkProjectUser(proposalmanager.Id);
                string p = db.People.Find(proposalmanager.personId).FullName;
                if (userSuperAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Super Administrator Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                    return View("Create");
                }
                else if (countrAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Country Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                    return View("Create");
                }
                else if (indicatorManager == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is an Indicator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                    return View("Create");
                }
                else if (hqAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a HQ Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                    return View("Create");
                }
                else if (managingUnitAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Course Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                    return View("Create");
                }
                else if (trainingAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Training Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                    return View("Create");
                }
                //else if (projectUser == true)
                //{
                //    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Project Manager. Please revoke the priviledges first";
                //    ViewBag.Id = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                //    return View("Create");
                //}
                else
                {
                    string name = db.ProposalManagers.Where(pr => pr.personId == proposalmanager.personId).Select(pr => pr.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person [" + name + "] is already a proposal manager";
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                        return View("Create");
                    }
                    else
                    {
                        proposalmanager.proposalManagerId = Guid.NewGuid();
                        db.ProposalManagers.Add(proposalmanager);
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalmanager.proposalManagerId);
                        if (usermanager.checkGuest(proposalmanager.personId) == true)
                        {
                            usermanager.deleteFromGuest(proposalmanager.personId);
                        }
                        return RedirectToAction("Index");
                    }
                }
                
            }

            ViewBag.personId = new SelectList(db.People, "Id", "LastName", proposalmanager.personId);
            return View(proposalmanager);
        }

        //
        // GET: /ProposalManager/Edit/5

        public ActionResult Edit(Guid id)
        {
            ProposalManager proposalmanager = db.ProposalManagers.Find(id);
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (proposalmanager == null)
            {
                return HttpNotFound();
            }
            if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", proposalmanager.personId);
                return View(proposalmanager);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
            
        }

        //
        // POST: /ProposalManager/Edit/5

        [HttpPost]
        public ActionResult Edit(ProposalManager proposalmanager)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(proposalmanager.personId);
                bool countrAdmin = usermanager.checkCountryAdmin(proposalmanager.personId);
                bool indicatorManager = usermanager.checkIndicatorManager(proposalmanager.personId);
                bool hqAdmin = usermanager.checkHQAdmin(proposalmanager.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(proposalmanager.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(proposalmanager.personId);
              //  bool projectUser = usermanager.checkProjectUser(proposalmanager.Id);
                string p = db.People.Find(proposalmanager.personId).FullName;
                if (userSuperAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Super Administrator Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", proposalmanager.personId);
                    return View("Edit");
                }
                else if (countrAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Country Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", proposalmanager.personId);
                    return View("Edit");
                }
                else if (indicatorManager == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is an Indicator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", proposalmanager.personId);
                    return View("Edit");
                }
                else if (hqAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a HQ Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", proposalmanager.personId);
                    return View("Edit");
                }
                else if (managingUnitAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Course Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", proposalmanager.personId);
                    return View("Edit");
                }
                else if (trainingAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Training Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", proposalmanager.personId);
                    return View("Edit");
                }
                
                else
                {
                    string name = db.ProposalManagers.Where(pr => pr.personId == proposalmanager.personId && pr.proposalManagerId!=proposalmanager.proposalManagerId).Select(pr => pr.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person [" + name + "] is already a proposal manager";
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "LastName", proposalmanager.personId);
                        return View("Edit");
                    }
                    else
                    {
                        db.Entry(proposalmanager).State = EntityState.Modified;
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalmanager.proposalManagerId);
                        if (usermanager.checkGuest(proposalmanager.personId) == true)
                        {
                            usermanager.deleteFromGuest(proposalmanager.personId);
                        }
                        return RedirectToAction("Index");
                    }
                }
                
            }
            ViewBag.personId = new SelectList(db.People, "Id", "LastName", proposalmanager.personId);
            return View(proposalmanager);
        }

        //
        // GET: /ProposalManager/Delete/5

        public ActionResult Delete(Guid id)
        {
            ProposalManager proposalmanager = db.ProposalManagers.Find(id);
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (proposalmanager == null)
            {
                return HttpNotFound();
            }
            if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People, "Id", "LastName", proposalmanager.personId);
                return View(proposalmanager);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ProposalManager/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            ProposalManager proposalmanager = db.ProposalManagers.Find(id);
            db.ProposalManagers.Remove(proposalmanager);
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