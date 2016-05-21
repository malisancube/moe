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
    public class ProjectStatusController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModProject/ProjectStatus/

        public ViewResult Index()
        {
            
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(db.ProjectStatus.ToList().OrderBy(p=>p.projectStatusName));
           // return HttpNotFound();
        }

        //
        // GET: /ModProject/ProjectStatus/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectStatus projectstatus = db.ProjectStatus.Find(id);
            return View(projectstatus);
        }

        //
        // GET: /ModProject/ProjectStatus/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add project status";
                return View();
            }
        } 

        //
        // POST: /ModProject/ProjectStatus/Create

        [HttpPost]
        public ActionResult Create(ProjectStatus projectstatus)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectStatus.Where(p => p.projectStatusName == projectstatus.projectStatusName).Select(p => p.projectStatusName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Status with name [" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    projectstatus.Id = Guid.NewGuid();
                    db.ProjectStatus.Add(projectstatus);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectstatus.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Status Added Successfully";
                    return RedirectToAction("Index"); 
                }
                
                
            }

            return View(projectstatus);
        }
        
        //
        // GET: /ModProject/ProjectStatus/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                ProjectStatus projectstatus = db.ProjectStatus.Find(id);
                return View(projectstatus);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit project status";
                return View();
            }
            
        }

        //
        // POST: /ModProject/ProjectStatus/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectStatus projectstatus)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectStatus.Where(p => p.projectStatusName == projectstatus.projectStatusName && p.Id!=projectstatus.Id).Select(p => p.projectStatusName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Status with name [" + name + "] Exists";
                    return View("Edit");
                }
                else
                {
                    db.Entry(projectstatus).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectstatus.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Status Updated Successfully";
                    return RedirectToAction("Index"); 
                }
               
            }
            return View(projectstatus);
        }

        //
        // GET: /ModProject/ProjectStatus/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                ProjectStatus projectstatus = db.ProjectStatus.Find(id);
                return View(projectstatus);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete project status";
                return View();
            }
        }
        public ActionResult Deactivate(Guid projectStatusId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                ProjectStatus projectstatus = db.ProjectStatus.Find(projectStatusId);
                projectstatus.statusActive = false;
                db.Entry(projectstatus).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to deactivate";
                return View("Index");
            }
            
        }
        public ActionResult Activate(Guid projectStatusId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                ProjectStatus projectstatus = db.ProjectStatus.Find(projectStatusId);
                projectstatus.statusActive = true;
                db.Entry(projectstatus).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to activate";
                return View("Index");
            }
           
        }
        //
        // POST: /ModProject/ProjectStatus/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectStatus projectstatus = db.ProjectStatus.Find(id);
            db.ProjectStatus.Remove(projectstatus);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!!  Project Status Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}