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
    public class ProjectCountryController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProject/ProjectCountry/

        public ViewResult Index()
        {
            var projectcountries = db.ProjectCountries.Include(p => p.Projects).Include(p => p.Countrys);
           
            return View(projectcountries.ToList());
        }

        //
        // GET: /ModProject/ProjectCountry/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectCountry projectcountry = db.ProjectCountries.Find(id);
            return View(projectcountry);
        }

        //
        // GET: /ModProject/ProjectCountry/Create

        public ActionResult Create()
        {


            return HttpNotFound();
        } 

        //
        // POST: /ModProject/ProjectCountry/Create

        [HttpPost]
        public ActionResult Create(ProjectCountry projectcountry, string countryName)
        {
            string name = db.Countries.Where(c => c.countryName == countryName && c.countryActive == true).Select(c => c.countryName).FirstOrDefault();
            string name1 = db.Countries.Where(c => c.countryName == countryName && c.countryActive == false).Select(c => c.countryName).FirstOrDefault();

            var emp = db.Countries.Find(projectcountry.countryId);
            if (!String.IsNullOrEmpty(name) && emp == null)
            {
                projectcountry.countryId = db.Countries.Where(c => c.countryName == name).Select(c => c.Id).FirstOrDefault();
                string pc = db.ProjectCountries.Where(p => p.countryId == projectcountry.countryId && p.projectId==projectcountry.projectId).Select(p => p.Countrys.countryName).FirstOrDefault();
                if (!String.IsNullOrEmpty(pc))
                {
                    TempData["FailMessage"] = "Failed!! Project Country with name[" + pc + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
                }
              
                else
                {
                    projectcountry.Id = Guid.NewGuid();
                    db.ProjectCountries.Add(projectcountry);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectcountry.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Country Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
                }

            }

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                TempData["WarningMessage"] = "Failed!! The Country is inactive.";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
            }
            if (String.IsNullOrEmpty(name) && String.IsNullOrEmpty(name1) && emp == null)
            {
                TempData["WarningMessage"] = "Failed!! The Country you entered is unavailable in the database.";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
            }
            if (emp!=null)
            {
                var countryId = projectcountry.countryId;
                string projectCountry = db.ProjectCountries.Where(pc => pc.countryId == projectcountry.countryId && pc.projectId==projectcountry.projectId).Select(pc => pc.Countrys.countryName).FirstOrDefault();
                string activeCountry = db.Countries.Where(c => c.Id == projectcountry.countryId && c.countryActive == false).Select(c => c.countryName).FirstOrDefault();

                if (countryId==null)
                {
                    TempData["FailMessage"] = "Failed!! You have selected invalid country";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
                }
                if (!String.IsNullOrEmpty(projectCountry))
                {
                    TempData["FailMessage"] = "Failed!! Project Country with name[" + projectCountry + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
                }
                if (!String.IsNullOrEmpty(activeCountry))
                {
                    TempData["WarningMessage"] = "Country with name[" + activeCountry + "] is unavailable";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
                }
                else
                {
                    projectcountry.Id = Guid.NewGuid();
                   
                    db.ProjectCountries.Add(projectcountry);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectcountry.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Country Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId }); 
                }
                
            }

         
            return View(projectcountry);
        }
        
        //
        // GET: /ModProject/ProjectCountry/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectCountry projectcountry = db.ProjectCountries.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectcountry.projectId);
            ViewBag.countryId = new SelectList(db.Countries, "Id", "countryName", projectcountry.countryId);
            return View(projectcountry);
        }

        //
        // POST: /ModProject/ProjectCountry/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectCountry projectcountry, string countryName)
        {
            string name = db.Countries.Where(c => c.countryName == countryName && c.countryActive == true).Select(c => c.countryName).FirstOrDefault();
            string name1 = db.Countries.Where(c => c.countryName == countryName && c.countryActive == false).Select(c => c.countryName).FirstOrDefault();


            var emp = db.Countries.Find(projectcountry.countryId);
            if (!String.IsNullOrEmpty(name) && emp == null)
            {
                projectcountry.countryId = db.Countries.Where(c => c.countryName == name).Select(c => c.Id).FirstOrDefault();
                string pc = db.ProjectCountries.Where(p => p.countryId == projectcountry.countryId&&p.projectId==projectcountry.projectId&&p.Id!=projectcountry.Id).Select(p => p.Countrys.countryName).FirstOrDefault();
                string pc1 = db.ProjectCountries.Where(p => p.countryId == projectcountry.countryId && p.projectId == projectcountry.projectId && p.Id == projectcountry.Id).Select(p => p.Countrys.countryName).FirstOrDefault();
                if (!String.IsNullOrEmpty(pc))
                {
                    TempData["FailMessage"] = "Failed!! Project Country with name[" + pc + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
                }
                if (!String.IsNullOrEmpty(pc1))
                {
                    TempData["FailMessage"] = "No Changes Made to Project Country ["+pc1+"]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
                }
                else
                {
                    db.Entry(projectcountry).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectcountry.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Country Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
                }

            }



            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                TempData["WarningMessage"] = "Failed!! The Country is inactive.";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name1) && emp == null)
            {
                TempData["WarningMessage"] = "Failed!! The Country you entered is unavailable in the database.";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
            }
            if (emp != null)
            {
                //string countryName = db.Countries.Where(c => c.Id == projectcountry.Id).Select(c => c.countryName).FirstOrDefault();
                //string projectCountry = db.ProjectCountries.Where(pc => pc.Id == projectcountry.Id).Select(pc => pc.Countrys.countryName).FirstOrDefault();
                string activeCountry = db.Countries.Where(c => c.Id == projectcountry.countryId && c.countryActive == false).Select(c => c.countryName).FirstOrDefault();
                string pc = db.ProjectCountries.Where(p => p.countryId == projectcountry.countryId && p.projectId == projectcountry.projectId && p.Id != projectcountry.Id).Select(p => p.Countrys.countryName).FirstOrDefault();
                string pc1 = db.ProjectCountries.Where(p => p.countryId == projectcountry.countryId && p.projectId == projectcountry.projectId && p.Id == projectcountry.Id).Select(p => p.Countrys.countryName).FirstOrDefault();
                if (!String.IsNullOrEmpty(pc))
                {
                    TempData["FailMessage"] = "Failed!! Project Country with name[" + pc + "] Exists";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
                }
                if (!String.IsNullOrEmpty(pc1))
                {
                    TempData["FailMessage"] = "No Changes Made to Project Country [" + pc1 + "]";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
                }
                if (!String.IsNullOrEmpty(activeCountry))
                {
                    TempData["WarningMessage"] = "Country with name[" + activeCountry + "] is unavailable";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
                }
                else
                {
                    db.Entry(projectcountry).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectcountry.Id);
                    TempData["SuccessMessage"] = "Success!!  Project Country Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId });
                }

            }


            return View(projectcountry);
        }
           


        //
        // GET: /ModProject/ProjectCountry/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectCountry projectcountry = db.ProjectCountries.Find(id);
            return View(projectcountry);
        }

        //
        // POST: /ModProject/ProjectCountry/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectCountry projectcountry = db.ProjectCountries.Find(id);
            db.ProjectCountries.Remove(projectcountry);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectcountry.Id);
            TempData["SuccessMessage"] = "Success!!  Project Country Deleted Successfully";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectcountry.projectId }); 
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}