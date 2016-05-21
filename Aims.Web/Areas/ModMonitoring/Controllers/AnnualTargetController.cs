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
    public class AnnualTargetController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModMonitoring/AnnualTarget/

        public ViewResult Index(Guid ? projectIndicatorReportTemplateId)
        {
            var annualtargets = db.AnnualTargets.Include(a => a.ProjectIndicatorReportTemplate);
            if (projectIndicatorReportTemplateId != null)
            {
                 annualtargets = db.AnnualTargets.Where(a => a.projectIndicatorReportTemplateId == projectIndicatorReportTemplateId).Include(a => a.ProjectIndicatorReportTemplate);
            }
            ViewBag.templateName = db.ProjectIndicatorReportTemplates.Where(pir => pir.projectIndicatorReportTemplateId == projectIndicatorReportTemplateId).Select(pir => pir.IndicatorReportTemplates.indicatorReportTemplateName).FirstOrDefault();
            return View(annualtargets.ToList());
        }

        //
        // GET: /ModMonitoring/AnnualTarget/Details/5

        public ViewResult Details(Guid id)
        {
            AnnualTarget annualtarget = db.AnnualTargets.Find(id);
            return View(annualtarget);
        }

        //
        // GET: /ModMonitoring/AnnualTarget/Create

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
        // POST: /ModMonitoring/AnnualTarget/Create

        [HttpPost]
        public ActionResult Create(AnnualTarget annualtarget)
        {
            if (ModelState.IsValid)
            {
                annualtarget.annualTargetId = Guid.NewGuid();
                db.AnnualTargets.Add(annualtarget);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            ViewBag.projectIndicatorReportTemplateId = new SelectList(db.ProjectIndicatorReportTemplates, "projectIndicatorReportTemplateId", "projectIndicatorReportTemplateId", annualtarget.projectIndicatorReportTemplateId);
            return View(annualtarget);
        }
        
        //
        // GET: /ModMonitoring/AnnualTarget/Edit/5
 
        public ActionResult Edit(Guid id, Guid projectIndicatorReportTemplateId)
        {
            AnnualTarget annualtarget = db.AnnualTargets.Find(id);
            var pir = db.ProjectIndicatorReportTemplates.Find(projectIndicatorReportTemplateId);
            ViewBag.projectTitle = pir.Projects.projectLongTitle;
            ViewBag.projectId = pir.Projects.Id;
            ViewBag.projectIndicatorReportTemplateId = projectIndicatorReportTemplateId;
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName");
            ViewBag.projectIndicatorReportTemplateId = projectIndicatorReportTemplateId;
            return View(annualtarget);
        }

        //
        // POST: /ModMonitoring/AnnualTarget/Edit/5

        [HttpPost]
        public ActionResult Edit(AnnualTarget annualtarget)
        {
            if (ModelState.IsValid)
            {
                db.Entry(annualtarget).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.projectIndicatorReportTemplateId = new SelectList(db.ProjectIndicatorReportTemplates, "projectIndicatorReportTemplateId", "projectIndicatorReportTemplateId", annualtarget.projectIndicatorReportTemplateId);
            return View(annualtarget);
        }

        public ActionResult CloseTarget(Guid annualTargetId, Guid projectIndicatorReportTemplateId)
        {
            AnnualTarget annualtarget = db.AnnualTargets.Find(annualTargetId);
            annualtarget.targetClosed = true;
            db.Entry(annualtarget).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index", "AnnualTarget", new { projectIndicatorReportTemplateId = projectIndicatorReportTemplateId });
        }
        public ActionResult OpenTarget(Guid annualTargetId, Guid projectIndicatorReportTemplateId)
        {
            AnnualTarget annualtarget = db.AnnualTargets.Find(annualTargetId);
            annualtarget.targetClosed = false;
            db.Entry(annualtarget).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index", "AnnualTarget", new { projectIndicatorReportTemplateId = projectIndicatorReportTemplateId });
        }

        //
        // GET: /ModMonitoring/AnnualTarget/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            AnnualTarget annualtarget = db.AnnualTargets.Find(id);
            return View(annualtarget);
        }

        //
        // POST: /ModMonitoring/AnnualTarget/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            AnnualTarget annualtarget = db.AnnualTargets.Find(id);
            db.AnnualTargets.Remove(annualtarget);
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