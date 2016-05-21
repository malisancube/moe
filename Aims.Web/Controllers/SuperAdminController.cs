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
    using System.Threading.Tasks;
    using Core;

    public class SuperAdminController : AimsController
    {
        private readonly IEntityRepository<SuperAdmin> _superadminRepository;
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();


        public SuperAdminController(IEntityRepository<SuperAdmin> superadminRepository )
        {
            _superadminRepository = superadminRepository;
        }


        //
        // GET: /SuperAdmin/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                var superadmins = db.SuperAdmins.Include(s => s.Persons).OrderBy(p=>p.Persons.FullName);
                return View(superadmins.ToList());
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // GET: /SuperAdmin/Details/5

        public ActionResult Details(Guid id)
        {
            var superadmin = _superadminRepository.GetById(id);
            if (superadmin == null)
            {
                return HttpNotFound();
            }
            return View(superadmin);
        }

        //
        // GET: /SuperAdmin/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name.ToString());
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
        // POST: /SuperAdmin/Create

        [HttpPost]
        public ActionResult Create(SuperAdmin superadmin)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(superadmin.personId);
                bool countrAdmin = usermanager.checkCountryAdmin(superadmin.personId);
                bool hqAdmin = usermanager.checkHQAdmin(superadmin.personId);
                bool indicatorManager = usermanager.checkIndicatorManager(superadmin.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(superadmin.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(superadmin.personId);

                string p = db.People.Find(superadmin.personId).FullName;
                if (countrAdmin == true)
                {
                    usermanager.deleteFromCountryAdmin(superadmin.personId);
                    superadmin.Id = Guid.NewGuid();
                    db.SuperAdmins.Add(superadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), superadmin.Id);
                    if (usermanager.checkGuest(superadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(superadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Super Administrator Added. [" + p + "] Priviledges Revoked from Country Manager";
                    return RedirectToAction("Index");
                }
                else
                if (hqAdmin == true)
                {
                    usermanager.deleteFromHQAdmin(superadmin.personId);
                    superadmin.Id = Guid.NewGuid();
                    db.SuperAdmins.Add(superadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), superadmin.Id);
                    if (usermanager.checkGuest(superadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(superadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Super Administrator Added. [" + p + "] Priviledges Revoked from HQ Admin";
                    return RedirectToAction("Index");
                }
                else if (indicatorManager == true)
                {
                    usermanager.deleteFromHQAdmin(superadmin.personId);
                    superadmin.Id = Guid.NewGuid();
                    db.SuperAdmins.Add(superadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), superadmin.Id);
                    if (usermanager.checkGuest(superadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(superadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Super Administrator Added. [" + p + "] Priviledges Revoked from HQ Admin";
                    return RedirectToAction("Index");
                }
                else if (trainingAdmin == true)
                {
                    usermanager.deleteFromTrainingAdmin(superadmin.personId);
                    superadmin.Id = Guid.NewGuid();
                    db.SuperAdmins.Add(superadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), superadmin.Id);
                    if (usermanager.checkGuest(superadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(superadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Super Administrator Added. [" + p + "] Priviledges Revoked from Training Admin";
                    return RedirectToAction("Index");
                }
                else if (managingUnitAdmin == true)
                {
                    usermanager.deleteFromCourseManagement(superadmin.personId);
                    superadmin.Id = Guid.NewGuid();
                    db.SuperAdmins.Add(superadmin);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), superadmin.Id);
                    if (usermanager.checkGuest(superadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(superadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Super Administrator Added. [" + p + "] Priviledges Revoked from Management Unit Admin";
                    return RedirectToAction("Index");
                }

                else
                {
                    string name = db.SuperAdmins.Where(s => s.personId == superadmin.personId).Select(hq => hq.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person ["+name+"] is already a Super Admin";
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName");
                        return View("Create");
                    }
                    else
                    {
                        superadmin.Id = Guid.NewGuid();
                        db.SuperAdmins.Add(superadmin);
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), superadmin.Id);
                        if (usermanager.checkGuest(superadmin.personId) == true)
                        {
                            usermanager.deleteFromGuest(superadmin.personId);
                        }
                        return RedirectToAction("Index");
                    }
                    
                }
               
            }

            ViewBag.personId = new SelectList(db.People, "Id", "LastName", superadmin.personId);
            return View(superadmin);
        }

        //
        // GET: /SuperAdmin/Edit/5

        public ActionResult Edit(Guid id)
        {
            var superAdmin = _superadminRepository.GetById(id);
            if (superAdmin == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", superAdmin.personId);
                return View(superAdmin);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /SuperAdmin/Edit/5

        [HttpPost]
        public ActionResult Edit(SuperAdmin superadmin)
        {
            if (ModelState.IsValid)
            {
                bool userSuperAdmin = usermanager.checkSuperAdmin(superadmin.personId);
                bool countrAdmin = usermanager.checkCountryAdmin(superadmin.personId);
                bool hqAdmin = usermanager.checkHQAdmin(superadmin.personId);
                bool indicatorManager = usermanager.checkIndicatorManager(superadmin.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(superadmin.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(superadmin.personId);

                string p = db.People.Find(superadmin.personId).FullName;
                if (countrAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Country Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", superadmin.personId);
                    return View("Edit");
                }else
                if (hqAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a HQ Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", superadmin.personId);
                    return View("Edit");
                }
                else if (indicatorManager == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is an Indcator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", superadmin.personId);
                    return View("Edit");
                }
                else if (trainingAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Training Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", superadmin.personId);
                    return View("Edit");
                }
                else if (managingUnitAdmin == true)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Course Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", superadmin.personId);
                    return View("Edit");
                }

                else
                {
                    string name = db.SuperAdmins.Where(s => s.personId == superadmin.personId && s.Id!=superadmin.Id).Select(hq => hq.Persons.FullName).FirstOrDefault();
                    if (!String.IsNullOrEmpty(name))
                    {
                        TempData["FailMessage"] = "Failed!! This person [" + name + "] is already a Super Admin";
                        ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "Id", "FullName", superadmin.personId);
                        return View("Edit");
                    }
                    else
                    {
                        db.Entry(superadmin).State = EntityState.Modified;
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), superadmin.Id);
                        if (usermanager.checkGuest(superadmin.personId) == true)
                        {
                            usermanager.deleteFromGuest(superadmin.personId);
                        }
                        return RedirectToAction("Index");
                    }
                    
                }
                
            }
            ViewBag.personId = new SelectList(db.People, "Id", "LastName", superadmin.personId);
            return View(superadmin);
        }

        //
        // GET: /SuperAdmin/Delete/5

        public ActionResult Delete(Guid id)
        {
            var superAdmin = _superadminRepository.GetById(id);
            if (superAdmin == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
               
                return View(superAdmin);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /SuperAdmin/Delete/5

        [HttpPost, ActionName("Delete")]
        public async Task<ActionResult> DeleteConfirmed(Guid id)
        {
            var superAdmin = _superadminRepository.GetById(id);
            _superadminRepository.Delete(superAdmin);
            await _superadminRepository.SaveAsync();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), superAdmin.Id);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}