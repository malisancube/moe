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
    public class ProjectHealthSystemBlockController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProject/ProjectHealthSystemBlock/

        public ViewResult Index()
        {
            var projectheathsystemblocks = db.ProjectHeathSystemBlocks.Include(p => p.Project).Include(p => p.HealthSystemBlock);
            return View(projectheathsystemblocks.ToList());
        }

        //
        // GET: /ModProject/ProjectHealthSystemBlock/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectHeathSystemBlock projectheathsystemblock = db.ProjectHeathSystemBlocks.Find(id);
            return View(projectheathsystemblock);
        }

     
        //
        // GET: /ModProject/ProjectHealthSystemBlock/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle");
            ViewBag.healthSystemBlockId = new SelectList(db.HealthSystemBlocks, "healthSystemBlockId", "healthSystemBlockName");
            return View();
        } 

        //
        // POST: /ModProject/ProjectHealthSystemBlock/Create

        [HttpPost]
        public ActionResult Create(ProjectHeathSystemBlock projectheathsystemblock)
        {

            
            //string name1 = db.HealthSystemBlocks.Where(h => h.healthSystemBlockName == hsbName && h.healthSystemBlockStatus == true).Select(h => h.healthSystemBlockName).FirstOrDefault();
            //string name2 = db.HealthSystemBlocks.Where(h => h.healthSystemBlockName == hsbName && h.healthSystemBlockStatus == false).Select(h => h.healthSystemBlockName).FirstOrDefault();
            //var emp = db.HealthSystemBlocks.Find(projectheathsystemblock.healthSystemBlockId);

            //if (!String.IsNullOrEmpty(name1) && emp == null)
            //{
            //    projectheathsystemblock.healthSystemBlockId = db.HealthSystemBlocks.Where(h => h.healthSystemBlockName == name1).Select(h => h.healthSystemBlockId).FirstOrDefault();
            //    string phs = db.ProjectHeathSystemBlocks.Where(ph => ph.healthSystemBlockId == projectheathsystemblock.healthSystemBlockId && ph.projectId == projectheathsystemblock.projectId).Select(ph => ph.HealthSystemBlock.healthSystemBlockName).FirstOrDefault();
            //    if (!String.IsNullOrEmpty(phs))
            //    {
            //        TempData["FailMessage"] = "Failed!! Project Health System Block with name [" + phs + "] Exists.";
            //        return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId });
            //    }
            //    else
            //    {
            //        projectheathsystemblock.projectHealthSystemBlockId = Guid.NewGuid();
            //        db.ProjectHeathSystemBlocks.Add(projectheathsystemblock);
            //        db.SaveChanges();
            //        al.saveActivityLog(this.GetType().Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectheathsystemblock.projectHealthSystemBlockId);
            //        TempData["SuccessMessage"] = "Success!!  Project Health System Block Added Successfully";
            //        return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId }); 
            //    }
            //}
            //if (!String.IsNullOrEmpty(name2) && emp == null)
            //{
            //    TempData["WarningMessage"] = "Health System Block [" + name2 + "] is unavailable.";
            //    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId });
            //}
            //if (String.IsNullOrEmpty(name2) &&String.IsNullOrEmpty(name1)&& emp == null)
            //{
            //    TempData["WarningMessage"] = "Health System Block ["+hsbName+"] is not available in the database";
            //    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId });
            //}
            if (ModelState.IsValid)
            {
                //string hsbName1 = db.HealthSystemBlocks.Where(h => h.healthSystemBlockId == projectheathsystemblock.healthSystemBlockId).Select(h => h.healthSystemBlockName).FirstOrDefault();
                string projectHSB = db.ProjectHeathSystemBlocks.Where(ph=>ph.healthSystemBlockId==projectheathsystemblock.healthSystemBlockId && ph.projectId==projectheathsystemblock.projectId).Select(ph=>ph.HealthSystemBlock.healthSystemBlockName).FirstOrDefault();
                string activeHSB = db.HealthSystemBlocks.Where(h => h.healthSystemBlockId == projectheathsystemblock.healthSystemBlockId && h.healthSystemBlockStatus == false).Select(h => h.healthSystemBlockName).FirstOrDefault();
                
                if (!String.IsNullOrEmpty(projectHSB))
                {
                    TempData["FailMessage"] = "Failed!! Project Health System Block with name [" + projectHSB + "] Exists.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId });
                }
                //if (!String.IsNullOrEmpty(activeHSB))
                //{
                //    TempData["WarningMessage"] = "Health System Block [" + activeHSB + "] is unavailable.";
                //    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId });
                //}
                else
                {
                    projectheathsystemblock.projectHealthSystemBlockId = Guid.NewGuid();
                    db.ProjectHeathSystemBlocks.Add(projectheathsystemblock);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectheathsystemblock.projectHealthSystemBlockId);
                    TempData["SuccessMessage"] = "Success!!  Project Health System Block Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId }); 
                }
                
            }

           
            return View(projectheathsystemblock);
        }
        
        //
        // GET: /ModProject/ProjectHealthSystemBlock/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectHeathSystemBlock projectheathsystemblock = db.ProjectHeathSystemBlocks.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle", projectheathsystemblock.projectId);
            ViewBag.healthSystemBlockId = new SelectList(db.HealthSystemBlocks, "healthSystemBlockId", "healthSystemBlockName", projectheathsystemblock.healthSystemBlockId);
            return View(projectheathsystemblock);
        }

        //
        // POST: /ModProject/ProjectHealthSystemBlock/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectHeathSystemBlock projectheathsystemblock, string hsbName)
        {
            string name1 = db.HealthSystemBlocks.Where(h => h.healthSystemBlockName == hsbName && h.healthSystemBlockStatus == true).Select(h => h.healthSystemBlockName).FirstOrDefault();
            string name2 = db.HealthSystemBlocks.Where(h => h.healthSystemBlockName == hsbName && h.healthSystemBlockStatus == false).Select(h => h.healthSystemBlockName).FirstOrDefault();
            var emp = db.HealthSystemBlocks.Find(projectheathsystemblock.healthSystemBlockId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                projectheathsystemblock.healthSystemBlockId = db.HealthSystemBlocks.Where(h => h.healthSystemBlockName == name1).Select(h => h.healthSystemBlockId).FirstOrDefault();
                string projectHSB = db.ProjectHeathSystemBlocks.Where(ph => ph.healthSystemBlockId == projectheathsystemblock.healthSystemBlockId && ph.projectHealthSystemBlockId == projectheathsystemblock.projectHealthSystemBlockId && ph.projectId == projectheathsystemblock.projectId).Select(ph => ph.HealthSystemBlock.healthSystemBlockName).FirstOrDefault();
                string projectHSB1 = db.ProjectHeathSystemBlocks.Where(ph => ph.healthSystemBlockId == projectheathsystemblock.healthSystemBlockId && ph.projectHealthSystemBlockId != projectheathsystemblock.projectHealthSystemBlockId && ph.projectId == projectheathsystemblock.projectId).Select(ph => ph.HealthSystemBlock.healthSystemBlockName).FirstOrDefault();
                if (!String.IsNullOrEmpty(projectHSB))
                {
                    TempData["WarningMessage"] = "No Changes made to Project Health System Block";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId });
                }
                if (!String.IsNullOrEmpty(projectHSB1))
                {
                    TempData["FailMessage"] = "Failed!! Project Health System Block with name [" + projectHSB1 + "] Exists.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId });
                }
            }
            if (!String.IsNullOrEmpty(name2)&&emp==null)
            {
                TempData["WarningMessage"] = "Health System Block [" + name2 + "] is unavailable.";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! Project Health System Block [" + hsbName + "] is not available in the database.";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId });
            }
            if (emp!=null)
            {
               
                string projectHSB = db.ProjectHeathSystemBlocks.Where(ph => ph.healthSystemBlockId == projectheathsystemblock.healthSystemBlockId && ph.projectHealthSystemBlockId!=projectheathsystemblock.projectHealthSystemBlockId && ph.projectId==projectheathsystemblock.projectId).Select(ph => ph.HealthSystemBlock.healthSystemBlockName).FirstOrDefault();
                string projectHSB1 = db.ProjectHeathSystemBlocks.Where(ph => ph.healthSystemBlockId == projectheathsystemblock.healthSystemBlockId && ph.projectHealthSystemBlockId == projectheathsystemblock.projectHealthSystemBlockId && ph.projectId==projectheathsystemblock.projectId).Select(ph => ph.HealthSystemBlock.healthSystemBlockName).FirstOrDefault();
                string activeHSB = db.HealthSystemBlocks.Where(h => h.healthSystemBlockId == projectheathsystemblock.healthSystemBlockId && h.healthSystemBlockStatus == false).Select(h => h.healthSystemBlockName).FirstOrDefault();
                
                if (!String.IsNullOrEmpty(projectHSB))
                {
                    TempData["FailMessage"] = "Failed!! Project Health System Block with name [" + projectHSB + "] Exists.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId });
                }
                if (!String.IsNullOrEmpty(activeHSB))
                {
                    TempData["WarningMessage"] = "Health System Block [" + activeHSB + "] is unavailable.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId });
                }
                if (!String.IsNullOrEmpty(projectHSB1))
                {
                    TempData["WarningMessage"] = "No Changes Made to Project Health System Block [" + projectHSB1 + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId });
                }
                else
                {
                   
                    db.Entry(projectheathsystemblock).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectheathsystemblock.projectHealthSystemBlockId);
                    TempData["SuccessMessage"] = "Success!!  Project Health System Block Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId }); 
                }
                
            }
           
            return View(projectheathsystemblock);
        }

        //
        // GET: /ModProject/ProjectHealthSystemBlock/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectHeathSystemBlock projectheathsystemblock = db.ProjectHeathSystemBlocks.Find(id);
            return View(projectheathsystemblock);
        }

        //
        // POST: /ModProject/ProjectHealthSystemBlock/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectHeathSystemBlock projectheathsystemblock = db.ProjectHeathSystemBlocks.Find(id);
            db.ProjectHeathSystemBlocks.Remove(projectheathsystemblock);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectheathsystemblock.projectHealthSystemBlockId);
            TempData["SuccessMessage"] = "Success!!  Project Health System Block Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectheathsystemblock.projectId }); 
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}