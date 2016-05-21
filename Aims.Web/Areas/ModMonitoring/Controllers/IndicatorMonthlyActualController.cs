using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.Actuals;
using Aims.Areas.ModMonitoring.Models.Targets;
using Aims.Areas.ModMonitoring.ViewModel;
using Aims.Models;
using Aims.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;

namespace Aims.Areas.ModMonitoring.Controllers
{
    using Web;

    public class IndicatorMonthlyActualController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        UserManager usermanager = new UserManager();
        readonly IProjectSecurityRepository _projectSecurityRepository;
        ActivityLog al = new ActivityLog();


        public IndicatorMonthlyActualController(IProjectSecurityRepository projectSecurityRepository)
        {
            this._projectSecurityRepository = projectSecurityRepository;
        }

        //
        // GET: /ModMonitoring/MonthlyActual/

        public ActionResult Index(Guid projectId, Guid fincancialYearId)
        {

            IndicatorMonthlyActual ima = new IndicatorMonthlyActual();
            List<Indicator> ii = new List<Indicator>();

            List<MonthlyTarget> mt = db.MonthlyTargets.Where(m => m.projectId == projectId && m.fincancialYearId == fincancialYearId).ToList();
            var pirt = ima.getProjectIndicators(projectId);
            foreach (var item in pirt)
            {
                ii.Add(item);
            }
            foreach (var item in mt)
            {
                item.Indicators = new List<Indicator>();
                Indicator id = new Indicator();
                id = db.Indicators.Find(item.indicatorId);
                item.Indicators.Add(id);
                ii.Add(id);
            }
            ii.Distinct();
            ima.Indicators = ii;
            ima.project = db.Projects.Find(projectId);
            ima.MonthlyTargets = db.MonthlyTargets.Where(m => m.projectId == projectId && m.fincancialYearId == fincancialYearId).ToList();
            ima.financialYearId = fincancialYearId;
            ima.projectId = projectId;
            ima.financialYear = db.FinancialYears.Find(fincancialYearId);

            ima.MonthlyActuals = db.MonthlyActuals.Where(m => m.projectId == projectId && m.financialYearId == fincancialYearId).ToList();
            ViewBag.fincancialYearId = fincancialYearId;
            ViewBag.projectId = projectId;
            ViewBag.indicators = ima.Indicators;
            
            //IndicatorMonthlyActual ima = new IndicatorMonthlyActual();
            //List<Indicator> globalIndicators = new List<Indicator>();
            //ima.MonthlyTargets = new List<MonthlyTarget>();
            //ima.MonthlyTargets = db.MonthlyTargets.Where(m => m.fincancialYearId.Equals(fincancialYearId) && m.Id.Equals(Id)).ToList();
            //ima.MonthlyActuals = new List<MonthlyActual>();
            ////ima.MonthlyActuals = db.MonthlyActuals.Where(m => m.financialYearId.Equals(fincancialYearId) && m.Id.Equals(Id)).ToList();
            //ima.MonthlyActuals = db.MonthlyActuals.Where(m => m.Id.Equals(projectId)).ToList();

            //ima.Id = Id;
            //ima.financialYearId = fincancialYearId;
            //ima.project = db.Projects.Find(Id);
            //ima.financialYear = db.FinancialYears.Find(fincancialYearId);

            //globalIndicators = db.Indicators.Where(n => n.globalUse.Equals(true)).ToList();
            //List<Indicator> i = new List<Indicator>();
            //foreach (var item in ima.MonthlyTargets)
            //{
            //    Indicator indicator = new Indicator();
            //    indicator = db.Indicators.Find(item.indicatorId);
            //    if(!i.Contains(indicator))
            //    {
            //    i.Add(indicator);
            //    }
            //}

            
            //foreach (var item in i)
            //{
            //    bool aggregatorExists = new bool();
            //    aggregatorExists = ima.checkIndicatorAggregator(item.indicatorId);
            //    if (aggregatorExists == false)
            //    {
            //        ima.createIndicatorDefaultAggregator(item.indicatorId);
            //    }
            //}
            //foreach (var item in ima.MonthlyActuals)
            //{
            //    Indicator indicator = new Indicator();
            //    indicator = db.Indicators.Find(item.IndicatorDisaggregators.indicatorId);
            //    if (!i.Contains(indicator))
            //    {
            //        i.Add(indicator);
            //    }
            //}

            //ima.Indicators.AddRange(i);
            //ima.Indicators.AddRange(globalIndicators);
            //ima.Indicators.Distinct();
            return View(ima);

        }


