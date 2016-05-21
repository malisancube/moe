using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Models;
using Aims.ViewModel;
using System.Data;
using System.Data.Entity;


namespace Aims.Controllers
{
   
    public class SimulatorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /Simulator/

        public ActionResult Index()
        {
            string loginName = HttpContext.User.Identity.Name.ToString();
            Guid adminId = usermanager.getPersonIdFromUserName(loginName);
            bool authorised = usermanager.authorizeSuperAdmin(loginName);
            if (authorised == true)
            {
                var simulators = db.Simulators.Where(s => s.adminId == adminId).OrderBy(s => s.Persons.FullName).ToList();
                return View(simulators);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
            
        }

     
        //
        // GET: /Simulator/Create

        public ActionResult Create()
        {

           string loginName = HttpContext.User.Identity.Name.ToString();
            bool authorised = usermanager.authorizeSuperAdmin(loginName);
            if (authorised == true)
            {
               // ViewBag.adminId = usermanager.getPersonIdFromUserName(loginName);
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
              //  ViewBag.Id = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName");
                return View();
            }
        
        }

        //
        // POST: /Simulator/Create

        [HttpPost]
        public ActionResult Create(Simulator simulator)
        {
            if (ModelState.IsValid)
            {
                string loginName = HttpContext.User.Identity.Name.ToString();
                Guid adminId = usermanager.getPersonIdFromUserName(loginName);
                String exist = db.Simulators.Where(s => s.personId == simulator.personId && s.adminId==adminId).Select(s=>s.Persons.FullName).FirstOrDefault();
                if (!String.IsNullOrEmpty(exist))
                {
                    TempData["Failed"] = "This person[" + exist + "] already in Simulation";
                    ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName");
                    return View("Create");
                }
                else
                {
                    List<Simulator> simulatorList = db.Simulators.Where(s => s.adminId == adminId && s.status == true).ToList();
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
                
                
            }
            return View(simulator);
        }
        public ActionResult ExitSimulation(Guid id)
        {
            Simulator simulator = db.Simulators.Find(id);
            simulator.status = false;
            db.Entry(simulator).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index","Home");
        }
        public ActionResult Activate(Guid id)
        {
            string loginName = HttpContext.User.Identity.Name.ToString();
            Guid adminId = usermanager.getPersonIdFromUserName(loginName);
            List<Simulator> simulatorList = db.Simulators.Where(s => s.adminId == adminId && s.status == true).ToList();
            if (simulatorList != null)
            {
                foreach (var item in simulatorList)
                {
                    item.status = false;
                    db.Entry(item).State = EntityState.Modified;
                    db.SaveChanges();
                }
            }
            Simulator simulator = db.Simulators.Find(id);
            simulator.status = true;
            db.Entry(simulator).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
        public ActionResult DeActivate(Guid id)
        {
            Simulator simulator = db.Simulators.Find(id);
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
            string loginName = HttpContext.User.Identity.Name.ToString();
            bool authorised = usermanager.authorizeSuperAdmin(loginName);
            if (authorised == true)
            {
                Simulator simulator = db.Simulators.Find(id);
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName", simulator.personId);
                return View(simulator);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /Simulator/Edit/5

        [HttpPost]
        public ActionResult Edit(Simulator simulator)
        {
            if (ModelState.IsValid)
            {
                string loginName = HttpContext.User.Identity.Name.ToString();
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
            string loginName = HttpContext.User.Identity.Name.ToString();
            bool authorised = usermanager.authorizeSuperAdmin(loginName);
            if (authorised == true)
            {
                Simulator simulator = db.Simulators.Find(id);
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName", simulator.personId);
                return View(simulator);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /Simulator/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            Simulator simulator = db.Simulators.Find(id);
            db.Simulators.Remove(simulator);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
