using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModMonitoring.Models.Actuals;
using Aims.Models;
using Aims.Areas.ModMonitoring.ViewModel;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModMonitoring.Models.Targets;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.ViewModel;
using System.Web.UI;

namespace Aims.Areas.ModMonitoring.Controllers
{
    public class MonthlyActualController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        
        //
        // GET: /ModMonitoring/MonthlyActual/

        public ActionResult Index(Guid projectId, Guid? financialYearId)
        {
            return View();
        }

        //
        // GET: /ModMonitoring/MonthlyActual/Details/5

        public ActionResult Details(Guid id)
        {
            MonthlyActual monthlyactual = db.MonthlyActuals.Find(id);
            if (monthlyactual == null)
            {
                return HttpNotFound();
            }
            return View(monthlyactual);
        }

        //
        // GET: /ModMonitoring/MonthlyActual/Create

        
        public ActionResult singleMonthCreate(Guid projectId, Guid financialYearId)
        {

            IndicatorMonthlyActual ima = new IndicatorMonthlyActual();
            ima.Indicators = ima.getProjectIndicators(projectId);
            ima.project = db.Projects.Find(projectId);
           // ima.MonthlyTargets = ima.getProjectMonthlyTargets(Id);
            ima.financialYearId = financialYearId;
            ima.projectId = projectId;
            ima.financialYear = db.FinancialYears.Find(financialYearId);
            ima.MonthlyActuals = ima.getMonthlyActuals(projectId, financialYearId);
           

            return View(ima);
        }

        public ActionResult dataSet(Guid projectId, Guid financialYearId)
        {
            IndicatorActualSet ias = new IndicatorActualSet();
            List<IndicatorActualSet> s = new List<IndicatorActualSet>();
            s = ias.getIndicatorActualSetByProjectFy(projectId, financialYearId);
            return View(s);
        }

        public ActionResult Create(Guid projectId, Guid financialYearId)
        {

            IndicatorMonthlyActual ima = new IndicatorMonthlyActual();
            ima.Indicators = ima.getProjectIndicators(projectId);
            ima.project = db.Projects.Find(projectId);
            //ima.MonthlyTargets = new List<Models.Targets.MonthlyTarget>();

            if (!(financialYearId.Equals(null)))
            {
                //ima.MonthlyTargets = ima.getProjectMonthlyTargets(Id);
                List<MonthlyTarget> mt = new List<MonthlyTarget>();
                mt = (from m in db.MonthlyTargets where m.projectId == projectId select m).ToList();
                ima.MonthlyTargets.AddRange(mt);
                ima.MonthlyTargets = ima.MonthlyTargets.Where(t => t.fincancialYearId.Equals(financialYearId)).ToList();
                ima.MonthlyTargets.Distinct();
            }
            ViewBag.fincancialYearId = financialYearId;
            ViewBag.projectId = projectId;

            return View(ima);

        }

        //
        // POST: /ModMonitoring/MonthlyActual/Create

        [HttpPost]
        public ActionResult Create(List<MonthlyActual> monthlyactual,Guid fincancialYearId,Guid projectId)
        {
            
            if (ModelState.IsValid)
            {
                foreach (var item in monthlyactual)
                {
                    item.projectId = projectId;
                    item.financialYearId = fincancialYearId;
                    item.monthlyActualId = Guid.NewGuid();
                    db.MonthlyActuals.Add(item);
                    db.SaveChanges();
                }
                
            }

            return RedirectToAction("Index", "MonthlyActual", new { projectId=projectId,financialYearId=fincancialYearId});
        }

        
        
        
        