        public ActionResult DataSummary(Guid projectId, Guid fincancialYearId)
        {
            List<MonthlyActual> ma = db.MonthlyActuals.Where(m=>m.projectId.Equals(projectId)&&m.financialYearId.Equals(fincancialYearId)).ToList();
            List<MonthlyTarget> mt = db.MonthlyTargets.Where(t => t.projectId.Equals(projectId) && t.fincancialYearId.Equals(fincancialYearId)).ToList();
            IndicatorMonthlyActual ima = new IndicatorMonthlyActual();
            ima.projectId = projectId;
            ima.financialYearId = fincancialYearId;
            ima.project = db.Projects.Find(projectId);
            ima.financialYear = db.FinancialYears.Find(fincancialYearId);
            ima.MonthlyActuals = ma;
            ima.MonthlyTargets = mt;
            return View(ima);
        }

        public ActionResult ViewData(Guid projectId, Guid fincancialYearId)
        {

            FinancialYear fy = new FinancialYear();
            FinancialYear apdLastFy = new FinancialYear();
            apdLastFy = db.FinancialYears.Where(f => f.financialYearName.Equals("2013/2014")).FirstOrDefault();
            fy = db.FinancialYears.Find(fincancialYearId);
            int datecompare = DateTime.Compare(apdLastFy.endDate, fy.endDate);
            if (datecompare >= 0)
            {

                return RedirectToAction("../IndicatorTargetvalue/Index", new { projectId = projectId, financialYearId = fincancialYearId });

            }

            IndicatorMonthlyActual ima = new IndicatorMonthlyActual();
            List<Indicator> ii = new List<Indicator>();
            
            List<MonthlyTarget> mt = db.MonthlyTargets.Where(m => m.projectId == projectId && m.fincancialYearId == fincancialYearId).ToList();
            var pirt = ima.getProjectIndicators(projectId);
            foreach (var item in pirt)
            {
                ii.Add(item);
            }
            foreach (var item in mt)
            {
                item.Indicators = new List<Indicator>();
                Indicator id = new Indicator();
                id = db.Indicators.Find(item.indicatorId);
                item.Indicators.Add(id);
                ii.Add(id);
            }
            ii.Distinct();
            ima.Indicators = ii;
            ima.project = db.Projects.Find(projectId);
            ima.MonthlyTargets = db.MonthlyTargets.Where(m => m.projectId == projectId && m.fincancialYearId == fincancialYearId).ToList();
            ima.financialYearId = fincancialYearId;
            ima.projectId = projectId;
            ima.financialYear = db.FinancialYears.Find(fincancialYearId);

            ima.MonthlyActuals = db.MonthlyActuals.Where(m => m.projectId == projectId && m.financialYearId == fincancialYearId).ToList();
            ViewBag.fincancialYearId = fincancialYearId;
            ViewBag.projectId = projectId;
            ViewBag.indicators = ima.Indicators;

            return View(ima);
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

        public ActionResult Create(Guid projectId, Guid fincancialYearId)
        {

            IndicatorMonthlyActual ima = new IndicatorMonthlyActual();
            List<Indicator> ii = new List<Indicator>();
            var pirt = ima.getProjectIndicators(projectId);
            List<MonthlyTarget> mt = db.MonthlyTargets.Where(m => m.projectId == projectId && m.fincancialYearId==fincancialYearId).ToList();
            foreach (var item in pirt)
            {
                ii.Add(item);
            }
            foreach (var item in mt)
            {
                item.Indicators = new List<Indicator>();
                Indicator id = new Indicator();
                id = db.Indicators.Find(item.indicatorId);
                item.Indicators.Add(id);
                ii.Add(id);
            }
            ii.Distinct();
            ima.Indicators = ii;
            ima.project = db.Projects.Find(projectId);
            ima.MonthlyTargets = db.MonthlyTargets.Where(m => m.projectId == projectId && m.fincancialYearId == fincancialYearId).ToList(); 
            ima.financialYearId = fincancialYearId;
            ima.projectId = projectId;
            ima.financialYear = db.FinancialYears.Find(fincancialYearId);
            ima.MonthlyActuals = new List<MonthlyActual>();
            List<MonthlyActual> monthlyactual = ima.MonthlyActuals;
            string pname = db.ProjectIndicatorReportTemplates.Where(p => p.projectId == projectId).Select(p => p.Projects.projectShortTitle).FirstOrDefault();


            //if (String.IsNullOrEmpty(pname))
            //{
            //    TempData["NoTemplate"] = "There are no indicator templates selected.  Please adopt an indicator template";
            //    ViewBag.noIndicatorTemplates = "There are no indicator templates selected.  Please adopt an indicator template";
            //}
            ViewBag.fincancialYearId = fincancialYearId;
            ViewBag.projectId = projectId;

            return View(ima);

        }


        //
        // POST: /ModMonitoring/MonthlyActual/Create
        [HttpPost]
        public ActionResult AddActuals(IList<Guid> indicatorDisaggregatorId, IList<Guid> aggregatorId, IList<int?> IndicatorValue, IList<String> month, Guid projectId, Guid financialYearId)
        {
           // int counter;
            List<MonthlyActual> monthlyActual=new List<MonthlyActual>();

            for (int counter = 0; counter < indicatorDisaggregatorId.Count; counter++)
            {
                if (IndicatorValue[counter] != null)
                {
                    MonthlyActual ma = new MonthlyActual();
                    ma.indicatorDisaggregatorId = indicatorDisaggregatorId[counter];
                    ma.projectId = projectId;
                    ma.financialYearId = financialYearId;
                    ma.Indicatorvalue = IndicatorValue[counter];
                    ma.month = month[counter];
                    ma.aggregatorId = aggregatorId[counter];
                    ma.monthlyActualId = Guid.NewGuid();

                    monthlyActual.Add(ma);
                }
            }

            foreach (var item in monthlyActual)
            {
                db.MonthlyActuals.Add(item);
                   db.SaveChanges();
            }
                
            TempData["SuccessMessage"] = "Success!! Monthly Actuals Added Successfully";
            return RedirectToAction("Index", "IndicatorMonthlyActual", new { projectId = projectId, fincancialYearId = financialYearId });
          
        }
        [HttpPost]
        public ActionResult Create(FormCollection collection,List<MonthlyActual> monthlyactual)
        {
            if (ModelState.IsValid)
            {
                
                foreach (var item in monthlyactual)
                {
                    MonthlyActual ma = new MonthlyActual();
               //     ma.financialYearId=item
                    //item.Id = Id;
                  //  item.financialYearId = financialYearId;
                  //  item.monthlyActualId = Guid.NewGuid();
                  //  db.MonthlyActuals.Add(item);
                 //   db.SaveChanges();
                }

            }
            //new { Id = Id, financialYearId = financialYearId }
            return RedirectToAction("Index", "MonthlyActual");
        }





        public ActionResult setTargets(Guid projectId)
        {
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName");
            ViewBag.projectId = projectId;
            return View();
        }


        [HttpPost]
        public ActionResult setTargets(Guid projectId, Guid fincancialYearId)
        {
            FinancialYear fy = new FinancialYear();
            FinancialYear apdLastFy=new FinancialYear();
            apdLastFy=db.FinancialYears.Where(f=>f.financialYearName.Equals("2012/2013")).FirstOrDefault();
            fy = db.FinancialYears.Find(fincancialYearId);
            int datecompare = DateTime.Compare(apdLastFy.endDate, fy.endDate);
            if (datecompare > 0)
            {

                return RedirectToAction("../IndicatorActual/Index", new { projectId = projectId, financialYearId = fincancialYearId });
            
            }
            return RedirectToAction("Index", new { projectId = projectId, financialYearId = fincancialYearId });
        }

        //
        // GET: /ModMonitoring/MonthlyActual/Edit/5

        public ActionResult Edit(Guid projectId, Guid fincancialYearId)
        {

            IndicatorMonthlyActual ima = new IndicatorMonthlyActual();
            List<Indicator> ii = new List<Indicator>();
            var pirt = ima.getProjectIndicators(projectId);
            List<MonthlyTarget> mt = db.MonthlyTargets.Where(m => m.projectId == projectId && m.fincancialYearId == fincancialYearId).ToList();
           
            foreach (var item in pirt)
            {
                ii.Add(item);
            }
            foreach (var item in mt)
            {
                ii.AddRange(item.Indicators);
                item.Indicators = new List<Indicator>();
                Indicator id = new Indicator();
                id = db.Indicators.Find(item.indicatorId);
                item.Indicators.Add(id);
                foreach (var it in item.Indicators.Distinct())
                {
                    ii.Add(it);
                }
                
            }
            ii.Distinct();
            ima.Indicators = ii;
            ima.project = db.Projects.Find(projectId);
            ima.MonthlyTargets = db.MonthlyTargets.Where(m => m.projectId == projectId && m.fincancialYearId == fincancialYearId).ToList();
            ima.financialYearId = fincancialYearId;
            ima.projectId = projectId;
            ima.financialYear = db.FinancialYears.Find(fincancialYearId);
            
            ima.MonthlyActuals = db.MonthlyActuals.Where(m => m.projectId == projectId && m.financialYearId == fincancialYearId).ToList();
            //if(ima.MonthlyActuals.)
            ViewBag.fincancialYearId = fincancialYearId;
            ViewBag.projectId = projectId;

            return View(ima);
        }




        public ActionResult Update(Guid projectId, Guid fincancialYearId)
        {
         //      bool authorised = projectSecurityRepository.checkProjectEditRight(HttpContext.User.Identity.Name.ToString(),Id);
            bool authorised = _projectSecurityRepository.CheckProjectEditRight(HttpContext.User.Identity.Name.ToString(),projectId);
            if (authorised == true)
            {
                IndicatorMonthlyActual ima = new IndicatorMonthlyActual();
                List<Indicator> globalIndicators = new List<Indicator>();
                ima.MonthlyTargets = new List<MonthlyTarget>();
                ima.MonthlyTargets = db.MonthlyTargets.Where(m => m.fincancialYearId.Equals(fincancialYearId) && m.projectId.Equals(projectId)).ToList();
                ima.MonthlyActuals = new List<MonthlyActual>();
                //ima.MonthlyActuals = db.MonthlyActuals.Where(m => m.financialYearId.Equals(fincancialYearId) && m.Id.Equals(Id)).ToList();
                ima.MonthlyActuals = db.MonthlyActuals.Where(m => m.projectId.Equals(projectId)).ToList();

                ima.projectId = projectId;
                ima.financialYearId = fincancialYearId;
                ima.project = db.Projects.Find(projectId);
                ima.financialYear = db.FinancialYears.Find(fincancialYearId);

                globalIndicators = db.Indicators.Where(n => n.globalUse.Equals(true)).ToList();
                List<Indicator> i = new List<Indicator>();
                foreach (var item in ima.MonthlyTargets)
                {
                    Indicator indicator = new Indicator();
                    indicator = db.Indicators.Find(item.indicatorId);
                    i.Add(indicator);
                }

                i.Distinct();

                foreach (var item in i)
                {
                    bool aggregatorExists = new bool();
                    aggregatorExists = ima.checkIndicatorAggregator(item.Id);
                    if (aggregatorExists == false)
                    {
                        ima.createIndicatorDefaultAggregator(item.Id);
                    }
                }
                foreach (var item in ima.MonthlyActuals)
                {
                    Indicator indicator = new Indicator();
                    indicator = db.Indicators.Find(item.IndicatorDisaggregators.indicatorId);
                    if (!i.Contains(indicator))
                    {
                        i.Add(indicator);
                    }
                }

                ima.Indicators.AddRange(i);
                ima.Indicators.AddRange(globalIndicators);
                ima.Indicators.Distinct();
                List<Indicator> projectIndicators = new List<Indicator>();
                projectIndicators = (from pi in db.ProjectIndicators where pi.projectId.Equals(projectId) select pi.Indicators).ToList();
                foreach (var item in ima.Indicators)
                {
                    if (!projectIndicators.Contains(item))
                    {
                        ProjectIndicator pi = new ProjectIndicator();
                        pi.Id = Guid.NewGuid();
                        pi.indicatorId = item.Id;
                        pi.projectId = projectId;
                        pi.indicatorTypeId=(from t in db.IndicatorTypes where t.indicatorTypeName.Equals("Output") select t.indicatorTypeId).FirstOrDefault();
                        db.ProjectIndicators.Add(pi);
                        db.SaveChanges();
                    }
                }
                ima.Indicators = new List<Indicator>();
                ima.Indicators = (from ii in db.ProjectIndicators where ii.projectId.Equals(projectId) select ii.Indicators).Distinct().ToList();
                return View(ima);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit data for this project";
                ViewBag.userGroupId = new SelectList(db.UserGroup, "userGroupId", "groupName");
                return View();
            }
        }


        //
        // POST: /ModMonitoring/MonthlyActual/Edit/5

        [HttpPost]
        public ActionResult Update(IList<Guid> monthlyActualId, IList<Guid> indicatorDisaggregatorId, IList<Guid> aggregatorId, IList<int?> IndicatorValue, IList<String> month, Guid projectId, Guid financialYearId)
        {

            List<MonthlyActual> monthlyActual = new List<MonthlyActual>();
            for (int counter = 0; counter < monthlyActualId.Count; counter++)
            {
                if (monthlyActualId[counter]==Guid.Empty)
                {
                    
                    MonthlyActual ma = new MonthlyActual();
                    ma.monthlyActualId = Guid.NewGuid();
                    ma.indicatorDisaggregatorId = indicatorDisaggregatorId[counter];
                    ma.projectId = projectId;
                    ma.financialYearId = financialYearId;
                    ma.Indicatorvalue = IndicatorValue[counter];
                    ma.month = month[counter];
                    ma.aggregatorId = aggregatorId[counter];
                    db.MonthlyActuals.Add(ma);
                    db.SaveChanges();
                }

                else if(monthlyActualId[counter]!=Guid.Empty)
                {
                MonthlyActual ma = new MonthlyActual();
                IndicatorDisaggregator id = new IndicatorDisaggregator();
                id.indicatorDisaggregatorId = db.IndicatorDisaggregators.Find(indicatorDisaggregatorId[counter]).indicatorDisaggregatorId;
               

                ma = db.MonthlyActuals.Find(monthlyActualId[counter]);
                ma.indicatorDisaggregatorId = indicatorDisaggregatorId[counter];
                    ma.projectId = projectId;
                    ma.financialYearId = financialYearId;
                    ma.Indicatorvalue = IndicatorValue[counter];
                    ma.month = month[counter];
                    ma.aggregatorId = aggregatorId[counter];
                    monthlyActual.Add(ma);
                    db.Entry(ma).State = EntityState.Modified;
                    db.SaveChanges();
                    
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(),MethodBase.GetCurrentMethod().Name.ToString(),ma.monthlyActualId);
                   
                }
            }

            TempData["SuccessMessage"] = "Success!! Monthly Actuals Edited Successfully";
            return RedirectToAction("Index", "IndicatorMonthlyActual", new { projectId = projectId, fincancialYearId = financialYearId });
        }




