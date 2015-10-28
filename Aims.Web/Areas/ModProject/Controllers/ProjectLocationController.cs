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
    public class ProjectLocationController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProject/ProjectLocation/

        public ViewResult Index()
        {
            var projectlocations = db.ProjectLocations.Include(p => p.Locations).Include(p => p.Project);
            
           
            return View(projectlocations.ToList());
            
        }

        //
        // GET: /ModProject/ProjectLocation/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectLocation projectlocation = db.ProjectLocations.Find(id);
            return View(projectlocation);
        }
        
        //
        // GET: /ModProject/ProjectLocation/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle");
            return View();
        } 

        //
        // POST: /ModProject/ProjectLocation/Create

        [HttpPost]
        public ActionResult Create(ProjectLocation projectlocation, string locName)
        {
            string name1 = db.Locations.Where(l => l.locationName == locName && l.locationStatus == true).Select(l => l.locationName).FirstOrDefault();
            string name2 = db.Locations.Where(l => l.locationName == locName && l.locationStatus == false).Select(l => l.locationName).FirstOrDefault();
            var emp = db.Locations.Find(projectlocation.locationId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                projectlocation.locationId = db.Locations.Where(l => l.locationName == name1).Select(l => l.locationId).FirstOrDefault();
                string locAvailable = db.ProjectLocations.Where(pl => pl.locationId == projectlocation.locationId && pl.projectId==projectlocation.projectId).Select(pl => pl.Locations.locationName).FirstOrDefault();
                if (!String.IsNullOrEmpty(locAvailable))
                {
                    TempData["FailMessage"] = "Failed!! Project Location with name [" + locAvailable + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });
                }
                else
                {
                    projectlocation.projectLocationId = Guid.NewGuid();
                    db.ProjectLocations.Add(projectlocation);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectlocation.projectLocationId);
                    TempData["SuccessMessage"] = "Success!!  Project Location Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });  
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["WarningMessage"] = "The Location Name [" + name2 + "] is Unavailable";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });
            }
            if (String.IsNullOrEmpty(name1)&&String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "The Location Name [" + locName + "] is not available in the database";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });
            }
            if (emp!=null)
            {
                
                string projectLocName = db.ProjectLocations.Where(pl => pl.locationId == projectlocation.locationId && pl.projectId == projectlocation.projectId).Select(pl => pl.Locations.locationName).FirstOrDefault();
                //string noChanges = db.ProjectLocations.Where(pl => pl.LocationName == projectlocation.LocationName && pl.projectLocationId == projectlocation.projectLocationId && pl.projectId == projectlocation.projectId).Select(pl => pl.LocationName).FirstOrDefault();
                string activeLoc = db.Locations.Where(l => l.locationId == projectlocation.locationId && l.locationStatus == false).Select(l => l.locationName).FirstOrDefault();
                
                if (!String.IsNullOrEmpty(projectLocName))
                {
                    TempData["FailMessage"] = "Failed!! Project Location with name [" + projectLocName + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });
                }
                if (!String.IsNullOrEmpty(activeLoc))
                {
                    TempData["WarningMessage"] = "The Location Name [" + activeLoc + "] is Unavailable";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });
                }   
               
                else
                {
                    projectlocation.projectLocationId = Guid.NewGuid();
                    db.ProjectLocations.Add(projectlocation);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectlocation.projectLocationId);
                    TempData["SuccessMessage"] = "Success!!  Project Location Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });  
                }
                
            }

            
            return View(projectlocation);
        }
        
        //
        // GET: /ModProject/ProjectLocation/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectLocation projectlocation = db.ProjectLocations.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle", projectlocation.projectId);
            return View(projectlocation);
        }

        //
        // POST: /ModProject/ProjectLocation/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectLocation projectlocation, string locName)
        {
            string name1 = db.Locations.Where(l => l.locationName == locName && l.locationStatus == true).Select(l => l.locationName).FirstOrDefault();
            string name2 = db.Locations.Where(l => l.locationName == locName && l.locationStatus == false).Select(l => l.locationName).FirstOrDefault();
            var emp = db.Locations.Find(projectlocation.locationId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                projectlocation.locationId = db.Locations.Where(l => l.locationName == name1).Select(l => l.locationId).FirstOrDefault();
                string locAvailable = db.ProjectLocations.Where(pl => pl.locationId == projectlocation.locationId && pl.projectLocationId==projectlocation.projectLocationId&&pl.projectId==projectlocation.projectId).Select(pl => pl.Locations.locationName).FirstOrDefault();
                string projectLocName = db.ProjectLocations.Where(pl => pl.locationId == projectlocation.locationId && pl.projectId == projectlocation.projectId && pl.projectLocationId != projectlocation.projectLocationId).Select(pl => pl.Locations.locationName).FirstOrDefault();
                if (!String.IsNullOrEmpty(locAvailable))
                {
                    TempData["WarningMessage"] = "No Changes Made to Proposal Location [" + locAvailable + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });
                }
                if (!String.IsNullOrEmpty(projectLocName))
                {
                    TempData["FailMessage"] = "Failed!! Project Location with name [" + projectLocName + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });
                }
                else
                {
                    db.Entry(projectlocation).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectlocation.projectLocationId);
                    TempData["SuccessMessage"] = "Success!!  Project Location Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["WarningMessage"] = "The Location Name [" + name2 + "] is Unavailable";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });
            }
            if (emp!=null)
            {
                
                string projectLocName = db.ProjectLocations.Where(pl => pl.locationId == projectlocation.locationId && pl.projectId==projectlocation.projectId && pl.projectLocationId!=projectlocation.projectLocationId).Select(pl => pl.Locations.locationName).FirstOrDefault();
                string noChanges = db.ProjectLocations.Where(pl => pl.locationId == projectlocation.locationId && pl.projectLocationId == projectlocation.projectLocationId && pl.projectId == projectlocation.projectId).Select(pl => pl.Locations.locationName).FirstOrDefault();
                string activeLoc = db.Locations.Where(l => l.locationId == projectlocation.locationId && l.locationStatus == false).Select(l => l.locationName).FirstOrDefault();
               
                if (!String.IsNullOrEmpty(projectLocName))
                {
                    TempData["FailMessage"] = "Failed!! Project Location with name [" + projectLocName + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });
                }
                if (!String.IsNullOrEmpty(activeLoc))
                {
                    TempData["WarningMessage"] = "The Location Name [" + activeLoc + "] is Unavailable";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });
                }
                
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to Project Location [" + noChanges + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });
                }
               
                else
                {
                   
                    db.Entry(projectlocation).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectlocation.projectLocationId);
                    TempData["SuccessMessage"] = "Success!!  Project Location Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });
                }
                
            }
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle", projectlocation.projectId);
            return View(projectlocation);
        }

        //
        // GET: /ModProject/ProjectLocation/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectLocation projectlocation = db.ProjectLocations.Find(id);
            return View(projectlocation);
        }

        //
        // POST: /ModProject/ProjectLocation/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectLocation projectlocation = db.ProjectLocations.Find(id);
            db.ProjectLocations.Remove(projectlocation);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectlocation.projectLocationId);
            TempData["SuccessMessage"] = "Success!!  Project Location Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectlocation.projectId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}