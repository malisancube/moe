using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModMonitoring.Models.Targets;
using Aims.Models;

namespace Aims.Areas.ModMonitoring.Controllers
{ 
    public class WeeklyTargetController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModMonitoring/WeeklyTaget/

        public ViewResult Index(Guid ? projectIndicatorReportTemplateId)
        {
            var weeklytargets = db.WeeklyTargets.Include(w => w.ProjectIndicatorReportTemplate);
            if (projectIndicatorReportTemplateId != null)
            {
                weeklytargets = db.WeeklyTargets.Where(w=>w.projectIndicatorReportTemplateId==projectIndicatorReportTemplateId).Include(w => w.ProjectIndicatorReportTemplate);
            }
            ViewBag.templateName = db.ProjectIndicatorReportTemplates.Where(pir => pir.projectIndicatorReportTemplateId == projectIndicatorReportTemplateId).Select(pir => pir.IndicatorReportTemplates.indicatorReportTemplateName).FirstOrDefault();
            return View(weeklytargets.ToList());
        }

        //
        // GET: /ModMonitoring/WeeklyTaget/Details/5

        public ViewResult Details(Guid id)
        {
            WeeklyTarget weeklytarget = db.WeeklyTargets.Find(id);
            return View(weeklytarget);
        }

        //
        // GET: /ModMonitoring/WeeklyTaget/Create

        public ActionResult Create(Guid projectIndicatorReportTemplateId)
        {
            var pir = db.ProjectIndicatorReportTemplates.Find(projectIndicatorReportTemplateId);
            ViewBag.projectTitle = pir.Projects.projectLongTitle;
            ViewBag.projectId = pir.Projects.Id;
            ViewBag.projectIndicatorReportTemplateId = projectIndicatorReportTemplateId;
            return View();
        } 

        //
        // POST: /ModMonitoring/WeeklyTaget/Create

        [HttpPost]
        public ActionResult Create(WeeklyTarget weeklytarget)
        {
            if (ModelState.IsValid)
            {
                weeklytarget.weeklyTargetId = Guid.NewGuid();
                db.WeeklyTargets.Add(weeklytarget);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            ViewBag.projectIndicatorReportTemplateId = new SelectList(db.ProjectIndicatorReportTemplates, "projectIndicatorReportTemplateId", "projectIndicatorReportTemplateId", weeklytarget.projectIndicatorReportTemplateId);
            return View(weeklytarget);
        }
        
        //
        // GET: /ModMonitoring/WeeklyTaget/Edit/5

        public ActionResult Edit(Guid id, Guid projectIndicatorReportTemplateId)
        {
            WeeklyTarget weeklytarget = db.WeeklyTargets.Find(id);
            var pir = db.ProjectIndicatorReportTemplates.Find(projectIndicatorReportTemplateId);
            ViewBag.projectTitle = pir.Projects.projectLongTitle;
            ViewBag.projectId = pir.Projects.Id;
            ViewBag.projectIndicatorReportTemplateId = projectIndicatorReportTemplateId;
            return View(weeklytarget);
        }

        //
        // POST: /ModMonitoring/WeeklyTaget/Edit/5

        [HttpPost]
        public ActionResult Edit(WeeklyTarget weeklytarget)
        {
            if (ModelState.IsValid)
            {
                db.Entry(weeklytarget).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.projectIndicatorReportTemplateId = new SelectList(db.ProjectIndicatorReportTemplates, "projectIndicatorReportTemplateId", "projectIndicatorReportTemplateId", weeklytarget.projectIndicatorReportTemplateId);
            return View(weeklytarget);
        }
        public ActionResult CloseTarget(Guid weeklyTargetId, Guid projectIndicatorReportTemplateId)
        {
            WeeklyTarget weeklytarget = db.WeeklyTargets.Find(weeklyTargetId);
            weeklytarget.targetClosed = true;
            db.Entry(weeklytarget).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index", "WeeklyTarget", new { projectIndicatorReportTemplateId = projectIndicatorReportTemplateId });
        }
        public ActionResult OpenTarget(Guid weeklyTargetId, Guid projectIndicatorReportTemplateId)
        {
            WeeklyTarget weeklytarget = db.WeeklyTargets.Find(weeklyTargetId);
            weeklytarget.targetClosed = false;
            db.Entry(weeklytarget).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index", "WeeklyTarget", new { projectIndicatorReportTemplateId = projectIndicatorReportTemplateId });
        }

        //
        // GET: /ModMonitoring/WeeklyTaget/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            WeeklyTarget weeklytarget = db.WeeklyTargets.Find(id);
            return View(weeklytarget);
        }

        //
        // POST: /ModMonitoring/WeeklyTaget/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            WeeklyTarget weeklytarget = db.WeeklyTargets.Find(id);
            db.WeeklyTargets.Remove(weeklytarget);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}