        public ActionResult setTargets(Guid projectId)
        {
            IndicatorUtility iu = new IndicatorUtility();
            List<ProjectIndicator> projectIndicator = new List<ProjectIndicator>();
            projectIndicator = iu.getProjectIndicators(projectId);
            List<Indicator> dupIndicators = new List<Indicator>();


            ViewBag.fincancialYearId = new SelectList(db.FinancialYears.Where(f=>f.financialYearStatus==true), "fincancialYearId", "financialYearName");
            ViewBag.projectId = projectId;
            ViewBag.projectName = db.Projects.Find(projectId).projectShortTitle;
            //TempData["projectName"] = db.Projects.Find(Id).projectShortTitle;

            foreach (var item in projectIndicator)
            {
                Indicator i = new Indicator();
                i = db.Indicators.Find(item.indicatorId);
                if (i != null)
                {
                    dupIndicators.Add(i);
                }
            }
            
            if (dupIndicators.Count()>=1)
            {
                ViewBag.HangingIndicator = "There is a problem with this Indicator(Broken referential integrity)";

                bool authorized = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
                if (authorized == true)
                {
                    ViewBag.AuthorisedRecreate = "Recreate";
                    
                }
                //projectIndicator = new List<ProjectIndicator>();
            }
            return View(projectIndicator);
        }
        public ActionResult viewData(Guid projectId)
        {
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears.Where(f => f.financialYearStatus == true), "fincancialYearId", "financialYearName");
            ViewBag.projectId = projectId;
            ViewBag.projectName = db.Projects.Find(projectId).projectShortTitle;
            return View();
        }
        [HttpPost]
        public ActionResult viewData(Guid projectId, Guid fincancialYearId)
        {
            return RedirectToAction("Index", "IndicatorMonthlyActual", new { projectId = projectId, fincancialYearId = fincancialYearId });
           // return View();
        }
        [HttpPost]
        public ActionResult setTargets(Guid projectId, Guid fincancialYearId, String buttonOption)
        {
            List<MonthlyActual> ma = new List<MonthlyActual>();
            List<MonthlyTarget> mt = new List<MonthlyTarget>();
            FinancialYear fy = new FinancialYear();
            fy = db.FinancialYears.Find(fincancialYearId);
            ma = db.MonthlyActuals.Where(m => m.projectId.Equals(projectId) && m.financialYearId.Equals(fincancialYearId)).ToList();
            mt = db.MonthlyTargets.Where(t => t.projectId.Equals(projectId) && t.fincancialYearId.Equals(fincancialYearId)).ToList();
            if (buttonOption.Equals("Add Targets"))
            {
                if (mt.Count > 0)
                {
                    return RedirectToAction("Edit", "MonthlyTarget", new {projectId = projectId, fincancialYearId = fincancialYearId });
                }

                return RedirectToAction("Create", "MonthlyTarget", new { projectId = projectId, fincancialYearId = fincancialYearId });
                
                
            }

            else if (buttonOption.Equals("Add Actuals"))
            {
               if (ma.Count > 0&&fy.endDate.Year>2014)
                {
               //     return RedirectToAction("Edit", "IndicatorMonthlyActual", new { Id = Id, fincancialYearId = fincancialYearId });
                    return RedirectToAction("Edit", "MonthlyActual", new { projectId = projectId, financialYearId = fincancialYearId });
                
               }
               else if (ma.Count > 0 && fy.endDate.Year <= 2014)
               {
                   return RedirectToAction("update", "IndicatorMonthlyActual", new { projectId = projectId, fincancialYearId = fincancialYearId });
               
               }
               
               // return RedirectToAction("Create", "IndicatorMonthlyActual", new { Id = Id, fincancialYearId = fincancialYearId });
               return RedirectToAction("dataSet", "MonthlyActual", new { projectId = projectId, financialYearId = fincancialYearId });
                
            
            }

            return View();
        }
        //
        // GET: /ModMonitoring/MonthlyActual/Edit/5

        public ActionResult Edit(Guid id )
        {
            MonthlyActual monthlyactual = db.MonthlyActuals.Find(id);
            if (monthlyactual == null)
            {
                return HttpNotFound();
            }
            //ViewBag.Id = new SelectList(db.Projects, "Id", "projectShortTitle", monthlyactual.Id);
            //ViewBag.disaggregatorId = new SelectList(db.Disaggregators, "disaggregatorId", "disaggregatorDescription", monthlyactual.IndicatorDisaggregators.disaggregatorId);
            return View(monthlyactual);
        }

        //
        // POST: /ModMonitoring/MonthlyActual/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MonthlyActual monthlyactual)
        {
            if (ModelState.IsValid)
            {
                db.Entry(monthlyactual).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            //ViewBag.Id = new SelectList(db.Projects, "Id", "projectShortTitle", monthlyactual.Id);
            //ViewBag.disaggregatorId = new SelectList(db.Disaggregators, "disaggregatorId", "disaggregatorDescription", monthlyactual.IndicatorDisaggregators.disaggregatorId);
            return View(monthlyactual);
        }

        //
        // GET: /ModMonitoring/MonthlyActual/Delete/5

        public ActionResult Delete(Guid id )
        {
            MonthlyActual monthlyactual = db.MonthlyActuals.Find(id);
            if (monthlyactual == null)
            {
                return HttpNotFound();
            }
            return View(monthlyactual);
        }

        //
        // POST: /ModMonitoring/MonthlyActual/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            MonthlyActual monthlyactual = db.MonthlyActuals.Find(id);
            db.MonthlyActuals.Remove(monthlyactual);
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