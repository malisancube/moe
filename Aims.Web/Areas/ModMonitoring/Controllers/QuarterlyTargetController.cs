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
    public class QuarterlyTargetController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModMonitoring/QuarterlyTarget/

        public ViewResult Index(Guid ? projectIndicatorReportTemplateId)
        {
            var quarterlytargets = db.QuarterlyTargets.Include(q => q.FinancialYears).Include(q => q.ProjectIndicatorReportTemplate);
            if (projectIndicatorReportTemplateId != null)
            {
                 quarterlytargets = db.QuarterlyTargets.Where(q=>q.projectIndicatorReportTemplateId==projectIndicatorReportTemplateId).Include(q => q.FinancialYears).Include(q => q.ProjectIndicatorReportTemplate);
            }
            ViewBag.templateName = db.ProjectIndicatorReportTemplates.Where(pir => pir.projectIndicatorReportTemplateId == projectIndicatorReportTemplateId).Select(pir => pir.IndicatorReportTemplates.indicatorReportTemplateName).FirstOrDefault();
            return View(quarterlytargets.ToList());
        }

        //
        // GET: /ModMonitoring/QuarterlyTarget/Details/5

        public ViewResult Details(Guid id)
        {
            QuarterlyTarget quarterlytarget = db.QuarterlyTargets.Find(id);
            return View(quarterlytarget);
        }

        //
        // GET: /ModMonitoring/QuarterlyTarget/Create

        public ActionResult Create(Guid projectIndicatorReportTemplateId)
        {
            var pir = db.ProjectIndicatorReportTemplates.Find(projectIndicatorReportTemplateId);
            ViewBag.projectTitle = pir.Projects.projectLongTitle;
            ViewBag.projectId = pir.Projects.Id;
            ViewBag.projectIndicatorReportTemplateId = projectIndicatorReportTemplateId;
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName");
            return View();
        } 

        //
        // POST: /ModMonitoring/QuarterlyTarget/Create

        [HttpPost]
        public ActionResult Create(QuarterlyTarget quarterlytarget)
        {
            if (ModelState.IsValid)
            {
                quarterlytarget.quarterlyTargetId = Guid.NewGuid();
                db.QuarterlyTargets.Add(quarterlytarget);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName", quarterlytarget.fincancialYearId);
            ViewBag.projectIndicatorReportTemplateId = new SelectList(db.ProjectIndicatorReportTemplates, "projectIndicatorReportTemplateId", "projectIndicatorReportTemplateId", quarterlytarget.projectIndicatorReportTemplateId);
            return View(quarterlytarget);
        }
        
        //
        // GET: /ModMonitoring/QuarterlyTarget/Edit/5

        public ActionResult Edit(Guid quarterlyTargetId, Guid projectIndicatorReportTemplateId)
        {
            QuarterlyTarget quarterlytarget = db.QuarterlyTargets.Find(quarterlyTargetId);
            var pir = db.ProjectIndicatorReportTemplates.Find(projectIndicatorReportTemplateId);
            ViewBag.projectTitle = pir.Projects.projectLongTitle;
            ViewBag.projectId = pir.Projects.Id;
            ViewBag.projectIndicatorReportTemplateId = projectIndicatorReportTemplateId;
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName");
            return View(quarterlytarget);
        }

        //
        // POST: /ModMonitoring/QuarterlyTarget/Edit/5

        [HttpPost]
        public ActionResult Edit(QuarterlyTarget quarterlytarget)
        {
            if (ModelState.IsValid)
            {
                db.Entry(quarterlytarget).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName", quarterlytarget.fincancialYearId);
            ViewBag.projectIndicatorReportTemplateId = new SelectList(db.ProjectIndicatorReportTemplates, "projectIndicatorReportTemplateId", "projectIndicatorReportTemplateId", quarterlytarget.projectIndicatorReportTemplateId);
            return View(quarterlytarget);
        }
        public ActionResult CloseTarget(Guid quarterlyTargetId, Guid projectIndicatorReportTemplateId)
        {
            QuarterlyTarget quarterlytarget = db.QuarterlyTargets.Find(quarterlyTargetId);
            quarterlytarget.targetClosed = true;
            db.Entry(quarterlytarget).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index", "QuarterlyTarget", new { projectIndicatorReportTemplateId = projectIndicatorReportTemplateId });
        }
        public ActionResult OpenTarget(Guid quarterlyTargetId, Guid projectIndicatorReportTemplateId)
        {
            QuarterlyTarget quarterlytarget = db.QuarterlyTargets.Find(quarterlyTargetId);
            quarterlytarget.targetClosed = false;
            db.Entry(quarterlytarget).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index", "QuarterlyTarget", new { projectIndicatorReportTemplateId = projectIndicatorReportTemplateId });
        }
        //
        // GET: /ModMonitoring/QuarterlyTarget/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            QuarterlyTarget quarterlytarget = db.QuarterlyTargets.Find(id);
            return View(quarterlytarget);
        }

        //
        // POST: /ModMonitoring/QuarterlyTarget/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            QuarterlyTarget quarterlytarget = db.QuarterlyTargets.Find(id);
            db.QuarterlyTargets.Remove(quarterlytarget);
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