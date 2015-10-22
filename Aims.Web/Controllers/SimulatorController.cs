namespace Aims.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Models;
    using ViewModel;

    public class SimulatorController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private readonly UserManager usermanager = new UserManager();
        //
        // GET: /Simulator/

        public ActionResult Index()
        {
            var loginName = HttpContext.User.Identity.Name;
            Guid adminId = usermanager.getPersonIdFromUserName(loginName);
            bool authorised = usermanager.authorizeSuperAdmin(loginName);
            if (authorised)
            {
                var simulators =
                    db.Simulators.Where(s => s.adminId == adminId).OrderBy(s => s.Persons.FullName).ToList();
                return View(simulators);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }


        //
        // GET: /Simulator/Create

        public ActionResult Create()
        {
            var loginName = HttpContext.User.Identity.Name;
            bool authorised = usermanager.authorizeSuperAdmin(loginName);
            if (authorised)
            {
                // ViewBag.adminId = usermanager.getPersonIdFromUserName(loginName);
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "personId", "FullName");
                return View();
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            //  ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "personId", "FullName");
            return View();
        }

        //
        // POST: /Simulator/Create

        [HttpPost]
        public ActionResult Create(Simulator simulator)
        {
            if (ModelState.IsValid)
            {
                var loginName = HttpContext.User.Identity.Name;
                Guid adminId = usermanager.getPersonIdFromUserName(loginName);
                var exist =
                    db.Simulators.Where(s => s.personId == simulator.personId && s.adminId == adminId)
                        .Select(s => s.Persons.FullName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(exist))
                {
                    TempData["Failed"] = "This person[" + exist + "] already in Simulation";
                    ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "personId", "FullName");
                    return View("Create");
                }
                var simulatorList = db.Simulators.Where(s => s.adminId == adminId && s.status).ToList();
                if (simulatorList != null)
                {
                    foreach (var item in simulatorList)
                    {
                        item.status = false;
                        db.Entry(item).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                }

                simulator.simulatorId = Guid.NewGuid();
                simulator.adminId = adminId;
                simulator.status = true;
                db.Simulators.Add(simulator);
                db.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            return View(simulator);
        }

        public ActionResult ExitSimulation(Guid id)
        {
            var simulator = db.Simulators.Find(id);
            simulator.status = false;
            db.Entry(simulator).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Activate(Guid id)
        {
            var loginName = HttpContext.User.Identity.Name;
            Guid adminId = usermanager.getPersonIdFromUserName(loginName);
            var simulatorList = db.Simulators.Where(s => s.adminId == adminId && s.status).ToList();
            if (simulatorList != null)
            {
                foreach (var item in simulatorList)
                {
                    item.status = false;
                    db.Entry(item).State = EntityState.Modified;
                    db.SaveChanges();
                }
            }
            var simulator = db.Simulators.Find(id);
            simulator.status = true;
            db.Entry(simulator).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index", "Home");
        }

        public ActionResult DeActivate(Guid id)
        {
            var simulator = db.Simulators.Find(id);
            simulator.status = false;
            db.Entry(simulator).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // public ActionResult Activate
        //
        // GET: /Simulator/Edit/5

        public ActionResult Edit(Guid id)
        {
            var loginName = HttpContext.User.Identity.Name;
            bool authorised = usermanager.authorizeSuperAdmin(loginName);
            if (authorised)
            {
                var simulator = db.Simulators.Find(id);
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "personId", "FullName",
                    simulator.personId);
                return View(simulator);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // POST: /Simulator/Edit/5

        [HttpPost]
        public ActionResult Edit(Simulator simulator)
        {
            if (ModelState.IsValid)
            {
                var loginName = HttpContext.User.Identity.Name;
                simulator.adminId = usermanager.getPersonIdFromUserName(loginName);
                db.Entry(simulator).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(simulator);
        }

        //
        // GET: /Simulator/Delete/5

        public ActionResult Delete(Guid id)
        {
            var loginName = HttpContext.User.Identity.Name;
            bool authorised = usermanager.authorizeSuperAdmin(loginName);
            if (authorised)
            {
                var simulator = db.Simulators.Find(id);
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "personId", "FullName",
                    simulator.personId);
                return View(simulator);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // POST: /Simulator/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var simulator = db.Simulators.Find(id);
            db.Simulators.Remove(simulator);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}