        [HttpPost]
        public ActionResult Edit(IList<Guid> monthlyActualId, IList<Guid> indicatorDisaggregatorId, IList<Guid> aggregatorId, IList<int?> IndicatorValue, IList<String> month, Guid projectId, Guid financialYearId)
        {
            // int counter;
            List<MonthlyActual> monthlyActual = new List<MonthlyActual>();
            for (int counter = 0; counter < monthlyActualId.Count; counter++)
            {
               

                    MonthlyActual ma = new MonthlyActual();
                    ma = db.MonthlyActuals.Find(monthlyActualId[counter]);
                    ma.indicatorDisaggregatorId = indicatorDisaggregatorId[counter];
                    ma.projectId = projectId;
                    ma.financialYearId = financialYearId;
                    ma.Indicatorvalue = IndicatorValue[counter];
                    ma.month = month[counter];
                    ma.aggregatorId = aggregatorId[counter];
                    monthlyActual.Add(ma);
               
     


            }

            foreach (var item in monthlyActual)
            {
                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
            }
           
            TempData["SuccessMessage"] = "Success!! Monthly Actuals Edited Successfully";
            return RedirectToAction("Index", "IndicatorMonthlyActual", new { projectId = projectId, fincancialYearId = financialYearId });

        }
    
        //
        // GET: /ModMonitoring/MonthlyActual/Delete/5

        public ActionResult Delete(Guid id)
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