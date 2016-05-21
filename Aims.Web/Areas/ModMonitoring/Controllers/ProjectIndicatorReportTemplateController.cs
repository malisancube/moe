using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModMonitoring.Models.ProjectReportTool;
using Aims.Models;
using Aims.Areas.ModMonitoring.Models.IndicatorReports;
using Aims.ViewModel;
using System.Reflection;

namespace Aims.Areas.ModMonitoring.Controllers
{ 
    public class ProjectIndicatorReportTemplateController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModMonitoring/ProjectIndicatorReportTemplate/

        public ViewResult Index(Guid projectId)
        {

            var projectindicatorreporttemplates = db.ProjectIndicatorReportTemplates.Include(p => p.IndicatorReportTemplates).Include(p => p.Projects);
            
            
            
            
            return View(projectindicatorreporttemplates.ToList());
        }

        //
        // GET: /ModMonitoring/ProjectIndicatorReportTemplate/Details/5

        public ViewResult Details(Guid projectIndicatorReportTemplateId)
        {
            ProjectIndicatorReportTemplate projectindicatorreporttemplate = db.ProjectIndicatorReportTemplates.Find(projectIndicatorReportTemplateId);
            return View(projectindicatorreporttemplate);
        }

        //
        // GET: /ModMonitoring/ProjectIndicatorReportTemplate/Create

