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
    public class ProjectDonorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProject/ProjectDonor/

        public ViewResult Index()
        {

            var projectdonors = db.ProjectDonors.Include(p => p.Donors).Include(p => p.Project);
           
             
            return View(projectdonors.ToList());
        }

        //
        // GET: /ModProject/ProjectDonor/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectDonor projectdonor = db.ProjectDonors.Find(id);
            return View(projectdonor);
        }

        public JsonResult GetDonors()
        {
            var donorlist = db.Donors.ToList();
            var donordata = donorlist.Select(dd => new SelectListItem { Text = dd.donorName, Value = dd.donorId.ToString() });
            return Json(donordata, JsonRequestBehavior.AllowGet);
        }
      
        //
        // GET: /ModProject/ProjectDonor/Create

        public ActionResult Create()
        {
            ViewBag.donorId = new SelectList(db.Donors, "donorId", "donorName");
            return View();
        } 

        //
        // POST: /ModProject/ProjectDonor/Create

        [HttpPost]
        public ActionResult Create(ProjectDonor projectdonor, string donorName)
        {
            string name1 = db.Donors.Where(d => d.donorName == donorName && d.donorActive == true).Select(d => d.donorName).FirstOrDefault();
            string name2 = db.Donors.Where(d => d.donorName == donorName && d.donorActive == false).Select(d => d.donorName).FirstOrDefault();
            var emp = db.Donors.Find(projectdonor.donorId);
            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                projectdonor.donorId = db.Donors.Where(d => d.donorName == name1).Select(d => d.donorId).FirstOrDefault();
                string pd = db.ProjectDonors.Where(d => d.donorId == projectdonor.donorId && d.projectId==projectdonor.projectId).Select(d => d.Donors.donorName).FirstOrDefault();
                if (!String.IsNullOrEmpty(pd))
                {
                    TempData["FailMessage"] = "Failed!! Project Donor with name [" + pd + "] already added";
                    return RedirectToAction("projectSetup", "Project", new { projectId = projectdonor.projectId });
                }
                else
                {
                    projectdonor.Id = Guid.NewGuid();

                    db.ProjectDonors.Add(projectdonor);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectdonor.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Donor Added Successfully";
                    return RedirectToAction("projectSetup", "Project", new { projectId = projectdonor.projectId }); 
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["WarningMessage"] = "Failed!! The donor is inactive";
                return RedirectToAction("projectSetup", "Project", new { projectId = projectdonor.projectId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! The donor entered is not existing in the database";
                return RedirectToAction("projectSetup", "Project", new { projectId = projectdonor.projectId });
            }
            if (emp!=null)
            {
                //string donorName = db.Donors.Where(d => d.donorName == projectdonor.DonorName).Select(d => d.donorName).FirstOrDefault();
                string projectDonorName = db.ProjectDonors.Where(pd =>pd.projectId==projectdonor.projectId && pd.donorId==projectdonor.donorId).Select(pd => pd.Donors.donorName).FirstOrDefault();
                string activeDonor = db.Donors.Where(d => d.donorId == projectdonor.donorId && d.donorActive == false).Select(d => d.donorName).FirstOrDefault();
                
                if (!String.IsNullOrEmpty(projectDonorName))
                {
                    TempData["FailMessage"] = "Failed!! Project Donor with name [" + projectDonorName + "] Exists";
                    return RedirectToAction("projectSetup", "Project", new { projectId = projectdonor.projectId });
                }
                if (!String.IsNullOrEmpty(activeDonor))
                {
                    TempData["WarningMessage"] = "Donor with name [" + activeDonor + "] is unavailable";
                    return RedirectToAction("projectSetup", "Project", new { projectId = projectdonor.projectId });
                }
                else
                {
                    projectdonor.Id = Guid.NewGuid();
                    
                    db.ProjectDonors.Add(projectdonor);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectdonor.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Donor Added Successfully";
                    return RedirectToAction("projectSetup", "Project", new { projectId = projectdonor.projectId });  
                }
                
            }

           
            return View(projectdonor);
        }
        
        //
        // GET: /ModProject/ProjectDonor/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectDonor projectdonor = db.ProjectDonors.Find(id);
            ViewBag.donorId = new SelectList(db.Donors, "donorId", "donorName", projectdonor.donorId);
            return View(projectdonor);
        }

        //
        // POST: /ModProject/ProjectDonor/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectDonor projectdonor, string donorName)
        {
            string name1 = db.Donors.Where(d => d.donorName == donorName && d.donorActive == true).Select(d => d.donorName).FirstOrDefault();
            string name2 = db.Donors.Where(d => d.donorName == donorName && d.donorActive == false).Select(d => d.donorName).FirstOrDefault();
            var emp = db.Donors.Find(projectdonor.donorId);
            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                projectdonor.donorId = db.Donors.Where(d => d.donorName == name1).Select(d => d.donorId).FirstOrDefault();
                string pd = db.ProjectDonors.Where(d => d.donorId == projectdonor.donorId && d.projectId == projectdonor.projectId).Select(d => d.Donors.donorName).FirstOrDefault();
                if (!String.IsNullOrEmpty(pd))
                {
                    TempData["FailMessage"] = "Failed!! Project Donor with name [" + pd + "] haiko";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectdonor.projectId });
                }
                else
                {
                    projectdonor.Id = Guid.NewGuid();

                    db.ProjectDonors.Add(projectdonor);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectdonor.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Donor Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectdonor.projectId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["WarningMessage"] = "Failed!! The donor is inactive";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectdonor.projectId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! The donor entered is not existing in the database";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectdonor.projectId });
            }
            if (emp != null)
            {
                //string donorName = db.Donors.Where(d => d.donorName == projectdonor.DonorName).Select(d => d.donorName).FirstOrDefault();
                string projectDonorName = db.ProjectDonors.Where(pd => pd.projectId == projectdonor.projectId && pd.donorId==projectdonor.donorId).Select(pd => pd.Donors.donorName).FirstOrDefault();
                string activeDonor = db.Donors.Where(d => d.donorId == projectdonor.donorId && d.donorActive == false).Select(d => d.donorName).FirstOrDefault();

                if (!String.IsNullOrEmpty(projectDonorName))
                {
                    TempData["FailMessage"] = "Failed!! Project Donor with name [" + projectDonorName + "] has been added";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectdonor.projectId });
                }
                if (!String.IsNullOrEmpty(activeDonor))
                {
                    TempData["WarningMessage"] = "Donor with name [" + activeDonor + "] is unavailable";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectdonor.projectId });
                }
                else
                {
                    projectdonor.Id = Guid.NewGuid();

                    db.ProjectDonors.Add(projectdonor);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectdonor.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Donor Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectdonor.projectId });
                }

            }
            return View(projectdonor);
        }

        //
        // GET: /ModProject/ProjectDonor/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectDonor projectdonor = db.ProjectDonors.Find(id);
            return View(projectdonor);
        }

        //
        // POST: /ModProject/ProjectDonor/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectDonor projectdonor = db.ProjectDonors.Find(id);
            db.ProjectDonors.Remove(projectdonor);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectdonor.Id);
            TempData["SuccessMessage"] = "Success!!  Project Donor Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectdonor.projectId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}