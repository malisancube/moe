namespace Aims.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Models;
    using ViewModel;

    public class CountryAdminController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly UserManager usermanager = new UserManager();
        private readonly ActivityLog al = new ActivityLog();
        //
        // GET: /CountryAdmin/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                var countryadmins =
                    db.CountryAdmins.Include(c => c.Persons)
                        .Include(c => c.AmrefOffices)
                        .OrderBy(c => c.Persons.FullName);
                return View(countryadmins.ToList());
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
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
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "personId", "FullName");
                ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName), "amrefOfficeId",
                    "amrefOfficeName");
                return View();
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            // ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices, "amrefOfficeId", "amrefOfficeName");
            return View();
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
                //   bool countrAdmin = usermanager.checkCountryAdmin(countryadmin.personId);
                bool indicatorManager = usermanager.checkIndicatorManager(countryadmin.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(countryadmin.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(countryadmin.personId);

                var p = db.People.Find(countryadmin.personId).FullName;
                if (userSuperAdmin)
                {
                    usermanager.deleteFromSuperAdmin(countryadmin.personId);
                    countryadmin.countryAdminId = Guid.NewGuid();
                    db.CountryAdmins.Add(countryadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, countryadmin.countryAdminId);
                    if (usermanager.checkGuest(countryadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(countryadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Country Admin Added. [" + p +
                                                 "] Priviledges Revoked from Super Administrator";
                    return RedirectToAction("Index");
                }
                if (hqAdmin)
                {
                    usermanager.deleteFromHQAdmin(countryadmin.personId);
                    countryadmin.countryAdminId = Guid.NewGuid();
                    db.CountryAdmins.Add(countryadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, countryadmin.countryAdminId);
                    if (usermanager.checkGuest(countryadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(countryadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Country Admin Added. [" + p +
                                                 "] Priviledges Revoked from HQ Administrator";
                    return RedirectToAction("Index");
                }
                if (indicatorManager)
                {
                    usermanager.deleteFromIndicatorManager(countryadmin.personId);
                    countryadmin.countryAdminId = Guid.NewGuid();
                    db.CountryAdmins.Add(countryadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, countryadmin.countryAdminId);
                    if (usermanager.checkGuest(countryadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(countryadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Country Admin Added. [" + p +
                                                 "] Priviledges Revoked from Indicator Manager";
                    return RedirectToAction("Index");
                }
                if (trainingAdmin)
                {
                    usermanager.deleteFromTrainingAdmin(countryadmin.personId);
                    countryadmin.countryAdminId = Guid.NewGuid();
                    db.CountryAdmins.Add(countryadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, countryadmin.countryAdminId);
                    if (usermanager.checkGuest(countryadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(countryadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Country Admin Added. [" + p +
                                                 "] Priviledges Revoked from Training Admin";
                    return RedirectToAction("Index");
                }
                if (managingUnitAdmin)
                {
                    usermanager.deleteFromCourseManagement(countryadmin.personId);
                    countryadmin.countryAdminId = Guid.NewGuid();
                    db.CountryAdmins.Add(countryadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, countryadmin.countryAdminId);
                    if (usermanager.checkGuest(countryadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(countryadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Country Admin Added. [" + p +
                                                 "] Priviledges Revoked from Management Unit Admin";
                    return RedirectToAction("Index");
                }

                var name =
                    db.CountryAdmins.Where(c => c.personId == countryadmin.personId)
                        .Select(c => c.Persons.FullName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! This person[" + name + "] is already a Country Admin";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                    ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName),
                        "amrefOfficeId", "amrefOfficeName");
                    return View("Create");
                }
                countryadmin.countryAdminId = Guid.NewGuid();
                db.CountryAdmins.Add(countryadmin);
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    countryadmin.countryAdminId);
                if (usermanager.checkGuest(countryadmin.personId) == true)
                {
                    usermanager.deleteFromGuest(countryadmin.personId);
                }
                TempData["SuccessMessage"] = "Success!! Country Admin Added";
                return RedirectToAction("Index");
            }
            ViewBag.personId = new SelectList(db.People, "personId", "FullName", countryadmin.personId);
            return View(countryadmin);
        }

        //
        // GET: /CountryAdmin/Edit/5

        public ActionResult Edit(Guid id)
        {
            var countryadmin = db.CountryAdmins.Find(id);
            if (countryadmin == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                    countryadmin.personId);
                ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName), "amrefOfficeId",
                    "amrefOfficeName", countryadmin.amrefOfficeId);
                return View(countryadmin);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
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
                //   bool countrAdmin = usermanager.checkCountryAdmin(countryadmin.personId);
                bool indicatorManager = usermanager.checkIndicatorManager(countryadmin.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(countryadmin.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(countryadmin.personId);

                var p = db.People.Find(countryadmin.personId).FullName;
                if (userSuperAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Super Administrator Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        countryadmin.personId);
                    ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName),
                        "amrefOfficeId", "amrefOfficeName", countryadmin.amrefOfficeId);
                    return View("Edit");
                }
                if (hqAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a HQ Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        countryadmin.personId);
                    ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName),
                        "amrefOfficeId", "amrefOfficeName", countryadmin.amrefOfficeId);
                    return View("Edit");
                }
                if (indicatorManager)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is an Indicator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        countryadmin.personId);
                    ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName),
                        "amrefOfficeId", "amrefOfficeName", countryadmin.amrefOfficeId);
                    return View("Edit");
                }
                if (trainingAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Training Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        countryadmin.personId);
                    ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName),
                        "amrefOfficeId", "amrefOfficeName", countryadmin.amrefOfficeId);
                    return View("Edit");
                }
                if (managingUnitAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Course Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People, "personId", "FullName", countryadmin.personId);
                    ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices, "amrefOfficeId", "amrefOfficeName",
                        countryadmin.amrefOfficeId);
                    return View("Edit");
                }

                var name =
                    db.CountryAdmins.Where(
                        hq => hq.personId == countryadmin.personId && hq.countryAdminId != countryadmin.countryAdminId)
                        .Select(hq => hq.Persons.FullName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! This person is already a Country Admin";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        countryadmin.personId);
                    ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.OrderBy(a => a.amrefOfficeName),
                        "amrefOfficeId", "amrefOfficeName", countryadmin.amrefOfficeId);
                    return View("Edit");
                }
                db.Entry(countryadmin).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    countryadmin.countryAdminId);
                if (usermanager.checkGuest(countryadmin.personId) == true)
                {
                    usermanager.deleteFromGuest(countryadmin.personId);
                }
                TempData["SuccessMessage"] = "Success!! Country Admin Updated";
                return RedirectToAction("Index");
            }
            ViewBag.personId = new SelectList(db.People, "personId", "FullName", countryadmin.personId);
            return View(countryadmin);
        }

        //
        // GET: /CountryAdmin/Delete/5

        public ActionResult Delete(Guid id)
        {
            var countryadmin = db.CountryAdmins.Find(id);
            if (countryadmin == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                return View(countryadmin);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // POST: /CountryAdmin/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var countryadmin = db.CountryAdmins.Find(id);
            db.CountryAdmins.Remove(countryadmin);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}