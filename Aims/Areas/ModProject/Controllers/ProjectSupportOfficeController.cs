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
    public class ProjectSupportOfficeController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProject/ProjectSupportoffice/

        public ViewResult Index()
        {
            var projectsupportoffices = db.ProjectSupportOffices.Include(p => p.Projects).Include(p => p.AmrefOffices);
            return View(projectsupportoffices.ToList());
        }

        //
        // GET: /ModProject/ProjectSupportoffice/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectSupportOffice projectsupportoffice = db.ProjectSupportOffices.Find(id);

            return View(projectsupportoffice);
        }

        //
        // GET: /ModProject/ProjectSupportoffice/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle");
            ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices, "amrefOfficeId", "amrefOfficeName");
            return View();
        } 

        //
        // POST: /ModProject/ProjectSupportoffice/Create

        [HttpPost]
        public ActionResult Create(ProjectSupportOffice projectsupportoffice, string officeName)
        {
            string name1 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == true).Select(a => a.amrefOfficeName).FirstOrDefault();
            string name2 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();
            var emp = db.AmrefOffices.Find(projectsupportoffice.amrefOfficeId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                projectsupportoffice.amrefOfficeId = db.AmrefOffices.Where(a => a.amrefOfficeName == name1).Select(a => a.amrefOfficeId).FirstOrDefault();
                string office = db.ProjectSupportOffices.Where(p => p.amrefOfficeId == projectsupportoffice.amrefOfficeId&&p.projectId==projectsupportoffice.projectId).Select(p => p.AmrefOffices.amrefOfficeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(office))
                {
                    TempData["FailMessage"] = "Failed!! Project Implementing Office with name [" + office + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
                }
                else
                {
                    projectsupportoffice.projectSupportOfficeId = Guid.NewGuid();

                    db.ProjectSupportOffices.Add(projectsupportoffice);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectsupportoffice.projectSupportOfficeId);
                    TempData["SuccessMessage"] = "Success!!  Project Implementing Office Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {

                TempData["WarningMessage"] = "Amref Office with name [" + name2 + "] is Unavailable";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! Amref Office [" + officeName + "] is not available in the database";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
            }
            if (emp != null)
            {

                string projectOffice = db.ProjectSupportOffices.Where(pa => pa.amrefOfficeId == projectsupportoffice.amrefOfficeId && pa.projectId == projectsupportoffice.projectId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string activeOffice = db.AmrefOffices.Where(a => a.amrefOfficeId == projectsupportoffice.amrefOfficeId && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();

                if (!String.IsNullOrEmpty(projectOffice))
                {
                    TempData["FailMessage"] = "Failed!! Project Implementing Office with name [" + projectOffice + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
                }
                if (!String.IsNullOrEmpty(activeOffice))
                {
                    TempData["WarningMessage"] = "Amref Office with name [" + activeOffice + "] is Unavailable";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
                }
                else
                {
                    projectsupportoffice.projectSupportOfficeId = Guid.NewGuid();

                    db.ProjectSupportOffices.Add(projectsupportoffice);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectsupportoffice.projectSupportOfficeId);
                    TempData["SuccessMessage"] = "Success!!  Project Implementing Office Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
                }

            }


            return View(projectsupportoffice);
        }
        
        //
        // GET: /ModProject/ProjectSupportoffice/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectSupportOffice projectsupportoffice = db.ProjectSupportOffices.Find(id);
            return View(projectsupportoffice);
        }

        //
        // POST: /ModProject/ProjectSupportoffice/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectSupportOffice projectsupportoffice, string officeName)
        {
            string name1 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == true).Select(a => a.amrefOfficeName).FirstOrDefault();
            string name2 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();
            var emp = db.AmrefOffices.Find(projectsupportoffice.amrefOfficeId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                projectsupportoffice.amrefOfficeId = db.AmrefOffices.Where(a => a.amrefOfficeName == name1).Select(a => a.amrefOfficeId).FirstOrDefault();
                string projectOffice = db.ProjectSupportOffices.Where(pa => pa.amrefOfficeId == projectsupportoffice.amrefOfficeId && pa.projectSupportOfficeId != projectsupportoffice.projectSupportOfficeId && pa.projectId == projectsupportoffice.projectId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string noChanges = db.ProjectSupportOffices.Where(pa => pa.amrefOfficeId == projectsupportoffice.amrefOfficeId && pa.projectSupportOfficeId == projectsupportoffice.projectSupportOfficeId && pa.projectId == projectsupportoffice.projectId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(projectOffice))
                {
                    TempData["FailMessage"] = "Failed!! Project Implementing Office with name [" + projectOffice + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to Project Implementing Office [" + noChanges + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
                }
                else
                {
                    db.Entry(projectsupportoffice).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectsupportoffice.projectSupportOfficeId);
                    TempData["SuccessMessage"] = "Success!!  Project Implementing Office Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {

                TempData["WarningMessage"] = "Amref Office with name [" + name2 + "] is Unavailable";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! Amref Office [" + officeName + "] is not available in the database";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
            }
            if (emp != null)
            {

                string projectOffice = db.ProjectSupportOffices.Where(pa => pa.amrefOfficeId == projectsupportoffice.amrefOfficeId && pa.projectSupportOfficeId != projectsupportoffice.projectSupportOfficeId && pa.projectId == projectsupportoffice.projectId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string noChanges = db.ProjectSupportOffices.Where(pa => pa.amrefOfficeId == projectsupportoffice.amrefOfficeId && pa.projectSupportOfficeId == projectsupportoffice.projectSupportOfficeId && pa.projectId == projectsupportoffice.projectId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string activeOffice = db.AmrefOffices.Where(a => a.amrefOfficeId == projectsupportoffice.amrefOfficeId && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();

                if (!String.IsNullOrEmpty(projectOffice))
                {
                    TempData["FailMessage"] = "Failed!! Project Implementing Office with name [" + projectOffice + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
                }
                if (!String.IsNullOrEmpty(activeOffice))
                {
                    TempData["WarningMessage"] = "Amref Office with name [" + activeOffice + "] is Unavailable";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to Project Implementing Office [" + noChanges + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
                }
                else
                {

                    db.Entry(projectsupportoffice).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectsupportoffice.projectSupportOfficeId);
                    TempData["SuccessMessage"] = "Success!!  Project Implementing Office Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId });
                }

            }

            return View(projectsupportoffice);
        }

        //
        // GET: /ModProject/ProjectSupportoffice/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectSupportOffice projectsupportoffice = db.ProjectSupportOffices.Find(id);
            return View(projectsupportoffice);
        }

        //
        // POST: /ModProject/ProjectSupportoffice/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectSupportOffice projectsupportoffice = db.ProjectSupportOffices.Find(id);
            db.ProjectSupportOffices.Remove(projectsupportoffice);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectsupportoffice.projectSupportOfficeId);
            TempData["SuccessMessage"] = "Success!!  Project Support Office Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectsupportoffice.projectId }); 
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}