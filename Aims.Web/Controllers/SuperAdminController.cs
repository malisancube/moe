namespace Aims.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Models;
    using ViewModel;

    public class SuperAdminController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly UserManager usermanager = new UserManager();
        private readonly ActivityLog al = new ActivityLog();

        //
        // GET: /SuperAdmin/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                var superadmins = db.SuperAdmins.Include(s => s.Persons).OrderBy(p => p.Persons.FullName);
                return View(superadmins.ToList());
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // GET: /SuperAdmin/Details/5

        public ActionResult Details(Guid id)
        {
            var superadmin = db.SuperAdmins.Find(id);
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
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                return View();
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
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

                var p = db.People.Find(superadmin.personId).FullName;
                if (countrAdmin)
                {
                    usermanager.deleteFromCountryAdmin(superadmin.personId);
                    superadmin.superAdminId = Guid.NewGuid();
                    db.SuperAdmins.Add(superadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, superadmin.superAdminId);
                    if (usermanager.checkGuest(superadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(superadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Super Administrator Added. [" + p +
                                                 "] Priviledges Revoked from Country Manager";
                    return RedirectToAction("Index");
                }
                if (hqAdmin)
                {
                    usermanager.deleteFromHQAdmin(superadmin.personId);
                    superadmin.superAdminId = Guid.NewGuid();
                    db.SuperAdmins.Add(superadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, superadmin.superAdminId);
                    if (usermanager.checkGuest(superadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(superadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Super Administrator Added. [" + p +
                                                 "] Priviledges Revoked from HQ Admin";
                    return RedirectToAction("Index");
                }
                if (indicatorManager)
                {
                    usermanager.deleteFromHQAdmin(superadmin.personId);
                    superadmin.superAdminId = Guid.NewGuid();
                    db.SuperAdmins.Add(superadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, superadmin.superAdminId);
                    if (usermanager.checkGuest(superadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(superadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Super Administrator Added. [" + p +
                                                 "] Priviledges Revoked from HQ Admin";
                    return RedirectToAction("Index");
                }
                if (trainingAdmin)
                {
                    usermanager.deleteFromTrainingAdmin(superadmin.personId);
                    superadmin.superAdminId = Guid.NewGuid();
                    db.SuperAdmins.Add(superadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, superadmin.superAdminId);
                    if (usermanager.checkGuest(superadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(superadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Super Administrator Added. [" + p +
                                                 "] Priviledges Revoked from Training Admin";
                    return RedirectToAction("Index");
                }
                if (managingUnitAdmin)
                {
                    usermanager.deleteFromCourseManagement(superadmin.personId);
                    superadmin.superAdminId = Guid.NewGuid();
                    db.SuperAdmins.Add(superadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, superadmin.superAdminId);
                    if (usermanager.checkGuest(superadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(superadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Super Administrator Added. [" + p +
                                                 "] Priviledges Revoked from Management Unit Admin";
                    return RedirectToAction("Index");
                }

                var name =
                    db.SuperAdmins.Where(s => s.personId == superadmin.personId)
                        .Select(hq => hq.Persons.FullName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! This person [" + name + "] is already a Super Admin";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                    return View("Create");
                }
                superadmin.superAdminId = Guid.NewGuid();
                db.SuperAdmins.Add(superadmin);
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    superadmin.superAdminId);
                if (usermanager.checkGuest(superadmin.personId) == true)
                {
                    usermanager.deleteFromGuest(superadmin.personId);
                }
                return RedirectToAction("Index");
            }

            ViewBag.personId = new SelectList(db.People, "personId", "LastName", superadmin.personId);
            return View(superadmin);
        }

        //
        // GET: /SuperAdmin/Edit/5

        public ActionResult Edit(Guid id)
        {
            var superadmin = db.SuperAdmins.Find(id);
            if (superadmin == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                    superadmin.personId);
                return View(superadmin);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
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

                var p = db.People.Find(superadmin.personId).FullName;
                if (countrAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Country Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        superadmin.personId);
                    return View("Edit");
                }
                if (hqAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a HQ Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        superadmin.personId);
                    return View("Edit");
                }
                if (indicatorManager)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is an Indcator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        superadmin.personId);
                    return View("Edit");
                }
                if (trainingAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Training Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        superadmin.personId);
                    return View("Edit");
                }
                if (managingUnitAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Course Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        superadmin.personId);
                    return View("Edit");
                }

                var name =
                    db.SuperAdmins.Where(
                        s => s.personId == superadmin.personId && s.superAdminId != superadmin.superAdminId)
                        .Select(hq => hq.Persons.FullName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! This person [" + name + "] is already a Super Admin";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        superadmin.personId);
                    return View("Edit");
                }
                db.Entry(superadmin).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    superadmin.superAdminId);
                if (usermanager.checkGuest(superadmin.personId) == true)
                {
                    usermanager.deleteFromGuest(superadmin.personId);
                }
                return RedirectToAction("Index");
            }
            ViewBag.personId = new SelectList(db.People, "personId", "LastName", superadmin.personId);
            return View(superadmin);
        }

        //
        // GET: /SuperAdmin/Delete/5

        public ActionResult Delete(Guid id)
        {
            var superadmin = db.SuperAdmins.Find(id);
            if (superadmin == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                return View(superadmin);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // POST: /SuperAdmin/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var superadmin = db.SuperAdmins.Find(id);
            db.SuperAdmins.Remove(superadmin);
            db.SaveChanges();
            al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                superadmin.superAdminId);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}