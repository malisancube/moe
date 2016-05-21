using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModDonor.Models;
using Aims.Models;
using System.Reflection;
using Aims.ViewModel;

namespace Aims.Areas.ModDonor.Controllers
{ 
    public class DonorCategoryTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModDonor/DonorCategoryType/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(db.DonorCategoryTypes.ToList().OrderBy(d=>d.categoryName));
        }

        //
        // GET: /ModDonor/DonorCategoryType/Details/5

        public ViewResult Details(Guid id)
        {
            DonorCategoryType donorcategorytype = db.DonorCategoryTypes.Find(id);
            return View(donorcategorytype);
        }

        //
        // GET: /ModDonor/DonorCategoryType/Create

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
        // POST: /ModDonor/DonorCategoryType/Create

        [HttpPost]
        public ActionResult Create(DonorCategoryType donorcategorytype)
        {
            if (ModelState.IsValid)
            {
                string type = db.DonorCategoryTypes.Where(d => d.categoryName == donorcategorytype.categoryName).Select(d => d.categoryName).FirstOrDefault();
                if (!String.IsNullOrEmpty(type))
                {
                    TempData["FailMessage"] = "Failed!! Donor Type with name [" + type + "] Exists";
                    return View("Create");
                }
                else
                {
                    donorcategorytype.donorCategoryTypeId = Guid.NewGuid();
                    db.DonorCategoryTypes.Add(donorcategorytype);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), donorcategorytype.donorCategoryTypeId);
                    TempData["SuccessMessage"] = "Success!! Donor Type Added Successfully";
                    return RedirectToAction("Index");  
                }
               
            }

            return View(donorcategorytype);
        }
        public ActionResult Deactivate(Guid donorCategoryTypeId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                DonorCategoryType donorcategorytype = db.DonorCategoryTypes.Find(donorCategoryTypeId);
                donorcategorytype.categoryStatus = false;
                db.Entry(donorcategorytype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Deactivate";
                return View("Index");
            }
            
        }
        public ActionResult Activate(Guid donorCategoryTypeId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                DonorCategoryType donorcategorytype = db.DonorCategoryTypes.Find(donorCategoryTypeId);
                donorcategorytype.categoryStatus = true;
                db.Entry(donorcategorytype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Activate";
                return View("Index");
            }
            
        }
        //
        // GET: /ModDonor/DonorCategoryType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                DonorCategoryType donorcategorytype = db.DonorCategoryTypes.Find(id);
                return View(donorcategorytype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /ModDonor/DonorCategoryType/Edit/5

        [HttpPost]
        public ActionResult Edit(DonorCategoryType donorcategorytype)
        {
            if (ModelState.IsValid)
            {
                string type = db.DonorCategoryTypes.Where(d => d.categoryName == donorcategorytype.categoryName && d.donorCategoryTypeId!=donorcategorytype.donorCategoryTypeId).Select(d => d.categoryName).FirstOrDefault();
                if (!String.IsNullOrEmpty(type))
                {
                    TempData["FailMessage"] = "Failed!! Donor Type with name [" + type + "] Exists";
                    return View("Edit");
                }
                else
                {
                    db.Entry(donorcategorytype).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), donorcategorytype.donorCategoryTypeId);
                    TempData["SuccessMessage"] = "Success!! Donor Type Updated Successfully";
                    return RedirectToAction("Index");
                }
               
            }
            return View(donorcategorytype);
        }

        //
        // GET: /ModDonor/DonorCategoryType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                DonorCategoryType donorcategorytype = db.DonorCategoryTypes.Find(id);
                return View(donorcategorytype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ModDonor/DonorCategoryType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            DonorCategoryType donorcategorytype = db.DonorCategoryTypes.Find(id);
            db.DonorCategoryTypes.Remove(donorcategorytype);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), donorcategorytype.donorCategoryTypeId);
            TempData["SuccessMessage"] = "Success!! Donor Type Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}