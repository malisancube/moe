using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModMonitoring.Models.IndicatorReports;
using Aims.Models;
using Aims.ViewModel;
using System.Reflection;

namespace Aims.Areas.ModMonitoring.Controllers
{ 
    public class ReportTemplateIndicatorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ModMonitoring/ReportTemplateIndicator/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeMeModule(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), null);
            ViewBag.authorised = authorised;
            var reporttemplateindicators = db.ReportTemplateIndicators.Include(r => r.IndicatorTypes).Include(r => r.Indicators).Include(r => r.IndicatorReportingTemplates);
            return View(reporttemplateindicators.ToList());
        }

        //
        // GET: /ModMonitoring/ReportTemplateIndicator/Details/5

        public ViewResult Details(Guid id)
        {
            ReportTemplateIndicator reporttemplateindicator = db.ReportTemplateIndicators.Find(id);
            return View(reporttemplateindicator);
        }

        //
        // GET: /ModMonitoring/ReportTemplateIndicator/Create

        public ViewResult Create(Guid indicatorReportTemplateId)
        {
            var indicatorreporttemplate = db.IndicatorReportTemplates.Find(indicatorReportTemplateId);
            ViewBag.indicatorReportTemplateName = indicatorreporttemplate.indicatorReportTemplateName;
            ViewBag.indicatorReportTemplateId = indicatorReportTemplateId;
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName");
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName");
            ReportTemplateIndicator rt = new ReportTemplateIndicator();
            rt.indicatorList = rt.getIndicatorsById(indicatorReportTemplateId);
            rt.aggregatorList = rt.getAggregators();
            bool authorised = usermanager.authorizeMeModule(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), null);
            ViewBag.authorised = authorised;
            return View(rt);
        }
        public JsonResult LoadIndicators(string term)
        {
            var indicatorlist = (from i in db.Indicators where i.indicatorName.ToLower().Contains(term.ToLower()) || i.indicatorDescription.Contains(term) select new { indicatorName = i.indicatorName, indicatorId = i.Id }).Distinct().ToList();
            return Json(indicatorlist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetIndicators()
        {
            var statuslist = db.Indicators.ToList();
            var indicatordata = statuslist.Select(bs => new SelectListItem { Text = bs.indicatorName, Value = bs.Id.ToString() });
            return Json(indicatordata, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetIndicatorTypes()
        {
            var statuslist = db.IndicatorTypes.ToList();
            var statusdata = statuslist.Select(bs => new SelectListItem { Text = bs.indicatorTypeName, Value = bs.indicatorTypeId.ToString() });
            return Json(statusdata, JsonRequestBehavior.AllowGet);
        }
        //
        // POST: /ModMonitoring/ReportTemplateIndicator/Create

        [HttpPost]
        public ActionResult Create(ReportTemplateIndicator reporttemplateindicator, string indicatorName)
        {
            string name = db.Indicators.Where(i => i.indicatorName == indicatorName).Select(i => i.indicatorName).FirstOrDefault();
            var emp = db.Indicators.Find(reporttemplateindicator.indicatorId);
            if (!String.IsNullOrEmpty(name) && emp == null)
            {
                reporttemplateindicator.indicatorId = db.Indicators.Where(i => i.indicatorName == name).Select(i => i.Id).FirstOrDefault();
                string rid = db.ReportTemplateIndicators.Where(ri => ri.indicatorId == reporttemplateindicator.indicatorId && ri.indicatorReportTemplateId == reporttemplateindicator.indicatorReportTemplateId).Select(ri => ri.Indicators.indicatorName).FirstOrDefault();
                var irt = db.IndicatorReportTemplates.Find(reporttemplateindicator.indicatorReportTemplateId);
                if (!String.IsNullOrEmpty(rid))
                {
                    TempData["FailMessage"] = "Failed!! Indicator Name [" + rid + "] Exists for this template";
                    return RedirectToAction("Create", "ReportTemplateIndicator", new { indicatorReportTemplateId = reporttemplateindicator.indicatorReportTemplateId });
                }
                if (irt.published == true)
                {
                    TempData["FailMessage"] = "You cannot add indicators to this template. It is already published";

                    return RedirectToAction("Create", "ReportTemplateIndicator", new { indicatorReportTemplateId = reporttemplateindicator.indicatorReportTemplateId });
                }
                else
                {

                    reporttemplateindicator.reportTemplateIndicatorId = Guid.NewGuid();
                    db.ReportTemplateIndicators.Add(reporttemplateindicator);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Indicator Added Succesfully to the template";
                    return RedirectToAction("Create", "ReportTemplateIndicator", new { indicatorReportTemplateId = reporttemplateindicator.indicatorReportTemplateId });
                }
            }
            if (String.IsNullOrEmpty(name) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! The Indicator you entered is not existing in the database";
                return RedirectToAction("Create", "ReportTemplateIndicator", new { indicatorReportTemplateId = reporttemplateindicator.indicatorReportTemplateId });
            }
            if (emp != null)
            {
                string indicator = db.ReportTemplateIndicators.Where(rt => rt.indicatorReportTemplateId == reporttemplateindicator.indicatorReportTemplateId && rt.indicatorId == reporttemplateindicator.indicatorId).Select(rt => rt.Indicators.indicatorName).FirstOrDefault();
                var irt = db.IndicatorReportTemplates.Find(reporttemplateindicator.indicatorReportTemplateId);
                if (!String.IsNullOrEmpty(indicator))
                {
                    TempData["FailMessage"] = "Failed!! Indicator ["+indicator+" ] Exists for this template";
                    
                    return RedirectToAction("Create", "ReportTemplateIndicator", new { indicatorReportTemplateId = reporttemplateindicator.indicatorReportTemplateId });
                }
                if (irt.published == true)
                    {
                        TempData["FailMessage"] = "You cannot add indicators to this template. It is already published";

                        return RedirectToAction("Create", "ReportTemplateIndicator", new { indicatorReportTemplateId = reporttemplateindicator.indicatorReportTemplateId });
                    }

                //else if (ReportTemplateIndicatorAggregatorId.Count() <= 0)
                //{
                //    TempData["FailMessage"] = "Failed!! No Aggregators selected for [" + indicator + " ]";

                //    return RedirectToAction("Create", "ReportTemplateIndicator", new { indicatorReportTemplateId = reporttemplateindicator.indicatorReportTemplateId });
                    
                //}
                else
                {
                    
                    reporttemplateindicator.reportTemplateIndicatorId = Guid.NewGuid();
                    db.ReportTemplateIndicators.Add(reporttemplateindicator);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Indicator Added Succesfully to the template";
                    return RedirectToAction("Create", "ReportTemplateIndicator", new { indicatorReportTemplateId = reporttemplateindicator.indicatorReportTemplateId });
                }
                
            }

            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", reporttemplateindicator.indicatorTypeId);
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", reporttemplateindicator.indicatorId);
            ViewBag.indicatorReportTemplateId = new SelectList(db.IndicatorReportTemplates, "indicatorReportTemplateId", "indicatorReportTemplateName", reporttemplateindicator.indicatorReportTemplateId);
            return View(reporttemplateindicator);
        }

        
        //
        // GET: /ModMonitoring/ReportTemplateIndicator/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ReportTemplateIndicator reporttemplateindicator = db.ReportTemplateIndicators.Find(id);
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", reporttemplateindicator.indicatorTypeId);
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", reporttemplateindicator.indicatorId);
            ViewBag.indicatorReportTemplateId = new SelectList(db.IndicatorReportTemplates, "indicatorReportTemplateId", "indicatorReportTemplateName", reporttemplateindicator.indicatorReportTemplateId);
            return View(reporttemplateindicator);
        }

        //
        // POST: /ModMonitoring/ReportTemplateIndicator/Edit/5

        [HttpPost]
        public ActionResult Edit(ReportTemplateIndicator reporttemplateindicator)
        {
            if (ModelState.IsValid)
            {
                db.Entry(reporttemplateindicator).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", reporttemplateindicator.indicatorTypeId);
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", reporttemplateindicator.indicatorId);
            ViewBag.indicatorReportTemplateId = new SelectList(db.IndicatorReportTemplates, "indicatorReportTemplateId", "indicatorReportTemplateName", reporttemplateindicator.indicatorReportTemplateId);
            return View(reporttemplateindicator);
        }

        //
        // GET: /ModMonitoring/ReportTemplateIndicator/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeMeModule(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), null);
            if (authorised == true)
            {
                ReportTemplateIndicator reporttemplateindicator = db.ReportTemplateIndicators.Find(id);
                return View(reporttemplateindicator);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete indicator from Indicator Report Template";
                return View();
            }
           
        }

        //
        // POST: /ModMonitoring/ReportTemplateIndicator/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ReportTemplateIndicator reporttemplateindicator = db.ReportTemplateIndicators.Find(id);
            db.ReportTemplateIndicators.Remove(reporttemplateindicator);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Indicator Deleted Succesfully from the template";
            return RedirectToAction("Create", "ReportTemplateIndicator", new { indicatorReportTemplateId = reporttemplateindicator.indicatorReportTemplateId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}