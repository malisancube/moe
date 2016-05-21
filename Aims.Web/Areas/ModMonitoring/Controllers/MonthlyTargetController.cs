using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModMonitoring.Models.Targets;
using Aims.Models;
using Aims.Areas.ModMonitoring.ViewModel;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.ProjectReportTool;


namespace Aims.Areas.ModMonitoring.Controllers
{
    public class MonthlyTargetController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModMonitoring/MonthlyTarget/

        public ActionResult Index(Guid projectId, Guid fincancialYearId)
        {
           List<MonthlyTarget> mt = db.MonthlyTargets.Where(m => m.projectId.Equals(projectId)&& m.fincancialYearId==fincancialYearId).ToList();
           ViewBag.projectId = projectId;
           ViewBag.fincancialYearId = fincancialYearId;
           ViewBag.ProjectTitle = db.Projects.Find(projectId).projectShortTitle;
           ViewBag.financialYearName = db.FinancialYears.Find(fincancialYearId).financialYearName;
           foreach (var item in mt)
           {
               item.Indicators = new List<Indicator>();
               Indicator id = new Indicator();
               item.Projects = db.Projects.Find(projectId);
               id = db.Indicators.Find(item.indicatorId);
               item.Indicators.Add(id);
           }
            

           return View(mt);
        }

        //
        // GET: /ModMonitoring/MonthlyTarget/Details/5

        public ActionResult Details(Guid id )
        {
            MonthlyTarget monthlytarget = db.MonthlyTargets.Find(id);
            if (monthlytarget == null)
            {
                return HttpNotFound();
            }
            return View(monthlytarget);
        }

        //
        // GET: /ModMonitoring/MonthlyTarget/Create

        public ActionResult Create(Guid projectId, Guid fincancialYearId)
        {

            IndicatorMonthlyActual ima = new IndicatorMonthlyActual();
            ima.Indicators = ima.getProjectIndicators(projectId);
            ima.projectTemplates = ima.getProjectTemplates(projectId);
            ViewBag.fincancialYearId = fincancialYearId;
            ViewBag.financialYearName = db.FinancialYears.Find(fincancialYearId).financialYearName;
            ViewBag.ProjectTitle = db.Projects.Find(projectId).projectShortTitle;
            MonthlyTarget mt = new MonthlyTarget();
            mt.Indicators = new List<Indicator>();
            mt.Projects = db.Projects.Find(projectId);
            mt.projectId = projectId;
            mt.Indicators.AddRange(ima.Indicators);
            IndicatorUtility ui = new IndicatorUtility();
            List<ProjectIndicator> projectIndicators = new List<ProjectIndicator>();
            projectIndicators = ui.getProjectIndicators(projectId);
            foreach (var item in projectIndicators)
            {
                if (!mt.Indicators.Contains(item.Indicators))
                {
                    mt.Indicators.Add(item.Indicators);
                }
            }
            //string pname = db.ProjectIndicatorReportTemplates.Where(p => p.Id == Id).Select(p => p.Projects.projectShortTitle).FirstOrDefault();


            if (mt.Indicators.Count()<=0)
            {
                TempData["NoTemplate"] = "There are no indicators available for this project.  Please adopt an indicator template";
                ViewBag.noIndicatorTemplates = "There are no indicator templates selected.  Please adopt an indicator template";
            }
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName");
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle");
            return View(mt);
        }

        //
        // POST: /ModMonitoring/MonthlyTarget/Create

        [HttpPost]
        public ActionResult Create(List<MonthlyTarget> monthlytarget, Guid fincancialYearId,Guid projectId)
        {
      
       if (ModelState.IsValid)
            {
                foreach(MonthlyTarget mt in monthlytarget)
                {
                    if (!(mt.October.Equals(null) && mt.November.Equals(null) && mt.December.Equals(null) && mt.January.Equals(null) && mt.February.Equals(null) && mt.February.Equals(null) && mt.March.Equals(null) && mt.April.Equals(null) && mt.May.Equals(null) && mt.June.Equals(null) && mt.July.Equals(null) && mt.August.Equals(null) && mt.September.Equals(null)))
                    {
                        mt.monthlyTargetId = Guid.NewGuid();
                        mt.fincancialYearId = fincancialYearId;
                        db.MonthlyTargets.Add(mt);
                        db.SaveChanges();
                    }
               }
                return RedirectToAction("Index", "MonthlyTarget", new { projectId = projectId, fincancialYearId = fincancialYearId });
            }

            //ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName", monthlytarget.fincancialYearId);
         // ViewBag.Id = new SelectList(db.Projects, "Id", "projectShortTitle", monthlytarget.Id);
            return View(monthlytarget);
        }

        //
        // GET: /ModMonitoring/MonthlyTarget/Edit/5

        public ActionResult Edit(Guid projectId, Guid fincancialYearId)
        {
            List<MonthlyTarget> mt = db.MonthlyTargets.Where(m => m.projectId.Equals(projectId) && m.fincancialYearId == fincancialYearId).ToList();
            ViewBag.projectId = projectId;
            ViewBag.fincancialYearId = fincancialYearId;
            ViewBag.ProjectTitle = db.Projects.Find(projectId).projectShortTitle;
            ViewBag.financialYearName = db.FinancialYears.Find(fincancialYearId).financialYearName;
            foreach (var item in mt)
            {
                item.Indicators = new List<Indicator>();
                Indicator id = new Indicator();
                item.Projects = db.Projects.Find(projectId);
                id = db.Indicators.Find(item.indicatorId);
                item.Indicators.Add(id);
            }
  
            return View(mt);
        }

        //
        // POST: /ModMonitoring/MonthlyTarget/Edit/5

        [HttpPost]
        public ActionResult Edit(List<MonthlyTarget> monthlytarget, Guid projectId, Guid fincancialYearId)
        {
            if (ModelState.IsValid)
            {
                foreach (MonthlyTarget mt in monthlytarget)
                {

                    db.Entry(mt).State = EntityState.Modified;
                    db.SaveChanges();
                }

                return RedirectToAction("Index", "MonthlyTarget", new { projectId = projectId, fincancialYearId = fincancialYearId });
            }
            //ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName", monthlytarget.fincancialYearId);
           // ViewBag.Id = new SelectList(db.Projects, "Id", "projectShortTitle", monthlytarget.Id);
            return View(monthlytarget);
        }

        //
        // GET: /ModMonitoring/MonthlyTarget/Delete/5

        public ActionResult Delete(Guid id )
        {
            MonthlyTarget monthlytarget = db.MonthlyTargets.Find(id);
            if (monthlytarget == null)
            {
                return HttpNotFound();
            }
            return View(monthlytarget);
        }

        //
        // POST: /ModMonitoring/MonthlyTarget/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            MonthlyTarget monthlytarget = db.MonthlyTargets.Find(id);
            db.MonthlyTargets.Remove(monthlytarget);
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