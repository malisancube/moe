using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModMonitoring.Models.IndicatorReports;
using Aims.Models;
using Aims.Areas.ModMonitoring.Models.ProjectReportTool;
using Aims.ViewModel;
using System.Reflection;

namespace Aims.Areas.ModMonitoring.Controllers
{ 
    public class IndicatorReportTemplateController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModMonitoring/IndicatorReportTemplate/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeMeModule(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), null);
            ViewBag.authorised = authorised;
            return View(db.IndicatorReportTemplates.ToList());
        }

        //
        // GET: /ModMonitoring/IndicatorReportTemplate/Details/5

        public ViewResult Details(Guid id)
        {
            IndicatorReportTemplate indicatorreporttemplate = db.IndicatorReportTemplates.Find(id);
            return View(indicatorreporttemplate);
        }

        //
        // GET: /ModMonitoring/IndicatorReportTemplate/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeMeModule(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), null);
            if (authorised == true)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add Indicator Report Template";
                return View();
            }
           
        } 

        //
        // POST: /ModMonitoring/IndicatorReportTemplate/Create

        [HttpPost]
        public ActionResult Create(IndicatorReportTemplate indicatorreporttemplate)
        {
            string name = db.IndicatorReportTemplates.Where(ir => ir.indicatorReportTemplateName == indicatorreporttemplate.indicatorReportTemplateName).Select(ir => ir.indicatorReportTemplateName).FirstOrDefault();
            if (!String.IsNullOrEmpty(name))
            {
                TempData["FailMessage"] = "Indicator Report Template With Name [" + name + " ] already exists";
                return View("Create");
            }
            else
            if (ModelState.IsValid)
            {
                indicatorreporttemplate.indicatorReportTemplateId = Guid.NewGuid();
                db.IndicatorReportTemplates.Add(indicatorreporttemplate);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Indicator Report Template Added Successfuly";
                return RedirectToAction("Index");  
            }

            return View(indicatorreporttemplate);
        }

        public ActionResult Unpublish(Guid indicatorReportTemplateId)
        {
            bool authorised = usermanager.authorizeMeModule(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), null);
            if (authorised == true)
            {
                IndicatorReportTemplate irt = db.IndicatorReportTemplates.Find(indicatorReportTemplateId);
                List<ProjectIndicatorReportTemplate> adopted = db.ProjectIndicatorReportTemplates.Where(p => p.indicatorReportTemplateId == indicatorReportTemplateId).ToList();
                if (adopted.Count > 0)
                {
                    TempData["FailMessage"] = "Indicator Report Template [" + irt.indicatorReportTemplateName + "] Cannot be unpublished since it is already adopted in another project";
                    return RedirectToAction("Index");
                }
                else
                {
                    irt.published = false;
                    db.Entry(irt).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Indicator Report Template [" + irt.indicatorReportTemplateName + "] Unpublished Successfuly";
                    return RedirectToAction("Index");
                }
                
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to UnPublish Indicator Report Template";
                return RedirectToAction("Index");
            }
            
        }
        public ActionResult Publish(Guid indicatorReportTemplateId)
        {
            bool authorised = usermanager.authorizeMeModule(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), null);
            if (authorised == true)
            {
                IndicatorReportTemplate irt = db.IndicatorReportTemplates.Find(indicatorReportTemplateId);
                irt.published = true;
                db.Entry(irt).State = EntityState.Modified;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Indicator Report Template [" + irt.indicatorReportTemplateName + "] Unpublished Successfuly";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to Publish Indicator Report Template";
                return RedirectToAction("Index");
            }
           
        }
        //
        // GET: /ModMonitoring/IndicatorReportTemplate/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeMeModule(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), null);
            if (authorised == true)
            {
                IndicatorReportTemplate indicatorreporttemplate = db.IndicatorReportTemplates.Find(id);
                return View(indicatorreporttemplate);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to Edit this Indicator Report Template";
                return View();
            }
            
        }

        //
        // POST: /ModMonitoring/IndicatorReportTemplate/Edit/5

        [HttpPost]
        public ActionResult Edit(IndicatorReportTemplate indicatorreporttemplate)
        {
            if (ModelState.IsValid)
            {
                IndicatorReportTemplate irt = db.IndicatorReportTemplates.Find(indicatorreporttemplate.indicatorReportTemplateId);
                List<ProjectIndicatorReportTemplate> adopted = db.ProjectIndicatorReportTemplates.Where(p => p.indicatorReportTemplateId == indicatorreporttemplate.indicatorReportTemplateId).ToList();
                if (adopted.Count > 0 && indicatorreporttemplate.published==false)
                {
                    TempData["FailMessage"] = "Indicator Report Template [" + irt.indicatorReportTemplateName + "] Cannot be unpublished since it is already adopted in another project";
                    return RedirectToAction("Index");
                }
                string name = db.IndicatorReportTemplates.Where(ir => ir.indicatorReportTemplateName == indicatorreporttemplate.indicatorReportTemplateName && ir.indicatorReportTemplateId!=indicatorreporttemplate.indicatorReportTemplateId).Select(ir => ir.indicatorReportTemplateName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Indicator Report Template With Name [" + name + " ] already exists";
                    return View("Edit");
                }
                else
                {
                    db.Entry(indicatorreporttemplate).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Indicator Report Template Edited Successfuly";
                    return RedirectToAction("Index");
                }
                
            }
            return View(indicatorreporttemplate);
        }

        //
        // GET: /ModMonitoring/IndicatorReportTemplate/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeMeModule(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), null);
            if (authorised == true)
            {
                IndicatorReportTemplate indicatorreporttemplate = db.IndicatorReportTemplates.Find(id);
                return View(indicatorreporttemplate);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to Edit this Indicator Report Template";
                return View();
            }
        }

        //
        // POST: /ModMonitoring/IndicatorReportTemplate/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            IndicatorReportTemplate indicatorreporttemplate = db.IndicatorReportTemplates.Find(id);
            db.IndicatorReportTemplates.Remove(indicatorreporttemplate);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Indicator Report Template Deleted Successfuly";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}