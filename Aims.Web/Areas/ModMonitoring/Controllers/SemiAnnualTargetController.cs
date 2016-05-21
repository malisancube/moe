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
    public class SemiAnnualTargetController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModMonitoring/SemiAnnualTarget/

        public ViewResult Index(Guid ? projectIndicatorReportTemplateId)
        {
            var semiannualtargets = db.SemiAnnualTargets.Include(s => s.ProjectIndicatorReportTemplate).Include(s => s.FinancialYears);
            if (projectIndicatorReportTemplateId != null)
            {
                semiannualtargets = db.SemiAnnualTargets.Where(a => a.projectIndicatorReportTemplateId == projectIndicatorReportTemplateId).Include(a => a.ProjectIndicatorReportTemplate).Include(s => s.FinancialYears);
            }
            ViewBag.templateName = db.ProjectIndicatorReportTemplates.Where(pir => pir.projectIndicatorReportTemplateId == projectIndicatorReportTemplateId).Select(pir => pir.IndicatorReportTemplates.indicatorReportTemplateName).FirstOrDefault();
            return View(semiannualtargets.ToList());
        }

        //
        // GET: /ModMonitoring/SemiAnnualTarget/Details/5

        public ViewResult Details(Guid id)
        {
            SemiAnnualTarget semiannualtarget = db.SemiAnnualTargets.Find(id);
            return View(semiannualtarget);
        }

        //
        // GET: /ModMonitoring/SemiAnnualTarget/Create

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
        // POST: /ModMonitoring/SemiAnnualTarget/Create

        [HttpPost]
        public ActionResult Create(SemiAnnualTarget semiannualtarget)
        {
            if (ModelState.IsValid)
            {
                semiannualtarget.semiAnnualTargetId = Guid.NewGuid();
                db.SemiAnnualTargets.Add(semiannualtarget);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            ViewBag.projectIndicatorReportTemplateId = new SelectList(db.ProjectIndicatorReportTemplates, "projectIndicatorReportTemplateId", "projectIndicatorReportTemplateId", semiannualtarget.projectIndicatorReportTemplateId);
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName", semiannualtarget.fincancialYearId);
            return View(semiannualtarget);
        }
        
        //
        // GET: /ModMonitoring/SemiAnnualTarget/Edit/5

        public ActionResult Edit(Guid id, Guid projectIndicatorReportTemplateId)
        {
            SemiAnnualTarget semiannualtarget = db.SemiAnnualTargets.Find(id);
            var pir = db.ProjectIndicatorReportTemplates.Find(projectIndicatorReportTemplateId);
            ViewBag.projectTitle = pir.Projects.projectLongTitle;
            ViewBag.projectId = pir.Projects.Id;
            ViewBag.projectIndicatorReportTemplateId = projectIndicatorReportTemplateId;
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName");
            ViewBag.projectIndicatorReportTemplateId = projectIndicatorReportTemplateId;
            return View(semiannualtarget);
        }

        //
        // POST: /ModMonitoring/SemiAnnualTarget/Edit/5

        [HttpPost]
        public ActionResult Edit(SemiAnnualTarget semiannualtarget)
        {
            if (ModelState.IsValid)
            {
                db.Entry(semiannualtarget).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.projectIndicatorReportTemplateId = new SelectList(db.ProjectIndicatorReportTemplates, "projectIndicatorReportTemplateId", "projectIndicatorReportTemplateId", semiannualtarget.projectIndicatorReportTemplateId);
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName", semiannualtarget.fincancialYearId);
            return View(semiannualtarget);
        }
        public ActionResult CloseTarget(Guid semiAnnualTargetId, Guid projectIndicatorReportTemplateId)
        {
            SemiAnnualTarget semiannualtarget = db.SemiAnnualTargets.Find(semiAnnualTargetId);
            semiannualtarget.targetClosed = true;
            db.Entry(semiannualtarget).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index", "SemiAnnualTarget", new { projectIndicatorReportTemplateId = projectIndicatorReportTemplateId });
        }
        public ActionResult OpenTarget(Guid semiAnnualTargetId, Guid projectIndicatorReportTemplateId)
        {
            SemiAnnualTarget semiannualtarget = db.SemiAnnualTargets.Find(semiAnnualTargetId);
            semiannualtarget.targetClosed = false;
            db.Entry(semiannualtarget).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index", "SemiAnnualTarget", new { projectIndicatorReportTemplateId = projectIndicatorReportTemplateId });
        }
        //
        // GET: /ModMonitoring/SemiAnnualTarget/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            SemiAnnualTarget semiannualtarget = db.SemiAnnualTargets.Find(id);
            return View(semiannualtarget);
        }

        //
        // POST: /ModMonitoring/SemiAnnualTarget/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            SemiAnnualTarget semiannualtarget = db.SemiAnnualTargets.Find(id);
            db.SemiAnnualTargets.Remove(semiannualtarget);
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