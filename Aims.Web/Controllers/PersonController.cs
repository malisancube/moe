using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Models;
//using System.DirectoryServices;
//using System.DirectoryServices.AccountManagement;
using Aims.ViewModel;
using System.Reflection;

namespace Aims.Controllers
{
    public class PersonController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Person/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                return View(db.People.OrderBy(p=>p.emailAddress).ToList());
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        }

        //
        // GET: /Person/Details/5

        public ActionResult Details(Guid id)
        {
            Person person = db.People.Find(id);
            if (person == null)
            {
                return HttpNotFound();
            }
            return View(person);
        }

        //
        // GET: /Person/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /Person/Create

        [HttpPost]
        public ActionResult Create(Person person)
        {
            if (ModelState.IsValid)
            {
                string email = db.People.Where(p => p.emailAddress == person.emailAddress).Select(p => p.emailAddress).FirstOrDefault();
                if (!String.IsNullOrEmpty(email))
                {
                    TempData["FailMessage"] = "Failed!! the email address [" + email + "] exists";
                    return View("Create");
                }
                else
                {
                    person.personId = Guid.NewGuid();
                    person.FullName = person.LastName + ", " + person.FirstMidName;
                    db.People.Add(person);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), person.personId);
                    return RedirectToAction("Index");
                }
                
            }

            return View(person);
        }

        //
        // GET: /Person/Edit/5

        public ActionResult Edit(Guid id)
        {
            Person person = db.People.Find(id);
            if (person == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                return View(person);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        }



        //
        // POST: /Person/Edit/5

        [HttpPost]
        public ActionResult Edit(Person person)
        {
            if (ModelState.IsValid)
            {
                string email = db.People.Where(p => p.emailAddress == person.emailAddress && p.personId!=person.personId).Select(p => p.emailAddress).FirstOrDefault();
                if (!String.IsNullOrEmpty(email))
                {
                    TempData["FailMessage"] = "Failed!! the email address [" + email + "] exists";
                    return View("Edit");
                }
                else
                {
                    person.FullName = person.LastName + ", " + person.FirstMidName;
                    db.Entry(person).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), person.personId);
                    return RedirectToAction("Index");
                }
                
            }
            return View(person);
        }



        public ActionResult ConfirmUser(Guid id)
        {
            Person person = db.People.Find(id);
            if (person == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                return View(person);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }



        [HttpPost]
        public ActionResult ConfirmUser(Person person,Guid officeId)
        {
            if (ModelState.IsValid)
            {
                person.FullName = person.LastName + ", " + person.FirstMidName;
                db.Entry(person).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(person);
        }
        //
        // GET: /Person/Delete/5

        public ActionResult Delete(Guid id)
        {
            Person person = db.People.Find(id);
            if (person == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeSuperAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                return View(person);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }



        public ActionResult AdUser()
        {

            
            return View();
            
        }
        //
        // POST: /Person/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            Person person = db.People.Find(id);
            db.People.Remove(person);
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