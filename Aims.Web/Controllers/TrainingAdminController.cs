namespace Aims.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Models;
    using ViewModel;

    public class TrainingAdminController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly UserManager usermanager = new UserManager();
        private readonly ActivityLog al = new ActivityLog();

        //
        // GET: /TrainingAdmin/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                var trainingadmins = db.TrainingAdmins.Include(t => t.Persons).OrderBy(t => t.Persons.FullName);
                return View(trainingadmins.ToList());
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // GET: /TrainingAdmin/Details/5

        public ActionResult Details(Guid id)
        {
            var trainingadmin = db.TrainingAdmins.Find(id);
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
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                return View();
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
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

                var p = db.People.Find(trainingadmin.personId).FullName;
                if (userSuperAdmin)
                {
                    usermanager.deleteFromSuperAdmin(trainingadmin.personId);
                    trainingadmin.trainingAdminId = Guid.NewGuid();
                    db.TrainingAdmins.Add(trainingadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, trainingadmin.trainingAdminId);
                    if (usermanager.checkGuest(trainingadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(trainingadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Training Admin Added. [" + p +
                                                 "] Priviledges Revoked from Super Administrator";
                    return RedirectToAction("Index");
                }
                if (countrAdmin)
                {
                    usermanager.deleteFromCountryAdmin(trainingadmin.personId);
                    trainingadmin.trainingAdminId = Guid.NewGuid();
                    db.TrainingAdmins.Add(trainingadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, trainingadmin.trainingAdminId);
                    if (usermanager.checkGuest(trainingadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(trainingadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Training Admin Added. [" + p +
                                                 "] Priviledges Revoked from Country Manager";
                    return RedirectToAction("Index");
                }
                if (indicatorManager)
                {
                    usermanager.deleteFromIndicatorManager(trainingadmin.personId);
                    trainingadmin.trainingAdminId = Guid.NewGuid();
                    db.TrainingAdmins.Add(trainingadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, trainingadmin.trainingAdminId);
                    if (usermanager.checkGuest(trainingadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(trainingadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Training Admin Added. [" + p +
                                                 "] Priviledges Revoked from Indicator Manager";
                    return RedirectToAction("Index");
                }
                if (hqAdmin)
                {
                    usermanager.deleteFromHQAdmin(trainingadmin.personId);
                    trainingadmin.trainingAdminId = Guid.NewGuid();
                    db.TrainingAdmins.Add(trainingadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, trainingadmin.trainingAdminId);
                    if (usermanager.checkGuest(trainingadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(trainingadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Training Admin Added. [" + p +
                                                 "] Priviledges Revoked from HQ Admin";
                    return RedirectToAction("Index");
                }
                if (managingUnitAdmin)
                {
                    usermanager.deleteFromCourseManagement(trainingadmin.personId);
                    trainingadmin.trainingAdminId = Guid.NewGuid();
                    db.TrainingAdmins.Add(trainingadmin);
                    db.SaveChanges();
                    al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name,
                        MethodBase.GetCurrentMethod().Name, trainingadmin.trainingAdminId);
                    if (usermanager.checkGuest(trainingadmin.personId) == true)
                    {
                        usermanager.deleteFromGuest(trainingadmin.personId);
                    }
                    TempData["SuccessMessage"] = "Success!! Training Admin Added. [" + p +
                                                 "] Priviledges Revoked from Management Unit Admin";
                    return RedirectToAction("Index");
                }

                var name =
                    db.TrainingAdmins.Where(t => t.personId == trainingadmin.personId)
                        .Select(t => t.Persons.FullName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! This person [" + name + "] is already a Training Admin";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                    return View("Create");
                }
                trainingadmin.trainingAdminId = Guid.NewGuid();
                db.TrainingAdmins.Add(trainingadmin);
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    trainingadmin.trainingAdminId);
                if (usermanager.checkGuest(trainingadmin.personId) == true)
                {
                    usermanager.deleteFromGuest(trainingadmin.personId);
                }
                TempData["SuccessMessage"] = "Success!! Training Admin Added";
                return RedirectToAction("Index");
            }

            ViewBag.personId = new SelectList(db.People, "personId", "LastName", trainingadmin.personId);
            return View(trainingadmin);
        }

        //
        // GET: /TrainingAdmin/Edit/5

        public ActionResult Edit(Guid id)
        {
            var trainingadmin = db.TrainingAdmins.Find(id);
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (trainingadmin == null)
            {
                return HttpNotFound();
            }
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                    trainingadmin.personId);
                return View(trainingadmin);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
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

                var p = db.People.Find(trainingadmin.personId).FullName;
                if (userSuperAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Super Administrator Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                        trainingadmin.personId);
                    return View("Edit");
                }
                if (countrAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Country Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                        trainingadmin.personId);
                    return View("Edit");
                }
                if (indicatorManager)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is an Indicator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                        trainingadmin.personId);
                    return View("Edit");
                }
                if (hqAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a HQ Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                        trainingadmin.personId);
                    return View("Edit");
                }
                if (managingUnitAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Course Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                        trainingadmin.personId);
                    return View("Edit");
                }

                var name =
                    db.TrainingAdmins.Where(
                        t => t.personId == trainingadmin.personId && t.trainingAdminId != trainingadmin.trainingAdminId)
                        .Select(t => t.Persons.FullName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! This person [" + name + "] is already a Training Admin";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                        trainingadmin.personId);
                    return View("Edit");
                }
                db.Entry(trainingadmin).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    trainingadmin.trainingAdminId);
                if (usermanager.checkGuest(trainingadmin.personId) == true)
                {
                    usermanager.deleteFromGuest(trainingadmin.personId);
                }
                TempData["SuccessMessage"] = "Success!! Training Admin Updated";
                return RedirectToAction("Index");
            }
            ViewBag.personId = new SelectList(db.People, "personId", "LastName", trainingadmin.personId);
            return View(trainingadmin);
        }

        //
        // GET: /TrainingAdmin/Delete/5

        public ActionResult Delete(Guid id)
        {
            var trainingadmin = db.TrainingAdmins.Find(id);
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (trainingadmin == null)
            {
                return HttpNotFound();
            }
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People, "personId", "LastName", trainingadmin.personId);
                return View(trainingadmin);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // POST: /TrainingAdmin/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var trainingadmin = db.TrainingAdmins.Find(id);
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