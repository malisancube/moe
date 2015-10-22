namespace Aims.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Models;
    using ViewModel;

    public class HQAdminController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly UserManager usermanager = new UserManager();
        private readonly ActivityLog al = new ActivityLog();
        //
        // GET: /HQAdmin/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                return View(db.HQAdmins.Include(h => h.Persons).ToList().OrderBy(h => h.Persons.FullName));
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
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
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "personId", "FullName");
                return View();
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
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
                bool indicatorManager = usermanager.checkIndicatorManager(hqadmin.personId);
                bool trainingAdmin = usermanager.checkTrainingAdmin(hqadmin.personId);
                bool managingUnitAdmin = usermanager.checkManagementUnitAdmin(hqadmin.personId);

                var p = db.People.Find(hqadmin.personId).FullName;
                if (userSuperAdmin)
                {
                    usermanager.deleteFromSuperAdmin(hqadmin.personId);
                    hqadmin.hQAdminId = Guid.NewGuid();
                    db.HQAdmins.Add(hqadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, hqadmin.hQAdminId);
                    if (usermanager.checkGuest(hqadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(hqadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! HQ Admin Added. [" + p +
                                                 "] Priviledges Revoked from Super Administrator";
                    return RedirectToAction("Index");
                }
                if (countrAdmin)
                {
                    usermanager.deleteFromCountryAdmin(hqadmin.personId);
                    hqadmin.hQAdminId = Guid.NewGuid();
                    db.HQAdmins.Add(hqadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, hqadmin.hQAdminId);
                    if (usermanager.checkGuest(hqadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(hqadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! HQ Admin Added. [" + p +
                                                 "] Priviledges Revoked from Country Manager";
                    return RedirectToAction("Index");
                }
                if (indicatorManager)
                {
                    usermanager.deleteFromIndicatorManager(hqadmin.personId);
                    hqadmin.hQAdminId = Guid.NewGuid();
                    db.HQAdmins.Add(hqadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, hqadmin.hQAdminId);
                    if (usermanager.checkGuest(hqadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(hqadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! HQ Admin Added. [" + p +
                                                 "] Priviledges Revoked from Indicator Manager";
                    return RedirectToAction("Index");
                }
                if (trainingAdmin)
                {
                    usermanager.deleteFromTrainingAdmin(hqadmin.personId);
                    hqadmin.hQAdminId = Guid.NewGuid();
                    db.HQAdmins.Add(hqadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, hqadmin.hQAdminId);
                    if (usermanager.checkGuest(hqadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(hqadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! HQ Admin Added. [" + p +
                                                 "] Priviledges Revoked from Training Admin";
                    return RedirectToAction("Index");
                }
                if (managingUnitAdmin)
                {
                    usermanager.deleteFromCourseManagement(hqadmin.personId);
                    hqadmin.hQAdminId = Guid.NewGuid();
                    db.HQAdmins.Add(hqadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, hqadmin.hQAdminId);
                    if (usermanager.checkGuest(hqadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(hqadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! HQ Admin Added. [" + p +
                                                 "] Priviledges Revoked from Management Unit Admin";
                    return RedirectToAction("Index");
                }

                var name =
                    db.HQAdmins.Where(hq => hq.personId == hqadmin.personId)
                        .Select(hq => hq.Persons.FullName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! This person[" + name + "] is already a HQ Admin";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                    return View("Create");
                }
                hqadmin.hQAdminId = Guid.NewGuid();
                db.HQAdmins.Add(hqadmin);
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    hqadmin.hQAdminId);
                if (usermanager.checkGuest(hqadmin.personId) == true)
                {
                    usermanager.deleteFromGuest(hqadmin.personId);
                }
                TempData["SuccessMessage"] = "Success!! HQ Admin Added";
                return RedirectToAction("Index");
            }
            ViewBag.personId = new SelectList(db.People, "personId", "FullName", hqadmin.personId);
            return View(hqadmin);
        }

        //
        // GET: /HQAdmin/Edit/5

        public ActionResult Edit(Guid id)
        {
            var hqadmin = db.HQAdmins.Find(id);
            if (hqadmin == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "personId", "FullName",
                    hqadmin.personId);
                return View(hqadmin);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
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

                var p = db.People.Find(hqadmin.personId).FullName;
                if (userSuperAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Super Administrator Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        hqadmin.personId);
                    return View("Edit");
                }
                if (countrAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Country Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        hqadmin.personId);
                    return View("Edit");
                }
                if (indicatorManager)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is an Indicator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        hqadmin.personId);
                    return View("Edit");
                }
                if (trainingAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Training Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        hqadmin.personId);
                    return View("Edit");
                }
                if (managingUnitAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Course Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        hqadmin.personId);
                    return View("Edit");
                }

                var name =
                    db.HQAdmins.Where(hq => hq.personId == hqadmin.personId && hq.hQAdminId != hqadmin.hQAdminId)
                        .Select(hq => hq.Persons.FullName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! This person is already a HQ Admin";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName",
                        hqadmin.personId);
                    return View("Edit");
                }
                db.Entry(hqadmin).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    hqadmin.hQAdminId);
                if (usermanager.checkGuest(hqadmin.personId) == true)
                {
                    usermanager.deleteFromGuest(hqadmin.personId);
                }
                TempData["SuccessMessage"] = "Success!! HQ Admin Edited";
                return RedirectToAction("Index");
            }
            ViewBag.personId = new SelectList(db.People, "personId", "FullName", hqadmin.personId);
            return View(hqadmin);
        }

        //
        // GET: /HQAdmin/Delete/5

        public ActionResult Delete(Guid id)
        {
            var hqadmin = db.HQAdmins.Find(id);
            if (hqadmin == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                // ViewBag.personId = new SelectList(db.People, "personId", "FullName", hqadmin.personId);
                return View(hqadmin);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // POST: /HQAdmin/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var hqadmin = db.HQAdmins.Find(id);
            db.HQAdmins.Remove(hqadmin);
            db.SaveChanges();
            al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                hqadmin.hQAdminId);
            return RedirectToAction("Index");
        }
    }
}