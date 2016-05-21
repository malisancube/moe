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

namespace Aims.Areas.ModProject.Controllers
{ 
    public class ProjectPartnerController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProject/ProjectPartner/

        public ViewResult Index()
        {
            var projectpartners = db.ProjectPartners.Include(p => p.Projects);
            return View(projectpartners.ToList());
        }

        //
        // GET: /ModProject/ProjectPartner/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectPartner projectpartner = db.ProjectPartners.Find(id);
            return View(projectpartner);
        }

        //
        // GET: /ModProject/ProjectPartner/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle");
            return View();
        } 

        //
        // POST: /ModProject/ProjectPartner/Create

        [HttpPost]
        public ActionResult Create(ProjectPartner projectpartner)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectPartners.Where(pp => pp.partnerName == projectpartner.partnerName && pp.projectId==projectpartner.projectId).Select(pp => pp.partnerName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Partner with name [" + name + "] Exists";
                    return RedirectToAction("ProjectSetup", "Project", new { projectId = projectpartner.projectId });
                }
                else
                {
                    projectpartner.Id = Guid.NewGuid();
                    db.ProjectPartners.Add(projectpartner);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectpartner.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Partner Added Successfully";
                    return RedirectToAction("ProjectSetup", "Project", new { projectId = projectpartner.projectId }); 
                }
                 
            }

            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectpartner.projectId);
            return View(projectpartner);
        }
       
        
        //
        // GET: /ModProject/ProjectPartner/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectPartner projectpartner = db.ProjectPartners.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectpartner.projectId);
            return View(projectpartner);
        }

        //
        // POST: /ModProject/ProjectPartner/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectPartner projectpartner)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectPartners.Where(pp => pp.partnerName == projectpartner.partnerName && pp.Id!=projectpartner.Id && pp.projectId==projectpartner.projectId).Select(pp => pp.partnerName).FirstOrDefault();
                string noChanges = db.ProjectPartners.Where(pp => pp.partnerName == projectpartner.partnerName && pp.Id==projectpartner.Id && pp.projectId==projectpartner.projectId).Select(pp => pp.partnerName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Partner with name [" + name + "] Exists";
                    return RedirectToAction("ProjectSetup", "Project", new { projectId = projectpartner.projectId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["FailMessage"] = "No Changes Made to Project Partner [" + noChanges + "]";
                    return RedirectToAction("ProjectSetup", "Project", new { projectId = projectpartner.projectId });
                }
                else
                {
                    db.Entry(projectpartner).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectpartner.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Partner Updated Successfully";
                    return RedirectToAction("ProjectSetup", "Project", new { projectId = projectpartner.projectId });
                }
                  
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectpartner.projectId);
            return View(projectpartner);
        }

        //
        // GET: /ModProject/ProjectPartner/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectPartner projectpartner = db.ProjectPartners.Find(id);
            return View(projectpartner);
        }

        //
        // POST: /ModProject/ProjectPartner/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectPartner projectpartner = db.ProjectPartners.Find(id);
            db.ProjectPartners.Remove(projectpartner);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectpartner.Id);
            TempData["SuccessMessage"] = "Success!!  Project Partner Deleted Successfully";
            return RedirectToAction("ProjectSetup", "Project", new { projectId = projectpartner.projectId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
        
    }
}