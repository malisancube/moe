namespace Aims.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Models;
    using ViewModel;

    public class ManagementUnitAdminController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly UserManager usermanager = new UserManager();
        private readonly ActivityLog al = new ActivityLog();

        //
        // GET: /ManagementUnitAdmin/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                var managementunitadmins =
                    db.ManagementUnitAdmins.Include(m => m.Persons)
                        .Include(m => m.ManagingUnits)
                        .OrderBy(m => m.Persons.FullName);
                return View(managementunitadmins.ToList());
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // GET: /ManagementUnitAdmin/Details/5

        public ActionResult Details(Guid id)
        {
            var managementunitadmin = db.ManagementUnitAdmins.Find(id);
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
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName),
                    "managingUnitId", "managingUnitName");
                return View();
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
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

                var p = db.People.Find(managementunitadmin.personId).FullName;
                if (userSuperAdmin)
                {
                    usermanager.deleteFromSuperAdmin(managementunitadmin.personId);
                    managementunitadmin.managementUnitAdminId = Guid.NewGuid();
                    db.ManagementUnitAdmins.Add(managementunitadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, managementunitadmin.managementUnitAdminId);
                    if (usermanager.checkGuest(managementunitadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(managementunitadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Management Unit Admin Added. [" + p +
                                                 "] Priviledges Revoked from Super Administrator";
                    return RedirectToAction("Index");
                }
                if (countrAdmin)
                {
                    usermanager.deleteFromCountryAdmin(managementunitadmin.personId);
                    managementunitadmin.managementUnitAdminId = Guid.NewGuid();
                    db.ManagementUnitAdmins.Add(managementunitadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, managementunitadmin.managementUnitAdminId);
                    if (usermanager.checkGuest(managementunitadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(managementunitadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Management Unit Admin Added. [" + p +
                                                 "] Priviledges Revoked from Country Manager";
                    return RedirectToAction("Index");
                }
                if (indicatorManager)
                {
                    usermanager.deleteFromIndicatorManager(managementunitadmin.personId);
                    managementunitadmin.managementUnitAdminId = Guid.NewGuid();
                    db.ManagementUnitAdmins.Add(managementunitadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, managementunitadmin.managementUnitAdminId);
                    if (usermanager.checkGuest(managementunitadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(managementunitadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Management Unit Admin Added. [" + p +
                                                 "] Priviledges Revoked from Indicator Manager";
                    return RedirectToAction("Index");
                }
                if (hqAdmin)
                {
                    usermanager.deleteFromHQAdmin(managementunitadmin.personId);
                    managementunitadmin.managementUnitAdminId = Guid.NewGuid();
                    db.ManagementUnitAdmins.Add(managementunitadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, managementunitadmin.managementUnitAdminId);
                    if (usermanager.checkGuest(managementunitadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(managementunitadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Management Unit Admin Added. [" + p +
                                                 "] Priviledges Revoked from HQ Admin";
                    return RedirectToAction("Index");
                }
                if (trainingAdmin)
                {
                    usermanager.deleteFromTrainingAdmin(managementunitadmin.personId);
                    managementunitadmin.managementUnitAdminId = Guid.NewGuid();
                    db.ManagementUnitAdmins.Add(managementunitadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, managementunitadmin.managementUnitAdminId);
                    if (usermanager.checkGuest(managementunitadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(managementunitadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Management Unit Admin Added. [" + p +
                                                 "] Priviledges Revoked from Training Admin";
                    return RedirectToAction("Index");
                }

                var name =
                    db.ManagementUnitAdmins.Where(
                        t =>
                            t.personId == managementunitadmin.personId &&
                            t.managingUnitId == managementunitadmin.managingUnitId)
                        .Select(t => t.Persons.FullName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! This person [" + name +
                                              "] is already a Course Admin to this Department" +
                                              managementunitadmin.ManagingUnits.managingUnitName;
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                    ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName),
                        "managingUnitId", "managingUnitName");
                    return View("Create");
                }
                managementunitadmin.managementUnitAdminId = Guid.NewGuid();
                db.ManagementUnitAdmins.Add(managementunitadmin);
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    managementunitadmin.managementUnitAdminId);
                if (usermanager.checkGuest(managementunitadmin.personId) == true)
                {
                    usermanager.deleteFromGuest(managementunitadmin.personId);
                }
                return RedirectToAction("Index");
            }

            ViewBag.personId = new SelectList(db.People, "personId", "LastName", managementunitadmin.personId);
            return View(managementunitadmin);
        }

        //
        // GET: /ManagementUnitAdmin/Edit/5

        public ActionResult Edit(Guid id)
        {
            var managementunitadmin = db.ManagementUnitAdmins.Find(id);
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.Name);

            if (managementunitadmin == null)
            {
                return HttpNotFound();
            }
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                    managementunitadmin.personId);
                ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName),
                    "managingUnitId", "managingUnitName", managementunitadmin.managingUnitId);
                return View(managementunitadmin);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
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

                var p = db.People.Find(managementunitadmin.personId).FullName;
                if (userSuperAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Super Administrator Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        managementunitadmin.personId);
                    ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName),
                        "managingUnitId", "managingUnitName", managementunitadmin.managingUnitId);
                    return View("Edit");
                }
                if (countrAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Country Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        managementunitadmin.personId);
                    ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName),
                        "managingUnitId", "managingUnitName", managementunitadmin.managingUnitId);
                    return View("Edit");
                }
                if (indicatorManager)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is an Indicator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        managementunitadmin.personId);
                    ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName),
                        "managingUnitId", "managingUnitName", managementunitadmin.managingUnitId);
                    return View("Edit");
                }
                if (hqAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a HQ Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        managementunitadmin.personId);
                    ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName),
                        "managingUnitId", "managingUnitName", managementunitadmin.managingUnitId);
                    return View("Edit");
                }
                if (trainingAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Training Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        managementunitadmin.personId);
                    ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName),
                        "managingUnitId", "managingUnitName", managementunitadmin.managingUnitId);
                    return View("Edit");
                }

                var name =
                    db.ManagementUnitAdmins.Where(
                        m =>
                            m.personId == managementunitadmin.personId &&
                            m.managingUnitId == managementunitadmin.managingUnitId &&
                            m.managementUnitAdminId != managementunitadmin.managementUnitAdminId)
                        .Select(m => m.Persons.FullName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! This person [" + name +
                                              "] is already a Course Admin to this department" +
                                              managementunitadmin.ManagingUnits.managingUnitName;
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        managementunitadmin.personId);
                    ViewBag.managingUnitId = new SelectList(db.ManagingUnits.OrderBy(m => m.managingUnitName),
                        "managingUnitId", "managingUnitName", managementunitadmin.managingUnitId);
                    return View("Edit");
                }
                db.Entry(managementunitadmin).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    managementunitadmin.managementUnitAdminId);
                if (usermanager.checkGuest(managementunitadmin.personId) == true)
                {
                    usermanager.deleteFromGuest(managementunitadmin.personId);
                }
                return RedirectToAction("Index");
            }
            ViewBag.personId = new SelectList(db.People, "personId", "LastName", managementunitadmin.personId);
            return View(managementunitadmin);
        }

        //
        // GET: /ManagementUnitAdmin/Delete/5

        public ActionResult Delete(Guid id)
        {
            var managementunitadmin = db.ManagementUnitAdmins.Find(id);
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.Name);

            if (managementunitadmin == null)
            {
                return HttpNotFound();
            }
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People, "personId", "LastName", managementunitadmin.personId);
                return View(managementunitadmin);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // POST: /ManagementUnitAdmin/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var managementunitadmin = db.ManagementUnitAdmins.Find(id);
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