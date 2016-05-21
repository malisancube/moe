using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProject.Models;
using Aims.Models;
using System.Reflection;
using Aims.ViewModel;

namespace Aims.Areas.ModProject.Controllers
{ 
    public class ProjectRecepientTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModProject/ProjectRecepientType/

        public ViewResult Index()
        {
            bool authorised;
            bool authoriseCreate = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Create",null);
            bool authoriseEdit = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Edit",null);
            bool authoriseDelete = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Delete",null);
            if (authoriseCreate)
            {
                authorised = true;
                ViewBag.authorised = authorised;
            }
            //if (authoriseEdit)
            //{
            //    authorised = true;
            //    ViewBag.authorised = authorised;
            //}
            if (authoriseDelete)
            {
                authorised = true;
                ViewBag.authorised = authorised;
            }
            return View(db.ProjectRecepientTypes.ToList());
        }

        //
        // GET: /ModProject/ProjectRecepientType/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectRecepientType projectrecepienttype = db.ProjectRecepientTypes.Find(id);
            return View(projectrecepienttype);
        }

        //
        // GET: /ModProject/ProjectRecepientType/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(),null);
            if (authorised)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add project recipient type";
                return View();
            }
        } 

        //
        // POST: /ModProject/ProjectRecepientType/Create

        [HttpPost]
        public ActionResult Create(ProjectRecepientType projectrecepienttype)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectRecepientTypes.Where(pr => pr.recepientTypeName == projectrecepienttype.recepientTypeName).Select(pr => pr.recepientTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Partner with name [" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    projectrecepienttype.Id = Guid.NewGuid();
                    db.ProjectRecepientTypes.Add(projectrecepienttype);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectrecepienttype.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Recipient Type Added Successfully";
                    return RedirectToAction("Index"); 
                }
                
            }

            return View(projectrecepienttype);
        }
        public ActionResult Deactivate(Guid projectRecepientTypeId)
        {
            bool authorised = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Edit",projectRecepientTypeId);
            if (authorised)
            {
                ProjectRecepientType projectrecepienttype = db.ProjectRecepientTypes.Find(projectRecepientTypeId);
                projectrecepienttype.projectRecepientTypeStatus = false;
                db.Entry(projectrecepienttype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to deactivate project recipient type";
                return View();
            }
        }
        public ActionResult Activate(Guid projectRecepientTypeId)
        {
            bool authorised = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Edit",projectRecepientTypeId);
            if (authorised)
            {
                ProjectRecepientType projectrecepienttype = db.ProjectRecepientTypes.Find(projectRecepientTypeId);
                projectrecepienttype.projectRecepientTypeStatus = true;
                db.Entry(projectrecepienttype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to activate project recipient type";
                return View();
            }
        }
        //
        // GET: /ModProject/ProjectRecepientType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectRecepientType projectrecepienttype = db.ProjectRecepientTypes.Find(id);
            return View(projectrecepienttype);
        }

        //
        // POST: /ModProject/ProjectRecepientType/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectRecepientType projectrecepienttype)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectRecepientTypes.Where(pr => pr.recepientTypeName == projectrecepienttype.recepientTypeName && pr.Id!=projectrecepienttype.Id).Select(pr => pr.recepientTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Partner with name [" + name + "] Exists";
                    return View("Edit");
                }
                else
                {
                    db.Entry(projectrecepienttype).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectrecepienttype.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Recipient Type Updated Successfully";
                    return RedirectToAction("Index");
                }
               
            }
            return View(projectrecepienttype);
        }

        //
        // GET: /ModProject/ProjectRecepientType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectRecepientType projectrecepienttype = db.ProjectRecepientTypes.Find(id);
            return View(projectrecepienttype);
        }

        //
        // POST: /ModProject/ProjectRecepientType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectRecepientType projectrecepienttype = db.ProjectRecepientTypes.Find(id);
            db.ProjectRecepientTypes.Remove(projectrecepienttype);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectrecepienttype.Id);
            TempData["SuccessMessage"] = "Success!!  Project Recipient Type Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}