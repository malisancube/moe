namespace Aims.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Models;
    using ViewModel;

    public class ProposalManagerController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly UserManager usermanager = new UserManager();
        private readonly ActivityLog al = new ActivityLog();

        //
        // GET: /ProposalManager/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                var proposalmanagers = db.ProposalManagers.Include(p => p.Persons).OrderBy(p => p.Persons.FullName);
                return View(proposalmanagers.ToList());
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // GET: /ProposalManager/Details/5

        public ActionResult Details(Guid id)
        {
            var proposalmanager = db.ProposalManagers.Find(id);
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
                // bool projectUser = usermanager.checkProjectUser(proposalmanager.personId);
                var p = db.People.Find(proposalmanager.personId).FullName;
                if (userSuperAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Super Administrator Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                    return View("Create");
                }
                if (countrAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Country Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                    return View("Create");
                }
                if (indicatorManager)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is an Indicator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                    return View("Create");
                }
                if (hqAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a HQ Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                    return View("Create");
                }
                if (managingUnitAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Course Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                    return View("Create");
                }
                if (trainingAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Training Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                    return View("Create");
                }
                    //else if (projectUser == true)
                    //{
                    //    TempData["FailMessage"] = "Failed!! This person [" + p + "] is a Project Manager. Please revoke the priviledges first";
                    //    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                    //    return View("Create");
                    //}
                var name =
                    db.ProposalManagers.Where(pr => pr.personId == proposalmanager.personId)
                        .Select(pr => pr.Persons.FullName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! This person [" + name + "] is already a proposal manager";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "FullName");
                    return View("Create");
                }
                proposalmanager.proposalManagerId = Guid.NewGuid();
                db.ProposalManagers.Add(proposalmanager);
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    proposalmanager.proposalManagerId);
                if (usermanager.checkGuest(proposalmanager.personId) == true)
                {
                    usermanager.deleteFromGuest(proposalmanager.personId);
                }
                return RedirectToAction("Index");
            }

            ViewBag.personId = new SelectList(db.People, "personId", "LastName", proposalmanager.personId);
            return View(proposalmanager);
        }

        //
        // GET: /ProposalManager/Edit/5

        public ActionResult Edit(Guid id)
        {
            var proposalmanager = db.ProposalManagers.Find(id);
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (proposalmanager == null)
            {
                return HttpNotFound();
            }
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                    proposalmanager.personId);
                return View(proposalmanager);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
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
                //  bool projectUser = usermanager.checkProjectUser(proposalmanager.personId);
                var p = db.People.Find(proposalmanager.personId).FullName;
                if (userSuperAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Super Administrator Admin. Kindly revoke the administrative priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                        proposalmanager.personId);
                    return View("Edit");
                }
                if (countrAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Country Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                        proposalmanager.personId);
                    return View("Edit");
                }
                if (indicatorManager)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is an Indicator Manager. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                        proposalmanager.personId);
                    return View("Edit");
                }
                if (hqAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a HQ Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                        proposalmanager.personId);
                    return View("Edit");
                }
                if (managingUnitAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Course Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                        proposalmanager.personId);
                    return View("Edit");
                }
                if (trainingAdmin)
                {
                    TempData["FailMessage"] = "Failed!! This person [" + p +
                                              "] is a Training Admin. Please revoke the priviledges first";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                        proposalmanager.personId);
                    return View("Edit");
                }

                var name =
                    db.ProposalManagers.Where(
                        pr =>
                            pr.personId == proposalmanager.personId &&
                            pr.proposalManagerId != proposalmanager.proposalManagerId)
                        .Select(pr => pr.Persons.FullName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! This person [" + name + "] is already a proposal manager";
                    ViewBag.personId = new SelectList(db.People.OrderBy(pr => pr.emailAddress), "personId", "LastName",
                        proposalmanager.personId);
                    return View("Edit");
                }
                db.Entry(proposalmanager).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    proposalmanager.proposalManagerId);
                if (usermanager.checkGuest(proposalmanager.personId) == true)
                {
                    usermanager.deleteFromGuest(proposalmanager.personId);
                }
                return RedirectToAction("Index");
            }
            ViewBag.personId = new SelectList(db.People, "personId", "LastName", proposalmanager.personId);
            return View(proposalmanager);
        }

        //
        // GET: /ProposalManager/Delete/5

        public ActionResult Delete(Guid id)
        {
            var proposalmanager = db.ProposalManagers.Find(id);
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (proposalmanager == null)
            {
                return HttpNotFound();
            }
            if (authorised)
            {
                ViewBag.personId = new SelectList(db.People, "personId", "LastName", proposalmanager.personId);
                return View(proposalmanager);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // POST: /ProposalManager/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var proposalmanager = db.ProposalManagers.Find(id);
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