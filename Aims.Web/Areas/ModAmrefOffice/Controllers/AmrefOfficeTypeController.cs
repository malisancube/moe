using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModAmrefOffice.Models;
using Aims.Models;
using System.Reflection;
using Aims.ViewModel;
using Aims.Web.Controllers;

namespace Aims.Areas.ModAmrefOffice.Controllers
{ 
    public class AmrefOfficeTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();

        //
        // GET: /ModAmrefOffice/AmrefOfficeType/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(db.AmrefOfficeTypes.ToList().OrderBy(a=>a.AmrefOfficeTypeName));
        }

        //
        // GET: /ModAmrefOffice/AmrefOfficeType/Details/5

        public ViewResult Details(Guid id)
        {
            AmrefOfficeType amrefofficetype = db.AmrefOfficeTypes.Find(id);
            return View(amrefofficetype);
        }

        //
        // GET: /ModAmrefOffice/AmrefOfficeType/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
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
        // POST: /ModAmrefOffice/AmrefOfficeType/Create

        [HttpPost]
        public ActionResult Create(AmrefOfficeType amrefofficetype)
        {
            if (ModelState.IsValid)
            {
                string officeTypeName = db.AmrefOfficeTypes.Where(a => a.AmrefOfficeTypeName == amrefofficetype.AmrefOfficeTypeName).Select(a => a.AmrefOfficeTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(officeTypeName))
                {
                    TempData["FailMessage"] = "Failed!! Amref Office Type with Name [" + officeTypeName + "] Exists.";
                    return View("Create");
                }
                else
                {
                    amrefofficetype.Id = Guid.NewGuid();
                    db.AmrefOfficeTypes.Add(amrefofficetype);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), amrefofficetype.Id);
                    TempData["SuccessMessage"] = "Success!! Amref Office Type Added Successfully";
                    return RedirectToAction("Index");  
                }
               
            }

            return View(amrefofficetype);
        }
        public ActionResult Deactivate(Guid amrefOfficeTypeId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                AmrefOfficeType amrefofficetype = db.AmrefOfficeTypes.Find(amrefOfficeTypeId);
                amrefofficetype.officeTypeStatus = false;
                db.Entry(amrefofficetype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to access this module";
                return View("Index");
            }
            
        }
        public ActionResult Activate(Guid amrefOfficeTypeId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                AmrefOfficeType amrefofficetype = db.AmrefOfficeTypes.Find(amrefOfficeTypeId);
                amrefofficetype.officeTypeStatus = true;
                db.Entry(amrefofficetype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to access this module";
                return View("Index");
            }
           
        }
        //
        // GET: /ModAmrefOffice/AmrefOfficeType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                AmrefOfficeType amrefofficetype = db.AmrefOfficeTypes.Find(id);
                return View(amrefofficetype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /ModAmrefOffice/AmrefOfficeType/Edit/5

        [HttpPost]
        public ActionResult Edit(AmrefOfficeType amrefofficetype)
        {
            if (ModelState.IsValid)
            {
                string officeTypeName = db.AmrefOfficeTypes.Where(a => a.AmrefOfficeTypeName == amrefofficetype.AmrefOfficeTypeName && a.Id!=amrefofficetype.Id).Select(a => a.AmrefOfficeTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(officeTypeName))
                {
                    TempData["FailMessage"] = "Failed!! Amref Office Type with Name [" + officeTypeName + "] Exists.";
                    return View("Edit");
                }
                else
                {
                    db.Entry(amrefofficetype).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), amrefofficetype.Id);
                    TempData["SuccessMessage"] = "Success!! Amref Office Type Updated Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            return View(amrefofficetype);
        }

        //
        // GET: /ModAmrefOffice/AmrefOfficeType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                AmrefOfficeType amrefofficetype = db.AmrefOfficeTypes.Find(id);
                return View(amrefofficetype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ModAmrefOffice/AmrefOfficeType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            try
            {
                AmrefOfficeType amrefofficetype = db.AmrefOfficeTypes.Find(id);
                db.AmrefOfficeTypes.Remove(amrefofficetype);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), amrefofficetype.Id);
               // TempData["SuccessMessage"] = "Success!! Amref Office Type Deleted Successfully";
                return Content(Boolean.TrueString);
            }
            catch
            {
                return Content(Boolean.FalseString);
            }
           
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}