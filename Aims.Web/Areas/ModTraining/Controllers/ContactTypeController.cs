using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModFundraise.Models;
using Aims.Models;
using System.Reflection;
using Aims.Areas.ModTraining.Models;
using Aims.ViewModel;

namespace Aims.Areas.ModTraining.Controllers
{ 
    public class ContactTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModFundraise/ContactType/

        public ViewResult Index()
        {
            
                return View(db.ContactTypes.OrderBy(c=>c.contactTypeName).ToList());
            
           
            
        }

        //
        // GET: /ModFundraise/ContactType/Details/5

        public ViewResult Details(Guid id)
        {
            ContactType contacttype = db.ContactTypes.Find(id);
            return View(contacttype);
        }

        //
        // GET: /ModFundraise/ContactType/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised == true)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this item";
                return View();
            }
        } 

        //
        // POST: /ModFundraise/ContactType/Create

        [HttpPost]
        public ActionResult Create(ContactType contacttype)
        {
            if (ModelState.IsValid)
            {
                string name = db.ContactTypes.Where(c => c.contactTypeName == contacttype.contactTypeName).Select(c => c.contactTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Contact Type with name [" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    contacttype.contactTypeId = Guid.NewGuid();
                    db.ContactTypes.Add(contacttype);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), contacttype.contactTypeId);
                    TempData["SuccessMessage"] = "Success!! Contact Type Added Successfully";
                    return RedirectToAction("Index");  
                }
               
            }

            return View(contacttype);
        }
        
        //
        // GET: /ModFundraise/ContactType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised == true)
            {
                ContactType contacttype = db.ContactTypes.Find(id);
                return View(contacttype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this item";
                return View();
            }
            
        }

        //
        // POST: /ModFundraise/ContactType/Edit/5

        [HttpPost]
        public ActionResult Edit(ContactType contacttype)
        {
            if (ModelState.IsValid)
            {
                string name = db.ContactTypes.Where(c => c.contactTypeName == contacttype.contactTypeName && c.contactTypeId!=contacttype.contactTypeId).Select(c => c.contactTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Contact Type with name [" + name + "] Exists";
                    return View("Edit");
                }
                else
                {
                    db.Entry(contacttype).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), contacttype.contactTypeId);
                    TempData["SuccessMessage"] = "Success!! Contact Type Updated Successfully";
                    return RedirectToAction("Index");
                }
               
            }
            return View(contacttype);
        }

        //
        // GET: /ModFundraise/ContactType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised == true)
            {
                ContactType contacttype = db.ContactTypes.Find(id);
                return View(contacttype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this item";
                return View();
            }
        }

        //
        // POST: /ModFundraise/ContactType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            ContactType contacttype = db.ContactTypes.Find(id);
            db.ContactTypes.Remove(contacttype);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), contacttype.contactTypeId);
            TempData["SuccessMessage"] = "Success!! Contact Type Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}