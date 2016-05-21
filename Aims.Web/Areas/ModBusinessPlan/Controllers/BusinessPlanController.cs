using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using System.Reflection;
using Aims.ViewModel;
using Aims.Areas.ModBusinessPlan.ViewModels;
using Aims.Web.Areas.ModBusinessPlan.ViewModels;
using Aims.Web.Areas.ModBusinessPlan.Models;
using Aims.Web.Areas.ModBusinessPlan.ViewModels.TBP;
using Aims.Areas.ModReport.ViewModels;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModBusinessPlan.Models.OfficeBusinessPlan.ProgrammeBusinessPlan;
using Aims.Web.Controllers;

namespace Aims.Areas.ModBusinessPlan.Controllers
{ 
    public class BusinessPlanController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        private int b;

        //
        // GET: /ModBusinessPlan/BusinessPlan/

        public ViewResult Index(string sortOrder, string currentFilter, string searchString, int? page)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParm = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.DateSortParm = sortOrder == "Date" ? "date_desc" : "Date";

            if (searchString != null)
            {
                page = 1;
            }
            else
            {
                searchString = currentFilter;
            }
            ViewBag.CurrentFilter = searchString;

            var businessplans = db.BusinessPlans.Include(b => b.BusinessPlanStatuses);
            if (!String.IsNullOrEmpty(searchString))
            {
                businessplans = businessplans.Where(bp => bp.businessPlanName.ToUpper().Contains(searchString.ToUpper()) ||
                                                  bp.BusinessPlanStatuses.statusName.ToUpper().Contains(searchString.ToUpper()));
            }
            switch (sortOrder)
            {
                case "name_desc":
                    businessplans = businessplans.OrderByDescending(bp=>bp.businessPlanName);
                    break;
                case "Date":
                    businessplans = businessplans.OrderBy(bp=>bp.startDate);
                    break;
                case "date_desc":
                    businessplans = businessplans.OrderByDescending(bp=>bp.startDate);
                    break;
                default:  // Name ascending 
                    businessplans = businessplans.OrderBy(bp => bp.businessPlanName);
                    break;
            }
            //int pageSize = 3;
           // int pageNumber = (page ?? 1);
            return View(businessplans.ToList());
        }


        
        public JsonResult GetBusinessPlanStatus()
        {
            var statuslist = db.BusinessPlanStatus.Where(bs => bs.statusActive == true).ToList();
            var statusdata = statuslist.Select(bs => new SelectListItem { Text = bs.statusName, Value = bs.businessPlanstatusId.ToString() });
            return Json(statusdata, JsonRequestBehavior.AllowGet);
        }


        

        public ActionResult Dashboard()
        {


            return View();
        }


        //New Aims Actions/Methods

        public ActionResult CreateBusinessPlan() {
            
                ViewBag.businessPlanStatusId = new SelectList(db.BusinessPlanStatus.Where(b => b.statusActive == true).OrderBy(b => b.statusName), "businessPlanstatusId", "statusName");
             

                return View();
        }
        public ActionResult CreateMainBusinessArea() {

            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName");
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName");
            ViewBag.businessPlanStatusId = new SelectList(db.BusinessPlanStatus, "businessPlanStatusId", "statusName");
            return View();

         }

        public ActionResult CreateOfficeBusinessPlan(Guid officeId)
        {
            ViewBag.officeId = officeId;
            ViewBag.office = db.AmrefOffices.Find(officeId);
           

            BusinessPlanVm bvm = new BusinessPlanVm();
            ReportUtils ru = new ReportUtils();
            FinancialYear fy = new FinancialYear();
            fy = ru.getCurrentFinancialYear();
            bvm.businessPlan = new BusinessPlan();
            bvm.businessPlan = db.BusinessPlans.Where(b => b.closed == false).FirstOrDefault();
            //  bvm.mainBusinessAreas = bvm.getMainBusinessAreasByOfficeId(officeId, bvm.businessPlan.businessPlanId);
            bvm.mainBusinessAreas = bvm.getMainBusinessAreas(bvm.businessPlan.businessPlanId);
            bvm.mainBusinessAreas.OrderBy(m => m.strategicDirectionCode);
           return View(bvm);


        }

        [HttpPost]

        public ActionResult CreateOfficeBusinessPlan(Guid officeId, List<Guid> keyInterventionAreaId)
        {

            foreach (var i in keyInterventionAreaId)
            {
                OfficeInterventionArea oi = new OfficeInterventionArea();
                oi = db.OfficeInterventionAreas.Where(a => a.keyInterventionAreaId == i && a.amrefOfficeId == officeId).FirstOrDefault();
                if(oi==null)
                {
                    oi = new OfficeInterventionArea();
                oi.officeInterventionAreaId = Guid.NewGuid();
                oi.amrefOfficeId = officeId;
                oi.keyInterventionAreaId = i;

                    db.OfficeInterventionAreas.Add(oi);
                    db.SaveChanges();
                }
            }
            return RedirectToAction("OfficeTbpSummary", "BusinessPlan", new { officeId = officeId });
        }


        public ActionResult CreatekeyResultIndicator(Guid focusAreaId)
        {
            ViewBag.focusAreaId = focusAreaId;
            ViewBag.keyResult = db.FocusAreas.Find(focusAreaId);
            ViewBag.keyResultIndicators = db.FocusAreaIndicators.Where(f => f.focusAreaId == focusAreaId).Select(f => f.Indicators).ToList();
            return View();
        }

        [HttpPost]
        public ActionResult CreateKeyResultIndicator(FocusAreaIndicator f, String indicatorName)
        {
            FocusAreaIndicator focusAreaIndicator = new FocusAreaIndicator();
            string iname = db.Indicators.Where(i => i.indicatorName == indicatorName).Select(i => i.indicatorName).FirstOrDefault();
            if (iname != null)
            {
                focusAreaIndicator = db.FocusAreaIndicators.Where(p => p.Indicators.indicatorName == iname && p.focusAreaId.Equals(f.focusAreaId)).FirstOrDefault();
                if (focusAreaIndicator != null)
                {
                    TempData["FailMessage"] = "Failed!! Indicator Name [" + iname + "] already Exists for this Project";
                    return RedirectToAction("CreateOfficeProgramIndicator", "officeProgramIndicator", new { focusAreaId = f.focusAreaId});
                }
                else if (focusAreaIndicator == null)
                {
                    Indicator indicator = new Indicator();
                    indicator = db.Indicators.Where(i => i.indicatorName == indicatorName).FirstOrDefault();
                    
                    f.focusAreaindicatorId = Guid.NewGuid();
                    f.indicatorId = indicator.Id;
                    
                    db.FocusAreaIndicators.Add(f);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Indicator Added Succesfully to the Key Result";
                    return RedirectToAction("CreateKeyResultIndicator", "BusinessPlan", new { focusAreaId = f.focusAreaId});
                }
            }
            else if (iname == null)
            {
                TempData["FailMessage"] = "Sorry, either the indicator you typed does not exist or you have mistyped the name.  Kindly check again";

                return RedirectToAction("CreateKeyResultIndicator", "BusinessPlan", new { focusAreaId = f.focusAreaId });

            }


           
            return View();
        }

        public ActionResult OfficeTbpSummary(Guid officeId)
        {
            ViewBag.officeId = officeId;
            ViewBag.office = db.AmrefOffices.Find(officeId);
            BusinessPlanVm bvm = new BusinessPlanVm();
            ReportUtils ru = new ReportUtils();
            FinancialYear fy = new FinancialYear();
            fy = ru.getCurrentFinancialYear();
            bvm.businessPlan = new BusinessPlan();
            bvm.businessPlan = db.BusinessPlans.Where(b => b.closed == false).FirstOrDefault();
            bvm.mainBusinessAreas = bvm.getMainBusinessAreas(bvm.businessPlan.businessPlanId);

            return View(bvm);

        }

        public ActionResult CreateProgramBusinessPlan(Guid officeProgramId)
        {
            ViewBag.officeId = db.OfficePrograms.Find(officeProgramId).amrefOfficeId;
            ViewBag.Program = db.OfficePrograms.Find(officeProgramId);
            ViewBag.officeProgramId = officeProgramId;
            
            BusinessPlanStrategicDirection bsd = new BusinessPlanStrategicDirection();
            


            BusinessPlanVm bvm = new BusinessPlanVm();
            ReportUtils ru = new ReportUtils();
            FinancialYear fy = new FinancialYear();
            fy = ru.getCurrentFinancialYear();
            bvm.businessPlan = new BusinessPlan();
            bvm.businessPlan = db.BusinessPlans.Where(b => b.closed == false).FirstOrDefault();
            bvm.mainBusinessAreas = bvm.getMainBusinessAreas(bvm.businessPlan.businessPlanId);
            
            return View(bvm);


        }


        [HttpPost]

        public ActionResult CreateProgramBusinessPlan(Guid officeProgramId, List<Guid> keyInterventionAreaId)
        {
            foreach (Guid item in keyInterventionAreaId)
            {

                ProgramInterventionArea ia = new ProgramInterventionArea();
                ia.Id = Guid.NewGuid();
                ia.officeProgramId = officeProgramId;
                ia.keyInterventionAreaId = item;
                db. ProgramInterventionAreas.Add(ia);
                db.SaveChanges();

            }

            return RedirectToAction("ProgramBusinessPlanSummary", "BusinessPlan", new { officeProgramId = officeProgramId });
        }



        public ActionResult ProgramBusinessPlanSummary(Guid officeProgramId)
        {

            ViewBag.officeId = db.OfficePrograms.Find(officeProgramId).amrefOfficeId;
            ViewBag.Program = db.OfficePrograms.Find(officeProgramId);
            ViewBag.officeProgramId = officeProgramId;

            BusinessPlanStrategicDirection bsd = new BusinessPlanStrategicDirection();



            BusinessPlanVm bvm = new BusinessPlanVm();
            ReportUtils ru = new ReportUtils();
            FinancialYear fy = new FinancialYear();
            fy = ru.getCurrentFinancialYear();
            bvm.businessPlan = new BusinessPlan();
            bvm.businessPlan = db.BusinessPlans.Where(b => b.closed == false).FirstOrDefault();
            bvm.mainBusinessAreas = bvm.getMainBusinessAreas(bvm.businessPlan.businessPlanId);

            return View(bvm);

        }

        public ActionResult CreateOfficeProgramIndicator(Guid officeProgramId, Guid keyInterventionAreaId)
        {
            ViewBag.officeId = db.OfficePrograms.Find(officeProgramId).amrefOfficeId;
            ViewBag.officeProgramId = officeProgramId;
            ViewBag.keyInterventionAreaId = keyInterventionAreaId;
            ViewBag.officeProgram = db.OfficePrograms.Find(officeProgramId);
            ViewBag.keyIntervention = db.KeyInterventionAreas.Find(keyInterventionAreaId);
            
            ViewBag.ProgramKeyInterventions = db.OfficeProgramIndicators.Where(i => i.officeProgramId == officeProgramId && i.keyInterventionAreaId == keyInterventionAreaId).ToList();

            return View();
        }

        [HttpPost]
        public ActionResult CreateOfficeProgramIndicator(Guid officeProgramId, Guid keyInterventionAreaId, String indicatorName)
        {
            OfficeProgramIndicator officeProgramIndicator = new OfficeProgramIndicator();

            string iname = db.Indicators.Where(i => i.indicatorName == indicatorName).Select(i => i.indicatorName).FirstOrDefault();
            if (iname != null)
            {
                officeProgramIndicator = db.OfficeProgramIndicators.Where(p => p.Indicators.indicatorName == iname && p.officeProgramId.Equals(officeProgramId)).FirstOrDefault();
                if (officeProgramIndicator != null)
                {
                    TempData["FailMessage"] = "Failed!! Indicator Name [" + iname + "] already Exists for this Project";
                    return RedirectToAction("CreateOfficeProgramIndicator", "BusinessPlan", new { officeProgramId = officeProgramId, keyInterventionAreaId=keyInterventionAreaId });
                }
                else if (officeProgramIndicator == null)
                {
                    Indicator indicator = new Indicator();
                    indicator = db.Indicators.Where(i => i.indicatorName == indicatorName).FirstOrDefault();
                    officeProgramIndicator = new OfficeProgramIndicator();
                    officeProgramIndicator.officeProgramIndicatorId = Guid.NewGuid();
                    officeProgramIndicator.officeProgramId = officeProgramId;
                    officeProgramIndicator.indicatorId = indicator.Id;
                    officeProgramIndicator.keyInterventionAreaId = keyInterventionAreaId;
                    db.OfficeProgramIndicators.Add(officeProgramIndicator);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Indicator Added Succesfully to the template";
                    return RedirectToAction("CreateOfficeProgramIndicator", "BusinessPlan", new { officeProgramId = officeProgramId, keyInterventionAreaId = keyInterventionAreaId });
                }
            }
            else if (iname == null)
            {
                TempData["FailMessage"] = "Sorry, either the indicator you typed does not exist or you have mistyped the name.  Kindly check again";

                return RedirectToAction("CreateOfficeProgramIndicator", "BusinessPlan", new { officeProgramId = officeProgramId, keyInterventionAreaId = keyInterventionAreaId });

            }


            //  ViewBag.indicatorTypeId = new SelectList(db.IndicatorTypes, "indicatorTypeId", "indicatorTypeName", reporttemplateindicator.indicatorTypeId);
            // ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", reporttemplateindicator.indicatorId);
            // ViewBag.indicatorReportTemplateId = new SelectList(db.IndicatorReportTemplates, "indicatorReportTemplateId", "indicatorReportTemplateName", reporttemplateindicator.indicatorReportTemplateId);
            return View(officeProgramIndicator);

        }


        public ActionResult ViewKeyInterventionIndicators(Guid keyInterventionAreaId)
        {


            return View(db.OfficeProgramIndicators.Where(k => k.keyInterventionAreaId == keyInterventionAreaId).ToList());
        }

        public ActionResult ViewKeyResultIndicators(Guid focusAreaId)
        {

            return View(db.FocusAreaIndicators.Where(f => f.focusAreaId == focusAreaId).ToList());
        }


        public ActionResult CreateProjectKeyIntervention(Guid officeProgramId)
        {
            ViewBag.officeId = db.OfficePrograms.Find(officeProgramId).amrefOfficeId;
            ViewBag.Program = db.OfficePrograms.Find(officeProgramId);
            ViewBag.officeProgramId = officeProgramId;

            BusinessPlanStrategicDirection bsd = new BusinessPlanStrategicDirection();



            BusinessPlanVm bvm = new BusinessPlanVm();
            ReportUtils ru = new ReportUtils();
            FinancialYear fy = new FinancialYear();
            fy = ru.getCurrentFinancialYear();
            bvm.businessPlan = new BusinessPlan();
            bvm.businessPlan = db.BusinessPlans.Where(b => b.closed == false).FirstOrDefault();
            bvm.mainBusinessAreas = bvm.getMainBusinessAreas(bvm.businessPlan.businessPlanId);

            return View(bvm);
        }

        [HttpPost]
        public ActionResult CreateStrategicDirectionObjective(StrategicDirectionObjective strategicDirectionObjective)
        {
            if (ModelState.IsValid)
            {
                db.StrategicDirectionObjectives.Add(strategicDirectionObjective);
                db.SaveChanges();
            }

            return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");
        }



        [HttpPost]
        public ActionResult CreateBusinessPlanKeyResult(BusinessPlanKeyResult keyResultarea)
        {
            if (ModelState.IsValid)
            {
                keyResultarea.businessPlanKeyResultId = Guid.NewGuid();
                db.BusinessPlanKeyResults.Add(keyResultarea);
                db.SaveChanges();
            }

            return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");
        }


        [HttpPost]
        public ActionResult CreateBusinessPlanKeyIntervention(BusinessPlanKeyIntervention businessPlanKeyIntervention)
        {
            if (ModelState.IsValid)
            {
                businessPlanKeyIntervention.businessPlanKeyInterventionId = Guid.NewGuid(); 

                db.BusinessPlanKeyInterventions.Add(businessPlanKeyIntervention);
                db.SaveChanges();
            }

            return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");
        }

        [HttpPost]
        public ActionResult CreateKeyInterventionArea(KeyInterventionArea k)
        {
            k.keyInterventionAreaId = Guid.NewGuid();

            db.KeyInterventionAreas.Add(k);
            db.SaveChanges();

            return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");

        }


        [HttpPost]
        public ActionResult EditStrategicDirectionObjective(StrategicDirectionObjective  strategicDirectionObjectives)
        {


                    db.Entry(strategicDirectionObjectives).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("TransitionBusinessPlan","BusinessPlan");
              
            
        }


        [HttpPost]
        public ActionResult EditBusinessPlanKeyResult(BusinessPlanKeyResult businessPlanKeyResult)
        {


            if (ModelState.IsValid)
            {
                string sdName = db.BusinessPlanKeyResults.Where(s => s.keyResult == businessPlanKeyResult.keyResult && s.businessPlanKeyResultId != businessPlanKeyResult.businessPlanKeyResultId).Select(s => s.keyResult).FirstOrDefault();
                string sdCode = db.BusinessPlanKeyResults.Where(s => s.keyResultCode == businessPlanKeyResult.keyResultCode && s.businessPlanKeyResultId != businessPlanKeyResult.businessPlanKeyResultId).Select(s => s.keyResultCode).FirstOrDefault();
                if (!String.IsNullOrEmpty(sdCode))
                {
                    TempData["FailMessage"] = "Failed!! Key Result with Code [" + sdCode + "] Exists.";
                    return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");
                }
                if (!String.IsNullOrEmpty(sdName))
                {
                    TempData["FailMessage"] = "Failed!! Key Result with Name [" + sdName + "] Exists.";
                    return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");

                }
                else
                {
                    db.Entry(businessPlanKeyResult).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessPlanKeyResult.businessPlanKeyResultId);
                    TempData["SuccessMessage"] = "Success!! Key Result Updated Successfully";
                    return RedirectToAction("TransitionBusinessPlan");
                }

            }
            return View(businessPlanKeyResult);
        }



        [HttpPost]
        public ActionResult EditBusinessPlanKeyIntervention(BusinessPlanKeyIntervention businessPlanKeyIntervention)
        {


            if (ModelState.IsValid)
            {
                string sdName = db.BusinessPlanKeyInterventions.Where(s => s.keyIntervention == businessPlanKeyIntervention.keyIntervention && s.businessPlanKeyInterventionId != businessPlanKeyIntervention.businessPlanKeyInterventionId).Select(s => s.keyIntervention).FirstOrDefault();
                string sdCode = db.BusinessPlanKeyInterventions.Where(s => s.keyInterventionCode == businessPlanKeyIntervention.keyInterventionCode && s.businessPlanKeyInterventionId != businessPlanKeyIntervention.businessPlanKeyInterventionId).Select(s => s.keyInterventionCode).FirstOrDefault();
                if (!String.IsNullOrEmpty(sdCode))
                {
                    TempData["FailMessage"] = "Failed!! Key Intervention with Code [" + sdCode + "] Exists.";
                    return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");
                }
                if (!String.IsNullOrEmpty(sdName))
                {
                    TempData["FailMessage"] = "Failed!! Key Intervention with Name [" + sdName + "] Exists.";
                    return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");

                }
                else
                {
                    db.Entry(businessPlanKeyIntervention).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessPlanKeyIntervention.businessPlanKeyInterventionId);
                    TempData["SuccessMessage"] = "Success!! Key Intervention Updated Successfully";
                    return RedirectToAction("TransitionBusinessPlan");
                }

            }
            return View(businessPlanKeyIntervention);
        }


        public ActionResult ApproveDepartmentUpdate(Guid officeDepartmentId, String month)
        {

            return View();
        }

        public ActionResult TransitionBusinessPlan()
        {
            BusinessPlanVm bvm = new BusinessPlanVm();
            ReportUtils ru = new ReportUtils();
            FinancialYear fy = new FinancialYear();
            fy = ru.getCurrentFinancialYear();
            bvm.businessPlan = new BusinessPlan();
            bvm.businessPlan = db.BusinessPlans.Where(b => b.closed == false).FirstOrDefault();
            bvm.mainBusinessAreas=bvm.getMainBusinessAreas(bvm.businessPlan.businessPlanId);
           
            return View(bvm);
        }


        public ActionResult TbpSummary()
        {
            
            BusinessPlanVm bvm = new BusinessPlanVm();
            ReportUtils ru = new ReportUtils();
            FinancialYear fy = new FinancialYear();
            fy = ru.getCurrentFinancialYear();
            bvm.businessPlan = new BusinessPlan();
            bvm.businessPlan = db.BusinessPlans.Where(b => b.closed == false).FirstOrDefault();
            bvm.mainBusinessAreas = bvm.getMainBusinessAreas(bvm.businessPlan.businessPlanId);
            bvm.mainBusinessAreas.OrderBy(b => b.strategicDirectionCode);
            return View(bvm);

        }


        public ActionResult EditBusinessPlanStrategicDirection(Guid Id)
        {
            BusinessPlanStrategicDirection bsd = new BusinessPlanStrategicDirection();
            bsd = db.BusinessPlanStrategicDirections.Find(Id);
            
            return View(bsd);
        }

        [HttpPost]

        public ActionResult EditBusinessPlanStrategicDirection(BusinessPlanStrategicDirection bsd)
        {

            db.Entry(bsd).State = EntityState.Modified;
            db.SaveChanges();

            return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");
        }


        public ActionResult DeleteBusinessPlanStrategicDirection(Guid id)
        {
            BusinessPlanStrategicDirection sdbp = new BusinessPlanStrategicDirection();
            sdbp = db.BusinessPlanStrategicDirections.Find(id);
            List<StrategicDirectionObjective> sdo = new List<StrategicDirectionObjective>();
            sdo = db.StrategicDirectionObjectives.Where(d => d.businessPlanStrategicDirectionId == id).ToList();
            foreach (var dd in sdo)
            {
                List<FocusArea> f = new List<FocusArea>();
                f = db.FocusAreas.Where(ff => ff.StrategicDirectionObjectiveId == dd.strategicDirectionObjectiveId).ToList();

                foreach(var fff in f)
                {
                    List<KeyInterventionArea> ii = new List<KeyInterventionArea>();
                    ii = db.KeyInterventionAreas.Where(i => i.focusAreaId == fff.focusAreaId).ToList();
                    db.KeyInterventionAreas.RemoveRange(ii);
                    db.SaveChanges();
                    db.FocusAreas.Remove(fff);
                    db.SaveChanges();
                }
                db.StrategicDirectionObjectives.Remove(dd);
                             
            }
            db.BusinessPlanStrategicDirections.Remove(sdbp);
            return RedirectToAction("TransitionBusinessPlan","BusinessPlan");
        }

        public ActionResult EditStrategicDirectionObjective(Guid Id)
        {
            StrategicDirectionObjective obj = new Models.StrategicDirectionObjective();
            obj = db.StrategicDirectionObjectives.Find(Id);
            return View(obj);
        }

        public ActionResult DeleteStrategicDirectionObjective(Guid id)
        {
            StrategicDirectionObjective sdo = new StrategicDirectionObjective();
            sdo = db.StrategicDirectionObjectives.Find(id);
            List<FocusArea> f = new List<FocusArea>();
            f = db.FocusAreas.Where(ff => ff.StrategicDirectionObjectiveId == sdo.strategicDirectionObjectiveId).ToList();

            foreach (var fff in f)
            {
                List<KeyInterventionArea> ii = new List<KeyInterventionArea>();
                ii = db.KeyInterventionAreas.Where(i => i.focusAreaId == fff.focusAreaId).ToList();
                db.KeyInterventionAreas.RemoveRange(ii);
                db.SaveChanges();
                db.FocusAreas.Remove(fff);
                db.SaveChanges();
            }
            db.StrategicDirectionObjectives.Remove(sdo);
            db.SaveChanges();

            return RedirectToAction("TransactionBusinessPlan", "BusinessPlan");
        }


        public ActionResult EditKeyResult(Guid Id)
        {
            FocusArea fa = new FocusArea();
            fa = db.FocusAreas.Find(Id);

            return View(fa);
        }

        [HttpPost]

        public ActionResult EditKeyResult(FocusArea fa)
        {

            db.Entry(fa).State = EntityState.Modified;
            db.SaveChanges();

            return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");
        }

        public ActionResult DeleteKeyResult(Guid id)
        {
            FocusArea fff = new FocusArea();
            fff = db.FocusAreas.Find(id);
            List<KeyInterventionArea> ii = new List<KeyInterventionArea>();
            ii = db.KeyInterventionAreas.Where(i => i.focusAreaId == fff.focusAreaId).ToList();
            db.KeyInterventionAreas.RemoveRange(ii);
            db.SaveChanges();
            db.FocusAreas.Remove(fff);
            db.SaveChanges();

            return RedirectToAction("TransactionBusinessPlan", "BusinessPlan");
        }

        public ActionResult EditKeyInterventionArea(Guid Id)
        {
            KeyInterventionArea ki = new KeyInterventionArea();
            ki = db.KeyInterventionAreas.Find(Id);

            return View(ki);
        }

        [HttpPost]

        public ActionResult EditKeyInterventionArea(KeyInterventionArea ki)
        {

            db.Entry(ki).State = EntityState.Modified;
            db.SaveChanges();

            return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");
        }


        public ActionResult DeleteKeyInterventionArea(Guid id)
        {
            KeyInterventionArea ki = new KeyInterventionArea();
            ki = db.KeyInterventionAreas.Find(id);
            db.KeyInterventionAreas.Remove(ki);
            db.SaveChanges();

            return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");

        }





        public ActionResult BusinessPlanSummary()
        {
           Guid businessplanId = new Guid("B51D4279-2276-4F4D-ACA4-BF0AFE8755E4");
            BusinessPlanDetail bp = new BusinessPlanDetail();
            bp.businessPlanStrategicDirections = bp.getBusinessStrategicDirectionById(businessplanId);
            bp.businessPlan = db.BusinessPlans.Find(businessplanId);
            bp.BpsdViewModel = bp.getBpStrategicDirectionViewModel(bp.businessPlanStrategicDirections);
            
            return View(bp);
        }

        [HttpPost]
        public ActionResult CreateBusinessArea(BusinessPlanStrategicDirection businessPlanStrategicDirection)
        {
            StrategicDirection sd = new StrategicDirection();

            sd.strategicDirectionId = Guid.NewGuid();
            sd.strategicDirectionName = businessPlanStrategicDirection.StrategicDirectionName;
            sd.StrategicDirectionNumber = businessPlanStrategicDirection.strategicDirectionCode;
            sd.strategicDirectionStatus = true;
            db.StrategicDirections.Add(sd);
            db.SaveChanges();

            businessPlanStrategicDirection.strategicDirectionId = sd.strategicDirectionId;
            businessPlanStrategicDirection.Id = Guid.NewGuid();
            db.BusinessPlanStrategicDirections.Add(businessPlanStrategicDirection);
            db.SaveChanges();



           //businessPlanStrategicDirection.Id = Guid.NewGuid();
           // businessPlanStrategicDirection.StrategicDirectionName = db.StrategicDirections.Where(s => s.strategicDirectionId == businessPlanStrategicDirection.strategicDirectionId).FirstOrDefault().strategicDirectionName;

           // db.BusinessPlanStrategicDirections.Add(businessPlanStrategicDirection);
           //db.SaveChanges();
           return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");
        }

       


        [HttpPost]
        public ActionResult CreateStrategicObjective(StrategicDirectionObjective s)

        {
            if (ModelState.IsValid)
            {
                s.strategicDirectionObjectiveId = Guid.NewGuid();
                db.StrategicDirectionObjectives.Add(s);
                db.SaveChanges();
            }
            return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");
           
        }


        [HttpPost]
        public ActionResult CreateBusinessPlan(BusinessPlan businessplan) {

            if (ModelState.IsValid)
            {
                string bpName = db.BusinessPlans.Where(b => b.businessPlanName == businessplan.businessPlanName).Select(b => b.businessPlanName).FirstOrDefault();

                if (!String.IsNullOrEmpty(bpName))
                {

                    TempData["FailMessage"] = "Failed!! Business Plan with Name [" + bpName + "] Exists.";
                    return View("Create");
                }


                else
                {
                    businessplan.businessPlanId = Guid.NewGuid();
                    db.BusinessPlans.Add(businessplan);
                    db.SaveChanges();
                //    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplan.businessPlanId);
                    TempData["SuccessMessage"] = "Success!! Business Plan Added Successfully";
                    return RedirectToAction("CreateMainBusinessArea", "BusinessPlan", new { businessPlanId = businessplan.businessPlanId });
                }
            }

            ViewBag.businessPlanStatusId = new SelectList(db.BusinessPlanStatus, "businessPlanstatusId", "statusName", businessplan.businessPlanStatusId);
            return View(businessplan);
             }

        [HttpPost]
        public ActionResult CreateMainBusinessArea(BusinessPlanStrategicDirection businessplanstrategicdirection) {

            if (ModelState.IsValid)
            {
                string sdName = db.StrategicDirections.Where(s => s.strategicDirectionName == businessplanstrategicdirection.StrategicDirectionName).Select(s => s.strategicDirectionName).FirstOrDefault();
                string sdBPName = db.BusinessPlanStrategicDirections.Where(s => s.StrategicDirectionName == businessplanstrategicdirection.StrategicDirectionName && s.businessPlanId == businessplanstrategicdirection.businessPlanId).Select(s => s.StrategicDirectionName).FirstOrDefault();
                string activeSD = db.StrategicDirections.Where(sd => sd.strategicDirectionName == businessplanstrategicdirection.StrategicDirectionName && sd.strategicDirectionStatus == false).Select(sd => sd.strategicDirectionName).FirstOrDefault();
                if (String.IsNullOrEmpty(sdName))
                {
                    TempData["FailMessage"] = "Failed!! Please select a valid Strategic Direction";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId });
                }
                if (!String.IsNullOrEmpty(sdBPName))
                {
                    TempData["FailMessage"] = "Failed!! Business Plan Strategic Direction with Name [" + sdBPName + "] Exists.";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId });
                }
                if (!String.IsNullOrEmpty(activeSD))
                {
                    TempData["WarningMessage"] = "The Strategic Direction [" + activeSD + "] is unavailable.";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId });
                }
                else
                {
                    businessplanstrategicdirection.Id = Guid.NewGuid();
                    businessplanstrategicdirection.strategicDirectionId = businessplanstrategicdirection.setSDId();
                    db.BusinessPlanStrategicDirections.Add(businessplanstrategicdirection);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplanstrategicdirection.Id);
                    TempData["SuccessMessage"] = "Success!! Business Plan Strategic Direction Added Successfully";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplanstrategicdirection.businessPlanId });
                }

            }

            ViewBag.businessPlanId = new SelectList(db.BusinessPlans, "businessPlanId", "businessPlanName", businessplanstrategicdirection.businessPlanId);
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName", businessplanstrategicdirection.strategicDirectionId);
            return View(businessplanstrategicdirection);
             }

        public ActionResult GlobalPerformance()
        {


            return View();
        }

        public ActionResult CountryBusinessPlan()
        {

            return View();
        }

        public ActionResult ProgramBusinessPlan()
        {

            return View();
        }

        public ActionResult ProgramPerformance()
        {


            return View();
        }


        public ActionResult CountryPerformance() 
        {

            return View();
        }

        //
        // GET: /ModBusinessPlan/BusinessPlan/Details/5

        public ViewResult Details(Guid id)
        {
            BusinessPlan businessplan = db.BusinessPlans.Find(id);
            return View(businessplan);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlan/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.businessPlanStatusId = new SelectList(db.BusinessPlanStatus.Where(b => b.statusActive == true).OrderBy(b=>b.statusName), "businessPlanstatusId", "statusName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add a business plan";
                return View();
            }
            
        } 

        //
        // POST: /ModBusinessPlan/BusinessPlan/Create

        [HttpPost]
        public ActionResult Create(BusinessPlan businessplan)
        {
            if (ModelState.IsValid)
            {
                string bpName = db.BusinessPlans.Where(b => b.businessPlanName == businessplan.businessPlanName).Select(b => b.businessPlanName).FirstOrDefault();

                if (!String.IsNullOrEmpty(bpName))
                {

                    TempData["FailMessage"] = "Failed!! Business Plan with Name [" + bpName + "] Exists.";
                    return View("Create");
                }
                
                    
                    else
                    {
                        businessplan.businessPlanId = Guid.NewGuid();
                        db.BusinessPlans.Add(businessplan);
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplan.businessPlanId);
                        TempData["SuccessMessage"] = "Success!! Business Plan Added Successfully";
                        return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplan.businessPlanId });
                    }
            }

            ViewBag.businessPlanStatusId = new SelectList(db.BusinessPlanStatus, "businessPlanstatusId", "statusName", businessplan.businessPlanStatusId);
            return View(businessplan);
        }
        
        //
        // GET: /ModBusinessPlan/BusinessPlan/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                BusinessPlan businessplan = db.BusinessPlans.Find(id);
                ViewBag.businessPlanStatusId = new SelectList(db.BusinessPlanStatus.Where(b => b.statusActive == true).OrderBy(b => b.statusName), "businessPlanstatusId", "statusName", businessplan.businessPlanStatusId);
                return View(businessplan);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit a business plan";
                return View();
            }
            
        }

        //
        // POST: /ModBusinessPlan/BusinessPlan/Edit/5

        [HttpPost]
        public ActionResult Edit(BusinessPlan businessplan)
        {
            if (ModelState.IsValid)
            {
                string bpName = db.BusinessPlans.Where(b => b.businessPlanName == businessplan.businessPlanName && b.businessPlanId!=b.businessPlanId).Select(b => b.businessPlanName).FirstOrDefault();

                if (!String.IsNullOrEmpty(bpName))
                {

                    TempData["FailMessage"] = "Failed!! Business Plan with Name [" + bpName + "] Exists.";
                    return View("Edit");
                }
                else
                {
                    db.Entry(businessplan).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplan.businessPlanId);
                    TempData["SuccessMessage"] = "Business Plan Updated Successfully";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplan.businessPlanId });
                }
               
            }
            ViewBag.businessPlanStatusId = new SelectList(db.BusinessPlanStatus, "businessPlanstatusId", "statusName", businessplan.businessPlanStatusId);
            return View(businessplan);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlan/Delete/5


        [HttpPost]
        public ActionResult CreateKeyResultArea(FocusArea f)
        {
            f.focusAreaId = Guid.NewGuid();
            db.FocusAreas.Add(f);
            db.SaveChanges();

            return RedirectToAction("TransitionBusinessPlan", "BusinessPlan");

        }








        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                BusinessPlan businessplan = db.BusinessPlans.Find(id);
                //ViewBag.businessPlanStatusId = new SelectList(db.BusinessPlanStatus.Where(b => b.statusActive == true).OrderBy(b => b.statusName), "businessPlanstatusId", "statusName", businessplan.businessPlanStatusId);
                return View(businessplan);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete a business plan";
                return View();
            }
        }

        //
        // POST: /ModBusinessPlan/BusinessPlan/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            BusinessPlan businessplan = db.BusinessPlans.Find(id);
            db.BusinessPlans.Remove(businessplan);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplan.businessPlanId);
            TempData["SuccessMessage"] = "Business Plan Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}