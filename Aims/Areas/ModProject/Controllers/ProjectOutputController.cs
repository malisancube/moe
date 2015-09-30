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
    public class ProjectOutputController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ModProject/ProjectOutput/

        public ViewResult Index()
        {
            var projectoutputs = db.ProjectOutputs.Include(p => p.Projects);
            return View(projectoutputs.ToList());
        }

        //
        // GET: /ModProject/ProjectOutput/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectOutput projectoutput = db.ProjectOutputs.Find(id);
            return View(projectoutput);
        }

        //
        // GET: /ModProject/ProjectOutput/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle");
            return View();
        } 

        //
        // POST: /ModProject/ProjectOutput/Create

        [HttpPost]
        public ActionResult Create(ProjectOutput projectoutput)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectOutputs.Where(po =>po.outputTitle==projectoutput.outputTitle && po.outputDescription == projectoutput.outputDescription && po.projectId==projectoutput.projectId).Select(po => po.outputDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Output with name [" + name + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectoutput.projectId });
                }
                else
                {
                    projectoutput.projectOutputId = Guid.NewGuid();
                    db.ProjectOutputs.Add(projectoutput);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectoutput.projectOutputId);
                    TempData["SuccessMessage"] = "Success!!  Project Output Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectoutput.projectId });
                }
                 
            }

            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle", projectoutput.projectId);
            return View(projectoutput);
        }
        
        //
        // GET: /ModProject/ProjectOutput/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectOutput projectoutput = db.ProjectOutputs.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle", projectoutput.projectId);
            return View(projectoutput);
        }

        //
        // POST: /ModProject/ProjectOutput/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectOutput projectoutput)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProjectOutputs.Where(po => po.outputTitle == projectoutput.outputTitle && po.outputDescription == projectoutput.outputDescription && po.projectOutputId != projectoutput.projectOutputId && po.projectId == projectoutput.projectId).Select(po => po.outputDescription).FirstOrDefault();
                string noChanges = db.ProjectOutputs.Where(po => po.outputTitle == projectoutput.outputTitle && po.outputDescription == projectoutput.outputDescription && po.projectOutputId == projectoutput.projectOutputId && po.projectId == projectoutput.projectId).Select(po => po.outputDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Output with name [" + name + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectoutput.projectId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to Project Output [" + noChanges + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectoutput.projectId });
                }
                else
                {
                    db.Entry(projectoutput).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectoutput.projectOutputId);
                    TempData["SuccessMessage"] = "Success!!  Project Output Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectoutput.projectId });
                }
                
            }
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle", projectoutput.projectId);
            return View(projectoutput);
        }

        //
        // GET: /ModProject/ProjectOutput/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectOutput projectoutput = db.ProjectOutputs.Find(id);
            return View(projectoutput);
        }

        //
        // POST: /ModProject/ProjectOutput/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectOutput projectoutput = db.ProjectOutputs.Find(id);
            db.ProjectOutputs.Remove(projectoutput);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectoutput.projectOutputId);
            TempData["SuccessMessage"] = "Success!!  Project Output Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectoutput.projectId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}