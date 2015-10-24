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
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Areas.ModProject.Controllers
{ 
    public class ProjectStrategicDirectionController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProject/ProjectStrategicDirection/

        public ViewResult Index()
        {
            

            return View();
        
        
        
        }

        //
        // GET: /ModProject/ProjectStrategicDirection/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectStrategicDirection projectstrategicdirection = db.projectStrategicDirections.Find(id);
            return View(projectstrategicdirection);
        }

       
        //
        // GET: /ModProject/ProjectStrategicDirection/Create

        public ActionResult Create()
        {
            
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName");
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle");
            return View();
        } 

        //
        // POST: /ModProject/ProjectStrategicDirection/Create

        [HttpPost]
        public ActionResult Create(ProjectStrategicDirection projectstrategicdirection)
        {
            if (ModelState.IsValid)
            {
                string projectSD = db.projectStrategicDirections.Where(psd => psd.strategicDirectionId == projectstrategicdirection.strategicDirectionId && psd.projectId == projectstrategicdirection.projectId).Select(psd => psd.StrategicDirections.strategicDirectionName).FirstOrDefault();
                string activeSD = db.StrategicDirections.Where(sd => sd.strategicDirectionId == projectstrategicdirection.strategicDirectionId && sd.strategicDirectionStatus == false).Select(sd => sd.strategicDirectionName).FirstOrDefault();

                if (!String.IsNullOrEmpty(projectSD))
                {
                    TempData["FailMessage"] = "Failed!! Project Strategic Direction with name [" + projectSD + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectstrategicdirection.projectId });
                }
                //if (!String.IsNullOrEmpty(activeSD))
                //{
                //    TempData["WarningMessage"] = "The Strategic Direction [" + activeSD + "] is Unavailable";
                //    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectstrategicdirection.projectId });
                //}

                else
                {
                    projectstrategicdirection.projectStrategicDirectionId = Guid.NewGuid();
                    db.projectStrategicDirections.Add(projectstrategicdirection);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectstrategicdirection.projectStrategicDirectionId);
                    TempData["SuccessMessage"] = "Success!!  Project Strategic Direction Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectstrategicdirection.projectId });
                }
                
            }
            return View(projectstrategicdirection);
            
            
        }
        
        //
        // GET: /ModProject/ProjectStrategicDirection/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectStrategicDirection projectstrategicdirection = db.projectStrategicDirections.Find(id);
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName", projectstrategicdirection.strategicDirectionId);
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectTitle", projectstrategicdirection.projectId);
            return View(projectstrategicdirection);
        }

        //
        // POST: /ModProject/ProjectStrategicDirection/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectStrategicDirection projectstrategicdirection, string sdName)
        {
            string name1 = db.StrategicDirections.Where(sd => sd.strategicDirectionName == sdName && sd.strategicDirectionStatus == true).Select(sd => sd.strategicDirectionName).FirstOrDefault();
            string name2 = db.StrategicDirections.Where(sd => sd.StrategicDirectionNumber == sdName && sd.strategicDirectionStatus == true).Select(sd => sd.strategicDirectionName).FirstOrDefault();
            string name3 = db.StrategicDirections.Where(sd => sd.strategicDirectionName == sdName && sd.strategicDirectionStatus == false).Select(sd => sd.strategicDirectionName).FirstOrDefault();
            string name4 = db.StrategicDirections.Where(sd => sd.StrategicDirectionNumber == sdName && sd.strategicDirectionStatus == false).Select(sd => sd.strategicDirectionName).FirstOrDefault();
            var emp = db.StrategicDirections.Find(projectstrategicdirection.strategicDirectionId);

            if ((!String.IsNullOrEmpty(name1) || !String.IsNullOrEmpty(name2)) && emp == null)
            {
                projectstrategicdirection.strategicDirectionId = db.StrategicDirections.Where(sd => sd.strategicDirectionName == name1 || sd.StrategicDirectionNumber == name2).Select(sd => sd.strategicDirectionId).FirstOrDefault();
                string projectSD = db.projectStrategicDirections.Where(psd => psd.strategicDirectionId == projectstrategicdirection.strategicDirectionId && psd.projectStrategicDirectionId != projectstrategicdirection.projectStrategicDirectionId && psd.projectId == projectstrategicdirection.projectId).Select(psd => psd.StrategicDirections.strategicDirectionName).FirstOrDefault();
                string noChanges = db.projectStrategicDirections.Where(psd => psd.strategicDirectionId == projectstrategicdirection.strategicDirectionId && psd.projectStrategicDirectionId == projectstrategicdirection.projectStrategicDirectionId && psd.projectId == projectstrategicdirection.projectId).Select(psd => psd.StrategicDirections.strategicDirectionName).FirstOrDefault();
                if (!String.IsNullOrEmpty(projectSD))
                {
                    TempData["FailMessage"] = "Failed!! Project Strategic Direction with name [" + projectSD + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectstrategicdirection.projectId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to Strategic Direction [" + noChanges + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectstrategicdirection.projectId });
                }
                else
                {
                    db.Entry(projectstrategicdirection).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectstrategicdirection.projectStrategicDirectionId);
                    TempData["SuccessMessage"] = "Success!!  Project Strategic Direction Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectstrategicdirection.projectId });
                }
            }
            if ((!String.IsNullOrEmpty(name3) || !String.IsNullOrEmpty(name4)) && emp == null)
            {
                TempData["WarningMessage"] = "The Strategic Direction code[" + name4 + "] and name [" + name3 + "] is Unavailable";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectstrategicdirection.projectId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && String.IsNullOrEmpty(name3) && String.IsNullOrEmpty(name4) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! The Strategic Direction [" + sdName + "] is not available in the database";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectstrategicdirection.projectId });
            }
            if (emp!=null)
            {
               
                string projectSD = db.projectStrategicDirections.Where(psd => psd.strategicDirectionId == projectstrategicdirection.strategicDirectionId && psd.projectStrategicDirectionId!=projectstrategicdirection.projectStrategicDirectionId && psd.projectId==projectstrategicdirection.projectId).Select(psd => psd.StrategicDirections.strategicDirectionName).FirstOrDefault();
                string noChanges = db.projectStrategicDirections.Where(psd => psd.strategicDirectionId == projectstrategicdirection.strategicDirectionId && psd.projectStrategicDirectionId==projectstrategicdirection.projectStrategicDirectionId && psd.projectId==projectstrategicdirection.projectId).Select(psd => psd.StrategicDirections.strategicDirectionName).FirstOrDefault();
                string activeSD = db.StrategicDirections.Where(sd => sd.strategicDirectionId == projectstrategicdirection.strategicDirectionId && sd.strategicDirectionStatus == false).Select(sd => sd.strategicDirectionName).FirstOrDefault();
                
                if (!String.IsNullOrEmpty(projectSD))
                {
                    TempData["FailMessage"] = "Failed!! Project Strategic Direction with name [" + projectSD + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectstrategicdirection.projectId });
                }
                if (!String.IsNullOrEmpty(activeSD))
                {
                    TempData["WarningMessage"] = "The Strategic Direction [" + activeSD + "] is Unavailable";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectstrategicdirection.projectId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to Strategic Direction [" + noChanges + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectstrategicdirection.projectId });
                }
                else
                {
                    
                    db.Entry(projectstrategicdirection).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectstrategicdirection.projectStrategicDirectionId);
                    TempData["SuccessMessage"] = "Success!!  Project Strategic Direction Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectstrategicdirection.projectId });
                }
                
            }
            
            return View(projectstrategicdirection);
        }

        //
        // GET: /ModProject/ProjectStrategicDirection/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectStrategicDirection projectstrategicdirection = db.projectStrategicDirections.Find(id);
            return View(projectstrategicdirection);
        }

        //
        // POST: /ModProject/ProjectStrategicDirection/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectStrategicDirection projectstrategicdirection = db.projectStrategicDirections.Find(id);
            db.projectStrategicDirections.Remove(projectstrategicdirection);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectstrategicdirection.projectStrategicDirectionId);
            TempData["SuccessMessage"] = "Success!!  Project Strategic Direction Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectstrategicdirection.projectId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}