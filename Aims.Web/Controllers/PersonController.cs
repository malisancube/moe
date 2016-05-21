using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Models;
//using System.DirectoryServices;
//using System.DirectoryServices.AccountManagement;
using Aims.ViewModel;
using System.Reflection;

namespace Aims.Controllers
{
    public class PersonController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Person/

        public ActionResult Index(Guid officeId)
        {
            List<Person> people = db.People.ToList();
            ViewBag.officeId = officeId;
                return View(people);
           
           
           
        }

        //
        // GET: /Person/Details/5

        public ActionResult Details(Guid id, Guid officeId)
        {
            ViewBag.officeId = officeId;
            Person person = db.People.Find(id);
            if (person == null)
            {
                return HttpNotFound();
            }
            return View(person);
        }

        //
        // GET: /Person/Create

        public ActionResult Create(Guid officeId)
        {
            Person person = new Person();
            ViewBag.officeId = officeId;
            return View(person);
           
        }

        //
        // POST: /Person/Create

        [HttpPost]
        public ActionResult Create(Person person, Guid officeId)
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
                    person.Id = Guid.NewGuid();
                    person.FullName = person.LastName + ", " + person.FirstMidName;
                    db.People.Add(person);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), person.Id);
                    return RedirectToAction("Index", new { officeId=officeId});
                }
                
            }

            return View(person);
        }

        //
        // GET: /Person/Edit/5

        public ActionResult Edit(Guid id, Guid officeId)
        {
            ViewBag.officeId = officeId;
            Person person = db.People.Find(id);
            if (person == null)
            {
                return HttpNotFound();
            }
                return View(person);
           
           
        }



        //
        // POST: /Person/Edit/5

        [HttpPost]
        public ActionResult Edit(Person person, Guid officeId)
        {
            if (ModelState.IsValid)
            {
                string email = db.People.Where(p => p.emailAddress == person.emailAddress && p.Id!=person.Id).Select(p => p.emailAddress).FirstOrDefault();
                if (!String.IsNullOrEmpty(email))
                {
                    TempData["FailMessage"] = "Failed!! the email address [" + email + "] exists";
                    return View("Edit",new {officeId=officeId });
                }
                else
                {
                    person.FullName = person.LastName + ", " + person.FirstMidName;
                    db.Entry(person).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), person.Id);
                    return RedirectToAction("Index", new { officeId=officeId});
                }
                
            }
            return View(person);
        }



        public ActionResult ConfirmUser(Guid id, Guid officeId)
        {
            ViewBag.officeId = officeId;
            Person person = db.People.Find(id);
            if (person == null)
            {
                return HttpNotFound();
            }
                return View(person);
           
        }



        [HttpPost]
        public ActionResult ConfirmUser(Person person,Guid officeId)
        {
            if (ModelState.IsValid)
            {
                person.FullName = person.LastName + ", " + person.FirstMidName;
                db.Entry(person).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index", new { officeId = officeId });
            }
            return View(person);
        }
        //
        // GET: /Person/Delete/5

        public ActionResult Delete(Guid id, Guid officeId)
        {
            ViewBag.officeId = officeId;
            Person person = db.People.Find(id);
            if (person == null)
            {
                return HttpNotFound();
            }
                return View(person);
        
        }



        public ActionResult AdUser(Guid officeId)
        {
            ViewBag.officeId = officeId;


            return View();
            
        }
        //
        // POST: /Person/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id, Guid officeId)
        {
            Person person = db.People.Find(id);
            db.People.Remove(person);
            db.SaveChanges();
            return RedirectToAction("Index", new {officeId=officeId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }



    }
}