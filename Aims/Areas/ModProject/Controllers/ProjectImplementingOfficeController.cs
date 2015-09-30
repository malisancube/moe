using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using System.Reflection;

namespace Aims.Areas.ModProject.Controllers
{ 
    public class ProjectImplementingOfficeController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProject/ProjectImplementingOffice/

        public ViewResult Index()
        {
            var projectimplementingoffices = db.ProjectImplementingOffices.Include(p => p.Projects).Include(p => p.AmrefOffices);
            return View(projectimplementingoffices.ToList());
        }

        //
        // GET: /ModProject/ProjectImplementingOffice/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectImplementingOffice projectimplementingoffice = db.ProjectImplementingOffices.Find(id);
            return View(projectimplementingoffice);
        }

        //
        // GET: /ModProject/ProjectImplementingOffice/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle");
            ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices, "amrefOfficeId", "amrefOfficeName");
            return View();
        } 

        //
        // POST: /ModProject/ProjectImplementingOffice/Create

        [HttpPost]
        public ActionResult Create(ProjectImplementingOffice projectimplementingoffice, string officeName)
        {
            string name1 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == true).Select(a => a.amrefOfficeName).FirstOrDefault();
            string name2 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();
            var emp = db.AmrefOffices.Find(projectimplementingoffice.amrefOfficeId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                projectimplementingoffice.amrefOfficeId = db.AmrefOffices.Where(a => a.amrefOfficeName == name1).Select(a => a.amrefOfficeId).FirstOrDefault();
                string office = db.ProjectImplementingOffices.Where(p => p.amrefOfficeId == projectimplementingoffice.amrefOfficeId&&p.projectId==projectimplementingoffice.projectId).Select(p => p.AmrefOffices.amrefOfficeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(office))
                {
                    TempData["FailMessage"] = "Failed!! Project Implementing Office with name [" + office + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId });
                }
                else
                {
                    projectimplementingoffice.projectImplementingOfficeId = Guid.NewGuid();
                    
                    db.ProjectImplementingOffices.Add(projectimplementingoffice);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectimplementingoffice.projectImplementingOfficeId);
                    TempData["SuccessMessage"] = "Success!!  Project Implementing Office Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId }); 
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {

                TempData["WarningMessage"] = "Amref Office with name [" + name2 + "] is Unavailable";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! Amref Office ["+officeName+"] is not available in the database";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId });
            }
            if (emp!=null)
            {
               
                string projectOffice = db.ProjectImplementingOffices.Where(pa => pa.amrefOfficeId == projectimplementingoffice.amrefOfficeId && pa.projectId==projectimplementingoffice.projectId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string activeOffice = db.AmrefOffices.Where(a => a.amrefOfficeId == projectimplementingoffice.amrefOfficeId && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();
                
                if (!String.IsNullOrEmpty(projectOffice))
                {
                    TempData["FailMessage"] = "Failed!! Project Implementing Office with name [" + projectOffice + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId });
                }
                if (!String.IsNullOrEmpty(activeOffice))
                {
                    TempData["WarningMessage"] = "Amref Office with name [" + activeOffice + "] is Unavailable";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId });
                }
                else
                {
                    projectimplementingoffice.projectImplementingOfficeId = Guid.NewGuid();
                    
                    db.ProjectImplementingOffices.Add(projectimplementingoffice);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectimplementingoffice.projectImplementingOfficeId);
                    TempData["SuccessMessage"] = "Success!!  Project Implementing Office Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId }); 
                }
                
            }

            
            return View(projectimplementingoffice);
        }
        
        //
        // GET: /ModProject/ProjectImplementingOffice/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectImplementingOffice projectimplementingoffice = db.ProjectImplementingOffices.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle", projectimplementingoffice.projectId);
            ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices, "amrefOfficeId", "amrefOfficeName", projectimplementingoffice.amrefOfficeId);
            return View(projectimplementingoffice);
        }

        //
        // POST: /ModProject/ProjectImplementingOffice/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectImplementingOffice projectimplementingoffice, string officeName)
        {
            string name1 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == true).Select(a => a.amrefOfficeName).FirstOrDefault();
            string name2 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();
            var emp = db.AmrefOffices.Find(projectimplementingoffice.amrefOfficeId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                projectimplementingoffice.amrefOfficeId = db.AmrefOffices.Where(a => a.amrefOfficeName == name1).Select(a => a.amrefOfficeId).FirstOrDefault();
                string projectOffice = db.ProjectImplementingOffices.Where(pa => pa.amrefOfficeId == projectimplementingoffice.amrefOfficeId && pa.projectImplementingOfficeId != projectimplementingoffice.projectImplementingOfficeId && pa.projectId == projectimplementingoffice.projectId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string noChanges = db.ProjectImplementingOffices.Where(pa => pa.amrefOfficeId == projectimplementingoffice.amrefOfficeId && pa.projectImplementingOfficeId == projectimplementingoffice.projectImplementingOfficeId && pa.projectId == projectimplementingoffice.projectId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(projectOffice))
                {
                    TempData["FailMessage"] = "Failed!! Project Implementing Office with name [" + projectOffice + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to Project Implementing Office [" + noChanges + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId });
                }
                else
                {
                    db.Entry(projectimplementingoffice).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectimplementingoffice.projectImplementingOfficeId);
                    TempData["SuccessMessage"] = "Success!!  Project Implementing Office Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId }); 
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {

                TempData["WarningMessage"] = "Amref Office with name [" + name2 + "] is Unavailable";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! Amref Office [" + officeName + "] is not available in the database";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId });
            }
            if (emp!=null)
            {
               
                string projectOffice = db.ProjectImplementingOffices.Where(pa => pa.amrefOfficeId == projectimplementingoffice.amrefOfficeId && pa.projectImplementingOfficeId!=projectimplementingoffice.projectImplementingOfficeId && pa.projectId==projectimplementingoffice.projectId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string noChanges = db.ProjectImplementingOffices.Where(pa => pa.amrefOfficeId == projectimplementingoffice.amrefOfficeId && pa.projectImplementingOfficeId==projectimplementingoffice.projectImplementingOfficeId && pa.projectId==projectimplementingoffice.projectId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string activeOffice = db.AmrefOffices.Where(a => a.amrefOfficeId == projectimplementingoffice.amrefOfficeId && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();
                
                if (!String.IsNullOrEmpty(projectOffice))
                {
                    TempData["FailMessage"] = "Failed!! Project Implementing Office with name [" + projectOffice + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId });
                }
                if (!String.IsNullOrEmpty(activeOffice))
                {
                    TempData["WarningMessage"] = "Amref Office with name [" + activeOffice + "] is Unavailable";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to Project Implementing Office [" + noChanges + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId });
                }
                else
                {
                    
                    db.Entry(projectimplementingoffice).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectimplementingoffice.projectImplementingOfficeId);
                    TempData["SuccessMessage"] = "Success!!  Project Implementing Office Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId }); 
                }
               
            }
            
            return View(projectimplementingoffice);
        }

        //
        // GET: /ModProject/ProjectImplementingOffice/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectImplementingOffice projectimplementingoffice = db.ProjectImplementingOffices.Find(id);
            return View(projectimplementingoffice);
        }

        //
        // POST: /ModProject/ProjectImplementingOffice/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectImplementingOffice projectimplementingoffice = db.ProjectImplementingOffices.Find(id);
            db.ProjectImplementingOffices.Remove(projectimplementingoffice);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectimplementingoffice.projectImplementingOfficeId);
            TempData["SuccessMessage"] = "Success!!  Project Implementing Office Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectimplementingoffice.projectId }); 
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}