        public ActionResult Create(Guid projectId)
        {
            ProjectIndicatorReportTemplate pir = new ProjectIndicatorReportTemplate();
            var project = db.Projects.Find(projectId);
            ViewBag.projectTitle = project.projectShortTitle;
           // ViewBag.indicatorReportTemplateId = new SelectList(db.IndicatorReportTemplates, "indicatorReportTemplateId", "indicatorReportTemplateName");
            ViewBag.projectId = projectId;
            pir.indicatorList = pir.getIndicatorsByProjectId(projectId);
           // if(pir.indicatorList.Count<1)
            pir.indicatorReportTemplateList = pir.getIndicatorReportTemplates(projectId);
            pir.projectId = projectId;
            bool authorised = usermanager.authorizeMeModule(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), projectId);
            ViewBag.authorised = authorised;
            return View(pir);
        }

        public List<IndicatorReportTemplate> getTemplates(Guid projectId)
        {
            List<IndicatorReportTemplate> pirt = db.IndicatorReportTemplates.ToList();
            List<ProjectIndicatorReportTemplate> projectList = (from p in db.ProjectIndicatorReportTemplates where p.projectId.Equals(projectId) select p).ToList();
            List<IndicatorReportTemplate> pirt2 = new List<IndicatorReportTemplate>();

            foreach (var item in projectList)
            {
                pirt2.AddRange((from ir in db.IndicatorReportTemplates where ir.indicatorReportTemplateId != item.indicatorReportTemplateId && ir.published == true select ir));
            }
            return pirt2.ToList();
        }
     
        //
        // POST: /ModMonitoring/ProjectIndicatorReportTemplate/Create

        [HttpPost]
        public ActionResult Create(ProjectIndicatorReportTemplate projectindicatorreporttemplate)
        {
            if (ModelState.IsValid)
            {
                projectindicatorreporttemplate.projectIndicatorReportTemplateId = Guid.NewGuid();
                db.ProjectIndicatorReportTemplates.Add(projectindicatorreporttemplate);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            ViewBag.indicatorReportTemplateId = new SelectList(db.IndicatorReportTemplates, "indicatorReportTemplateId", "indicatorReportTemplateName", projectindicatorreporttemplate.indicatorReportTemplateId);
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectindicatorreporttemplate.projectId);
            return View(projectindicatorreporttemplate);
        }

        public ActionResult Adopt(Guid indicatorReportTemplateId, Guid projectId)
        {
            bool authorised = usermanager.authorizeMeModule(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), projectId);
            if (authorised == false)
            {
                ProjectIndicatorReportTemplate projectindicatorreporttemplate = new ProjectIndicatorReportTemplate();
                string templateName = db.ProjectIndicatorReportTemplates.Where(pi => pi.projectId == projectId && pi.indicatorReportTemplateId == indicatorReportTemplateId).Select(pi => pi.IndicatorReportTemplates.indicatorReportTemplateName).FirstOrDefault();
                if (!String.IsNullOrEmpty(templateName))
                {
                    TempData["FailMessage"] = "Template Name [" + templateName + " ] has already been adopted in this project";
                    return RedirectToAction("Create", "ProjectIndicatorReportTemplate", new { projectId = projectId });
                }
                else
                    if (ModelState.IsValid)
                    {
                        //ProjectIndicatorReportTemplate projectindicatorreporttemplate = new ProjectIndicatorReportTemplate();
                        projectindicatorreporttemplate.projectIndicatorReportTemplateId = Guid.NewGuid();
                        projectindicatorreporttemplate.indicatorReportTemplateId = indicatorReportTemplateId;
                        projectindicatorreporttemplate.projectId = projectId;
                        db.ProjectIndicatorReportTemplates.Add(projectindicatorreporttemplate);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Template has been adopted successfully in this project";
                        return RedirectToAction("Create", "ProjectIndicatorReportTemplate", new { projectId = projectId });
                    }
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add Prpject Indicator Report Template";
                return RedirectToAction("Create", "ProjectIndicatorReportTemplate", new { projectId = projectId });
            }
            

      //      ViewBag.indicatorReportTemplateId = new SelectList(db.IndicatorReportTemplates, "indicatorReportTemplateId", "indicatorReportTemplateName", projectindicatorreporttemplate.indicatorReportTemplateId);
        //    ViewBag.Id = new SelectList(db.Projects, "Id", "projectTitle", projectindicatorreporttemplate.Id);
            return View();
        }

        public ActionResult ReportTemplateIndicators(Guid indicatorReportTemplateId)
        {
            var indicators = db.ReportTemplateIndicators.Where(i => i.indicatorReportTemplateId == indicatorReportTemplateId).ToList();
            return View(indicators);
        }

        public ActionResult RedirectToTarget(Guid projectIndicatorReportTemplateId)
        {
            var pir = db.ProjectIndicatorReportTemplates.Find(projectIndicatorReportTemplateId);
            
            var frequency = pir.IndicatorReportTemplates.reportingFrequency;
            if (frequency == "Annually")
            {
                var closed = db.AnnualTargets.Where(a => a.projectIndicatorReportTemplateId == projectIndicatorReportTemplateId && a.targetClosed==false).FirstOrDefault();
                if (closed !=null)
                {
                    TempData["FailMessage"] = "You must close the existing target first before adding another one";
                    return RedirectToAction("Create", "ProjectIndicatorReportTemplate", new { projectId = pir.projectId });
                }
                else
                {
                    return RedirectToAction("Create", "AnnualTarget", new { projectIndicatorReportTemplateId = projectIndicatorReportTemplateId });
                }
                
            }
            if (frequency == "Semi-Annually")
            {
                var closed = db.SemiAnnualTargets.Where(a => a.projectIndicatorReportTemplateId == projectIndicatorReportTemplateId && a.targetClosed == false).FirstOrDefault();
                if (closed != null)
                {
                    TempData["FailMessage"] = "You must close the existing target first before adding another one";
                    return RedirectToAction("Create", "ProjectIndicatorReportTemplate", new { projectId = pir.projectId });
                }
                else
                {
                    return RedirectToAction("Create", "SemiAnnualTarget", new { projectIndicatorReportTemplateId = projectIndicatorReportTemplateId });
                }
               
            }
            if (frequency == "Quarterly")
            {
                var closed = db.QuarterlyTargets.Where(a => a.projectIndicatorReportTemplateId == projectIndicatorReportTemplateId && a.targetClosed == false).FirstOrDefault();
                if (closed != null)
                {
                    TempData["FailMessage"] = "You must close the existing target first before adding another one";
                    return RedirectToAction("Create", "ProjectIndicatorReportTemplate", new { projectId = pir.projectId });
                }
                else
                {
                    return RedirectToAction("Create", "QuarterlyTarget", new { projectIndicatorReportTemplateId = projectIndicatorReportTemplateId });
                }
                
            }
            if (frequency == "Monthly")
            {
               /*var closed = db.MonthlyTargets.Where(a => a.projectIndicatorReportTemplateId == projectIndicatorReportTemplateId && a.targetClosed == false).FirstOrDefault();
                if (closed != null)
                {
                    TempData["FailMessage"] = "You must close the existing target first before adding another one";
                    return RedirectToAction("Create", "ProjectIndicatorReportTemplate", new { Id = pir.Id });
                }
                else
                { */
                    return RedirectToAction("Create", "MonthlyTarget", new { projectIndicatorReportTemplateId = projectIndicatorReportTemplateId });
                
                
            }
            if (frequency == "Weekly")
            {
                var closed = db.WeeklyTargets.Where(a => a.projectIndicatorReportTemplateId == projectIndicatorReportTemplateId && a.targetClosed == false).FirstOrDefault();
                if (closed != null)
                {
                    TempData["FailMessage"] = "You must close the existing target first before adding another one";
                    return RedirectToAction("Create", "ProjectIndicatorReportTemplate", new { projectId = pir.projectId });
                }
                else
                {
                    return RedirectToAction("Create", "WeeklyTarget", new { projectIndicatorReportTemplateId = projectIndicatorReportTemplateId });
                }
                
            }
            return View(pir);
        }
      /*  public JsonResult GetIndicatorReportTemplates()
        {
            var plist = db.ProjectIndicatorReportTemplates.Select(p=>p.indicatorReportTemplateId);
            var list=db.IndicatorReportTemplates.Where(irt=>irt.indicatorReportTemplateId)
            
            //var list=db.ind
       
        }*/
        
        //
        // GET: /ModMonitoring/ProjectIndicatorReportTemplate/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectIndicatorReportTemplate projectindicatorreporttemplate = db.ProjectIndicatorReportTemplates.Find(id);
            ViewBag.indicatorReportTemplateId = new SelectList(db.IndicatorReportTemplates, "indicatorReportTemplateId", "indicatorReportTemplateName", projectindicatorreporttemplate.indicatorReportTemplateId);
            ViewBag.projectId = projectindicatorreporttemplate.projectId;
            return View(projectindicatorreporttemplate);
        }

        //
        // POST: /ModMonitoring/ProjectIndicatorReportTemplate/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectIndicatorReportTemplate projectindicatorreporttemplate)
        {
            if (ModelState.IsValid)
            {
                db.Entry(projectindicatorreporttemplate).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.indicatorReportTemplateId = new SelectList(db.IndicatorReportTemplates, "indicatorReportTemplateId", "indicatorReportTemplateName", projectindicatorreporttemplate.indicatorReportTemplateId);
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectTitle", projectindicatorreporttemplate.projectId);
            return View(projectindicatorreporttemplate);
        }

        //
        // GET: /ModMonitoring/ProjectIndicatorReportTemplate/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeMeModule(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), id);
            if (authorised == true)
            {
                ProjectIndicatorReportTemplate projectindicatorreporttemplate = db.ProjectIndicatorReportTemplates.Find(id);
                return View(projectindicatorreporttemplate);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete Project Indicator Report Template";
                return View();
            }
           
        }

        //
        // POST: /ModMonitoring/ProjectIndicatorReportTemplate/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectIndicatorReportTemplate projectindicatorreporttemplate = db.ProjectIndicatorReportTemplates.Find(id);
            db.ProjectIndicatorReportTemplates.Remove(projectindicatorreporttemplate);
            db.SaveChanges();
            return RedirectToAction("Create", "ProjectIndicatorReportTemplate", new { projectId = projectindicatorreporttemplate.projectId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}