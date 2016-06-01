using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using Aims.Areas.ModMonitoring.ViewModel;

namespace Aims.Areas.ModIndicator.Controllers
{
    public class ProjectIndicatorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private IndicatorUtility indicatorUtility = new IndicatorUtility();  
        //
        // GET: /ModIndicator/ProjectIndicator/

        public ActionResult Index(Guid projectId)
        {
            List<ProjectIndicator> projectindicators= new List<ProjectIndicator>();

            projectindicators = indicatorUtility.getProjectIndicators(projectId);
            ViewBag.projectId = projectId;
            return View(projectindicators);
        }

        //
        // GET: /ModIndicator/ProjectIndicator/Details/5

        public ActionResult Details(Guid id)
        {
            ProjectIndicator projectindicator = db.ProjectIndicators.Find(id);
            if (projectindicator == null)
            {
                return HttpNotFound();
            }
            return View(projectindicator);
        }

        //
        // GET: /ModIndicator/ProjectIndicator/Create

        public ActionResult Create(Guid projectId)
        {
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName");
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName");
            ViewBag.projectId = projectId;//new SelectList(db.Projects.Where(p=>p.Id.Equals(Id)), "Id", "projectShortTitle");
            ViewBag.project = db.Projects.Find(projectId);
            ViewBag.projectTitle = db.Projects.Find(projectId).projectShortTitle;
            ViewBag.aggregatorId = new SelectList(db.Aggregators, "Id", "aggregatorDescription");
            return View();
        }


        public JsonResult LoadIndicators(string term)
        {
            var indicatorlist = (from i in db.Indicators where i.indicatorName.ToLower().Contains(term.ToLower()) || i.indicatorDescription.Contains(term) select new { indicatorName = i.indicatorName, indicatorId = i.Id }).Distinct().ToList();
            return Json(indicatorlist, JsonRequestBehavior.AllowGet);
        }
        //
        // POST: /ModIndicator/ProjectIndicator/Create

        [HttpPost]
        public ActionResult Create( string indicatorName, Guid projectId, Guid indicatorTypeId, Guid aggregatorId, bool cumulative=false, bool reducing=false)
        {
            ProjectIndicator projectindicator=new ProjectIndicator();
            string iname=db.Indicators.Where(i=>i.indicatorName==indicatorName).Select(i=>i.indicatorName).FirstOrDefault();
            if(iname!=null)
            {
            projectindicator=db.ProjectIndicators.Where(p=>p.Indicators.indicatorName==iname&&p.projectId.Equals(projectId)).FirstOrDefault();
                if(projectindicator!=null)
                {
                        TempData["FailMessage"] = "Failed!! Indicator Name [" + iname + "] already Exists for this Project";
                    return RedirectToAction("Create", "ProjectIndicator", new { projectId = projectId });
                }
                else if (projectindicator==null)
                {
                    Indicator indicator = new Indicator();
                    indicator = db.Indicators.Where(i => i.indicatorName == indicatorName).FirstOrDefault();
                    projectindicator = new ProjectIndicator();
                        projectindicator.Id=Guid.NewGuid();
                        projectindicator.projectId=projectId;
                        projectindicator.indicatorId = indicator.Id;
                        projectindicator.indicatorTypeId=indicatorTypeId;
                        projectindicator.aggregatorId=aggregatorId;
                    projectindicator.cumulative = cumulative;
                    projectindicator.reducing = reducing;
                        db.ProjectIndicators.Add(projectindicator);
                        
                        db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Indicator Added Succesfully to the template";
                    return RedirectToAction("ProjectIndicatorList", "Indicator", new { projectId = projectId});
                }
            }
            else if(iname==null)
            {
             TempData["FailMessage"] = "Sorry, either the indicator you typed does not exist or you have mistyped the name.  Kindly check again";

                    return RedirectToAction("Create", "ProjectIndicator", new { projectId = projectId });
               
            }
                        
          
          //  ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", reporttemplateindicator.indicatorTypeId);
           // ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", reporttemplateindicator.indicatorId);
           // ViewBag.indicatorReportTemplateId = new SelectList(db.IndicatorReportTemplates, "indicatorReportTemplateId", "indicatorReportTemplateName", reporttemplateindicator.indicatorReportTemplateId);
            return View(projectindicator);
        }


           //if (ModelState.IsValid)
            //{
            //    projectindicator.projectIndicatorId = Guid.NewGuid();
            //    db.ProjectIndicators.Add(projectindicator);
            //    db.SaveChanges();
            //    return RedirectToAction("Index", "ProjectIndicator", new { Id=projectindicator.Id});
            //}

            //ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", projectindicator.indicatorId);
            //ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", projectindicator.indicatorTypeId);
            //ViewBag.Id = new SelectList(db.Projects, "Id", "projectShortTitle", projectindicator.Id);
            //ViewBag.aggregatorId = new SelectList(db.Aggregators, "aggregatorId", "aggregatorDescription", projectindicator.aggregatorId);
            //return View(projectindicator);
        

        //
        // GET: /ModIndicator/ProjectIndicator/Edit/5

        public ActionResult Edit(Guid id)
        {
            ProjectIndicator projectindicator = db.ProjectIndicators.Find(id);
            if (projectindicator == null)
            {
                return HttpNotFound();
            }
            ViewBag.indicatorId = new SelectList(db.Indicators.Where(i=>i.Id.Equals(projectindicator.indicatorId)), "indicatorId", "indicatorName", projectindicator.indicatorId);
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", projectindicator.indicatorTypeId);
            ViewBag.projectId = new SelectList(db.Projects.Where(p=>p.Id.Equals(projectindicator.projectId)), "Id", "projectShortTitle", projectindicator.projectId);
            ViewBag.aggregatorId = new SelectList(db.Aggregators, "aggregatorId", "aggregatorDescription", projectindicator.aggregatorId);
            return View(projectindicator);
        }

        //
        // POST: /ModIndicator/ProjectIndicator/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectIndicator projectindicator)
        {
            if (ModelState.IsValid)
            {
                db.Entry(projectindicator).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("ProjectIndicatorList", "Indicator", new { projectId = projectindicator.projectId});
            }
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", projectindicator.indicatorId);
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", projectindicator.indicatorTypeId);
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle", projectindicator.projectId);
            ViewBag.aggregatorId = new SelectList(db.Aggregators, "aggregatorId", "aggregatorDescription", projectindicator.aggregatorId);
            return View(projectindicator);
        }

        //
        // GET: /ModIndicator/ProjectIndicator/Delete/5

        public ActionResult Delete(Guid id)
        {
            ProjectIndicator projectindicator = db.ProjectIndicators.Find(id);
            if (projectindicator == null)
            {
                return HttpNotFound();
            }
            return View(projectindicator);
        }

        //
        // POST: /ModIndicator/ProjectIndicator/Delete/5

        [HttpPost, ActionName("Delete")]
       
        public ActionResult DeleteConfirmed(Guid id)
        {
            ProjectIndicator projectindicator = db.ProjectIndicators.Find(id);
            db.ProjectIndicators.Remove(projectindicator);
            db.SaveChanges();
            return RedirectToAction("Index", "ProjectIndicator", new { projectId = projectindicator.projectId }); 
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}