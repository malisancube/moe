using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;
using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using Aims.ViewModel;
using Aims.Areas.ModMonitoring.Models.Targets;
using Aims.Areas.ModMonitoring.Models.IndicatorReports;
using System.Reflection;
using System.Text;
using Rotativa;
using Aims.Areas.ModMonitoring.Models.Actuals;
using Aims.Areas.ModIndicator.ViewModel;
using Aims.Core;
using Aims.Web.Areas.ModIndicator.Models;
using Aims.Web.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModAmrefOffice.Models;

namespace Aims.Areas.ModIndicator.Controllers
{
    public class IndicatorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();
        protected string toMail, MailSubject, MailMessage;
        private IEntityRepository<Aggregator> _aggregatorRepository;
        private IEntityRepository<ProjectIndicator> _projectIndicatorRepository;

        //
        // GET: /ModIndicator/Indicator/

        public IndicatorController(IEntityRepository<Aggregator> aggregatorRepository, IEntityRepository<ProjectIndicator> projectIndicatorRepository)
        {
            _aggregatorRepository = aggregatorRepository;
            _projectIndicatorRepository = projectIndicatorRepository;
        }

        public ViewResult Index(Guid officeId)
        {
            var indicators = db.Indicators.Include(i => i.IndicatorStatuses);
            ViewBag.officeId = officeId;
            /*toMail = "richemmanu@gmail.com,calvinmwalo@gmail.com,oliver.mwalo@amref.org";
            MailSubject = "RE:-Testing-Email Function";
            MailMessage = "<p>Hello,</p><p>This is to test email functionality<br/>Ignore this message.</p/><p>Should allow html formarting eg: <b>Bold</b><em> and so on.</em></p>";

            //passing parameters to email method
            MailTransport mailer = new MailTransport();
            mailer.sendMessage(toMail, MailSubject, MailMessage);*/

            return View(indicators.ToList());
        }

        public ActionResult AddProgramSubIndicator(Guid officeProgramIndicatorId)
        {
            OfficeProgram op = new OfficeProgram();
            
            return View();
        }
        //Adding integrated indicator components
        public ActionResult ProgramMonitoringIndicatorList(Guid officeProgramId)
        {
            ViewBag.officeProgramId = officeProgramId;
            ViewBag.officeId = db.OfficePrograms.Find(officeProgramId).amrefOfficeId;
            List<ProgramIndicatorSubIndicator> pmi = new List<ProgramIndicatorSubIndicator>();
            pmi = db.ProgramIndicatorSubIndicators.Where(p => p.ProgramMonitoringIndicators.officeProgramId == officeProgramId).ToList();
            return View(pmi);
        }

        public ActionResult EditIndicatorDisaggregator(Guid indicatorId, Guid officeId)
        {

            ViewBag.indicator = db.Indicators.Find(indicatorId);
            ViewBag.disaggregators = db.Disaggregators.ToList();
            List<IndicatorDisaggregator> indicatorDisaggregator = db.IndicatorDisaggregators.Where(d => d.indicatorId == indicatorId).ToList();

            return View(indicatorDisaggregator);
        }

        public ActionResult AggregatorList()
        {
            List<Aggregator> aggregator = _aggregatorRepository.GetAll().ToList();
            return View(aggregator);
        }

        public ActionResult CreateAggregator()
        {

            return View();
        }


        public ActionResult CreatePrimaryIndicator()
        {
            List<Indicator> indicators = new List<Indicator>();
            indicators = db.Indicators.ToList();

            return View(indicators);
        }


        public ActionResult CreateSubIndicators(Guid indicatorId)
        {
            ViewBag.indicatorId = indicatorId;
            List<Indicator> indicators = new List<Indicator>();
            indicators = db.Indicators.ToList();

            return View(indicators);
        }


        [HttpPost]
        public ActionResult CreateSubindicators(List<Guid> subindicatorId, Guid primaryIndicatorId)
        {
            foreach (var item in subindicatorId)
            {
                IndicatorSubIndicator isub = new IndicatorSubIndicator();
                isub.Id = Guid.NewGuid();
                isub.primaryIndicatorId = primaryIndicatorId;
                isub.subIndicatorId = item;

                db.IndicatorSubIndicators.Add(isub);
                db.SaveChanges();

            }

            return RedirectToAction("CreateSubIndicators", new { indicatorId = primaryIndicatorId });
        }
        [HttpPost]
        public ActionResult CreateAggregator(Aggregator aggregator)
        {
            aggregator.Id = Guid.NewGuid();
            _aggregatorRepository.Add(aggregator);

            _aggregatorRepository.Save();
            return RedirectToAction("AggregatorList");
        }


        public ActionResult CreateAggregatorDisaggregator(Guid aggregatorId)
        {
            ViewBag.aggregatorId = aggregatorId;
            ViewBag.aggregator = db.Aggregators.Find(aggregatorId);

            ViewBag.Disaggregators = db.Disaggregators.ToList();
            return View();
        }

        public ActionResult ViewAggregatorDisaggregator(Guid aggregatorId)
        {
            ViewBag.aggregatorId = aggregatorId;
            ViewBag.aggregator = db.Aggregators.Find(aggregatorId);

            ViewBag.Disaggregators = db.AggregatorDisaggregators.Where(g => g.aggregatorId == aggregatorId).Select(i=>i.Disaggregators).ToList();
            return View();
        }

        [HttpPost]
        public ActionResult CreateAggregatorDisaggregator(Guid aggregatorId, List<Guid> disaggregatorId)
        {
            foreach (var item in disaggregatorId)
            {
                AggregatorDisaggregator ag = new AggregatorDisaggregator();
                ag.Id = Guid.NewGuid();
                ag.disaggregatorId = item;
                ag.aggregatorId = aggregatorId;

                db.AggregatorDisaggregators.Add(ag);
                db.SaveChanges();
            }

            return RedirectToAction("ViewAggregatorDisaggregator", "Indicator", new { aggregatorId=aggregatorId});

        }


        [HttpPost]
        public ActionResult CreateProgramMonitoringIndicator(Guid officeProgramId, String indicatorName)
        {

            ViewBag.officeProgramId = officeProgramId;
            ViewBag.officeId = db.OfficePrograms.Find(officeProgramId).amrefOfficeId;
            Indicator indicator = new Indicator();
            indicator = db.Indicators.Where(i => i.indicatorName == indicatorName).FirstOrDefault();
            ProgramIndicatorSubIndicator pisi = new ProgramIndicatorSubIndicator();
            ProgramMonitoringIndicator pmi = new ProgramMonitoringIndicator();
            List<ProgramMonitoringIndicator> testpmi = new List<ProgramMonitoringIndicator>();

            testpmi = db.ProgramMonitoringIndicators.Where(p => p.indicatorId == indicator.Id && p.officeProgramId == officeProgramId).ToList();
            if (testpmi.Count()>0)
            {
                return RedirectToAction("ProgramMonitoringIndicatorList", "Indicator", new { officeProgramId = officeProgramId });

            }

            pmi.Id = Guid.NewGuid();
            pmi.officeProgramId = officeProgramId;
            pmi.indicatorId = indicator.Id;
            pmi.active = true;
            db.ProgramMonitoringIndicators.Add(pmi);
            db.SaveChanges();

            pisi.Id = Guid.NewGuid();
            pisi.programMonitoringIndicatorId = pmi.Id;
            pisi.indicatorId = pmi.indicatorId;
            db.ProgramIndicatorSubIndicators.Add(pisi);
            db.SaveChanges();
            return RedirectToAction("ProgramMonitoringIndicatorList", "Indicator", new { officeProgramId = officeProgramId });
          //  db.ProgramMonitoringIndicators.a

            
        }

        public ActionResult DeleteProgramIndicator(Guid Id)
        {
            ProgramMonitoringIndicator pmi = new ProgramMonitoringIndicator();
            pmi = db.ProgramMonitoringIndicators.Find(Id);
            ViewBag.officeProgramId = pmi.officeProgramId;
            db.ProgramMonitoringIndicators.Remove(pmi);

            return RedirectToAction("CreateProgramMonitoringIndicator",new { officeProgramId=@ViewBag.officeProgramId});
        }
        //End of integrated indicator components
























        public ActionResult IndicatorsToPdf()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorized = authorized;
            var indicators = db.Indicators.Include(i => i.IndicatorStatuses);

            return new ViewAsPdf(indicators.ToList());
        }

        public ActionResult removeDuplicateIndicators()
        {
            List<Indicator> allIndicators = new List<Indicator>();
            List<Indicator> duplicateIndicators = new List<Indicator>();
            allIndicators = db.Indicators.ToList();
            foreach (var item in allIndicators)
            {
                int idCount = db.Indicators.Where(i => i.indicatorName.Equals(item.indicatorName)).Count();

                if (idCount > 1)
                {
                    duplicateIndicators.Add(item);
                }

            }


            return View(allIndicators);

        }
        //
        // GET: /ModIndicator/Indicator/IndicatorExport?exportTo=

        public ViewResult IndicatorExport(String exportTo)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorized = authorized;
            var indicators = db.Indicators.Include(i => i.IndicatorStatuses);

            //object to get the file type to download
            object exportToFile = new StringBuilder(exportTo.ToUpper()).ToString();

            //for excel format
            if (exportToFile.Equals("CSV"))
            {
                ViewBag.fileExtension = "xls";
                ViewBag.contentType = "vnd.ms-excel";
            }
            //for word format
            else if (exportToFile.Equals("DOC"))
            {
                ViewBag.fileExtension = "doc";
                ViewBag.contentType = "vnd.word";
            }

            //allow by default for word/excel no null allowed
            else
            {
                ViewBag.fileExtension = "doc";
                ViewBag.contentType = "vnd.word";
            }
            return View(indicators.ToList());
        }

        //
        // GET: /ModIndicator/Indicator/Details/5
        //public ActionResult GeneratePDF()
        //{
        //    return new Rotativa.ActionAsPdf("Index");
        //}

        public ActionResult IndicatorDetail(Guid indicatorId)
        {

            IndicatorDetail indicatorDetail = new IndicatorDetail();
            indicatorDetail.indicator = indicatorDetail.getIndicatorById(indicatorId);
            indicatorDetail.IndicatorAggregators = indicatorDetail.getIndicatorAggregatorsById(indicatorId);
            indicatorDetail.IndicatorAliases = indicatorDetail.getIndicatorAliasById(indicatorId);
            indicatorDetail.IndicatorReferences = indicatorDetail.getReferencesById(indicatorId);
            indicatorDetail.HealthSystemBlockIndicators = indicatorDetail.getHealthSystemBlocksById(indicatorId);
            indicatorDetail.StrategicDirectionIndicators = indicatorDetail.getStrategicDirectionsById(indicatorId);

            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorized = authorized;
            return View(indicatorDetail);
        }

        public ActionResult EditProjectIndicator(Guid Id)
        {
            ProjectIndicator pi = new ProjectIndicator();
            pi = db.ProjectIndicators.Find(Id);
           // ViewBag.officeId = officeId;
            ViewBag.indicatorTypeId = db.IndicatorTypes.ToList();
            ViewBag.projectId = pi.projectId;//new SelectList(db.Projects.Where(p=>p.Id.Equals(Id)), "Id", "projectShortTitle");
            ViewBag.project = db.Projects.Find(pi.projectId);
            ViewBag.projectTitle = db.Projects.Find(pi.projectId).projectShortTitle;
            ViewBag.aggregatorId = db.Aggregators.ToList();
            return View(pi);

        }

  
        

        public ActionResult EditIndicatorDetail(Guid indicatorId, Guid officeId)
        {
            ViewBag.officeId = officeId;

            IndicatorDetail indicatorDetail = new IndicatorDetail();
            indicatorDetail.indicator = indicatorDetail.getIndicatorById(indicatorId);
            indicatorDetail.IndicatorAggregators = indicatorDetail.getIndicatorAggregatorsById(indicatorId);
            indicatorDetail.IndicatorAliases = indicatorDetail.getIndicatorAliasById(indicatorId);
            indicatorDetail.IndicatorReferences = indicatorDetail.getReferencesById(indicatorId);
            indicatorDetail.HealthSystemBlockIndicators = indicatorDetail.getHealthSystemBlocksById(indicatorId);
            indicatorDetail.StrategicDirectionIndicators = indicatorDetail.getStrategicDirectionsById(indicatorId);
            indicatorDetail.Aggregators = indicatorDetail.getAggregators();
            ViewBag.agencyId = new SelectList(db.Agencies, "agencyId", "agencyName");
            return View(indicatorDetail);


        }
























        public ViewResult Details(Guid id)
        {

            Indicator indicator = db.Indicators.Find(id);

            return View(indicator);
        }

        //
        // GET: /ModIndicator/Indicator/Create

        public ActionResult Create(Guid officeId)
        {
            ViewBag.officeId = officeId;
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());

            ViewBag.indicatorStatusId = new SelectList(db.IndicatorStatus, "indicatorStatusId", "indicatorStatusName");
            return View();


        }


        [HttpPost]
        public ActionResult Create(Indicator indicator, Guid officeId)
        {
            if (ModelState.IsValid)
            {
                string name = db.Indicators.Where(i => i.indicatorDescription == indicator.indicatorDescription && i.indicatorName == indicator.indicatorName).Select(i => i.indicatorName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    indicator = db.Indicators.Where(i => i.indicatorDescription == indicator.indicatorDescription && i.indicatorName == indicator.indicatorName).FirstOrDefault();
                    TempData["FailMessage"] = "Failed!! Indicator with name[" + name + "] Exists";
                    ViewBag.indicatorStatusId = new SelectList(db.IndicatorStatus, "indicatorStatusId", "indicatorStatusName");
                    return View("IndicatorDetail","Indicator", new { indicatorId=indicator.Id, officeId=officeId});
                }
                else
                {
                    //indicator.indicatorId = Guid.NewGuid();
                    indicator.Id = Guid.NewGuid();
                    db.Indicators.Add(indicator);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), indicator.Id);
                    TempData["SuccessMessage"] = "Success!! Indicator Added Successfully";
                    return RedirectToAction("EditIndicatorDetail", "Indicator", new { indicatorId = indicator.Id, officeId=officeId });
                }

            }

            ViewBag.indicatorStatusId = new SelectList(db.IndicatorStatus, "indicatorStatusId", "indicatorStatusName", indicator.indicatorStatusId);
            return View(indicator);
        }






        public ActionResult AddStrategicDirectionObjectiveIndicator()
        {
            List<StrategicDirectionObjectiveIndicator> sdOIndicator = new List<StrategicDirectionObjectiveIndicator>();

            sdOIndicator = db.StrategicDirectionObjectiveIndicators.ToList();

            ViewBag.StrategicDirectionObjectiveId = new SelectList(db.StrategicDirectionObjectives, "StrategicDirectionObjectiveId", "strategicDirectionObjective");
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName");

            return View(sdOIndicator);
        }













        public JsonResult LoadIndicators(string term)
        {
            var indicatorlist = (from i in db.Indicators where i.indicatorName.ToLower().Contains(term.ToLower()) || i.indicatorDescription.Contains(term) select new { indicatorName = i.indicatorName, indicatorId = i.Id }).Distinct().ToList();
            return Json(indicatorlist, JsonRequestBehavior.AllowGet);
        }

       
        public JsonResult LoadDisaggregators(Guid aggregatorId)
        {
           
            List<Disaggregator> disaggregators=(from d in db.AggregatorDisaggregators where d.aggregatorId == aggregatorId select d.Disaggregators).ToList();
            var disaggregatorData = disaggregators.Select(d => new SelectListItem { Text = d.disaggregatorDescription.ToString(), Value = d.Id.ToString() });
            return Json(disaggregatorData, JsonRequestBehavior.AllowGet);
           // List<Disaggregator> disaggregators = new List<Disaggregator>();
           // Aggregator aggregator = new Aggregator();
           // aggregator = db.Aggregators.Where(g => g.aggregatorDescription.ToLower() == term.ToLower()).FirstOrDefault();
           // disaggregators = db.AggregatorDisaggregators.Where(a => a.disaggregatorId == aggregator.Id).Select(a => a.Disaggregators).ToList();
           //// disaggregators = (from i in db.AggregatorDisaggregators where i.aggregatorId==aggregator.Id  select new { disaggregatorName = i.Disaggregators.disaggregatorDescription, disaggregatorId = i.Disaggregators.Id }).Distinct().ToList();
           // return Json(disaggregators, JsonRequestBehavior.AllowGet);
        }


        public ActionResult ReCreate(Guid indicatorId)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                ViewBag.indicatorId = indicatorId;
                ViewBag.indicatorStatusId = new SelectList(db.IndicatorStatus, "indicatorStatusId", "indicatorStatusName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this resource";
                return View();
            }

        }

        //
        // POST: /ModIndicator/Indicator/Create

        [HttpPost]
        public ActionResult reCreate(Indicator indicator)
        {
            if (ModelState.IsValid)
            {
                string name = db.Indicators.Where(i => i.indicatorDescription == indicator.indicatorDescription && i.indicatorName == indicator.indicatorName).Select(i => i.indicatorName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Indicator with name[" + name + "] Exists";
                    ViewBag.indicatorStatusId = new SelectList(db.IndicatorStatus, "indicatorStatusId", "indicatorStatusName");
                    return View("Create");
                }
                else
                {
                    //indicator.indicatorId = Guid.NewGuid();
                    db.Indicators.Add(indicator);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), indicator.Id);
                    TempData["SuccessMessage"] = "Success!! Indicator Added Successfully";
                    return RedirectToAction("EditIndicatorDetail", "Indicator", new { indicatorId = indicator.Id });
                }

            }

            ViewBag.indicatorStatusId = new SelectList(db.IndicatorStatus, "indicatorStatusId", "indicatorStatusName", indicator.indicatorStatusId);
            return View(indicator);
        }



        public ActionResult MergeIndicator()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                List<Indicator> indicators = db.Indicators.ToList();
                ViewBag.parentIndicator = new SelectList(db.Indicators, "indicatorId", "indicatorName");
                return View(indicators);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this resource";
                return View();
            }

        }

        [HttpPost]
        public ActionResult MergeIndicator(string indicatorName, List<Guid> childIndicators)
        {
            Indicator inn = new Indicator();
            Guid parentIndicator;
            inn = db.Indicators.Where(p => p.indicatorName == indicatorName).FirstOrDefault();
            if (inn == null)
            {
                TempData["FailMessage"] = "Failed!! Indicator Name [" + indicatorName + "] does not exist";
                return RedirectToAction("MergeIndicator", "Indicator");
            }
            else
            {
                parentIndicator = inn.Id;
            }

            foreach (var item in childIndicators)
            {
                List<IndicatorAggregator> indicatorAggregators = new List<IndicatorAggregator>();
                List<IndicatorDisaggregator> indicatorDisaggregators = new List<IndicatorDisaggregator>();
                IndicatorAlias indicatorAlias = new IndicatorAlias();
                List<IndicatorReference> indicatorReferences = new List<IndicatorReference>();
                List<IndicatorReportTemplate> indicatorReportTemplate = new List<IndicatorReportTemplate>();
                List<MonthlyTarget> monthlyTarget = new List<MonthlyTarget>();
                List<MonthlyActual> monthlyActuals = new List<MonthlyActual>();
                List<ProjectIndicator> projectIndicators = new List<ProjectIndicator>();

                indicatorAlias.indicatorAliasId = item;
                indicatorAlias.indicatorDescription = db.Indicators.Find(item).indicatorDescription;
                indicatorAlias.indicatorId = parentIndicator;
                indicatorAlias.indicatorName = db.Indicators.Find(item).indicatorName;

                db.IndicatorAlias.Add(indicatorAlias);
                db.SaveChanges();

                indicatorAggregators = db.IndicatorAggregators.Where(d => d.indicatorId == item).ToList();
                indicatorDisaggregators = db.IndicatorDisaggregators.Where(d => d.indicatorId == item).ToList();
                indicatorReferences = db.IndicatorReferences.Where(d => d.indicatorId == item).ToList();
                monthlyActuals = db.MonthlyActuals.Where(m => m.IndicatorDisaggregators.indicatorId == item).ToList();
                monthlyTarget = db.MonthlyTargets.Where(m => m.indicatorId == item).ToList();
                projectIndicators = db.ProjectIndicators.Where(i => i.indicatorId == item).ToList();

                foreach (var ia in indicatorAggregators)
                {
                    List<IndicatorAggregator> parentAggregators = new List<IndicatorAggregator>();
                    parentAggregators = db.IndicatorAggregators.Where(a => a.indicatorId == parentIndicator && a.aggregatorId == ia.aggregatorId).ToList();

                    if (parentAggregators.Count() == 0)
                    {
                        ia.indicatorId = parentIndicator;
                        db.IndicatorAggregators.Add(ia);
                        db.SaveChanges();
                    }


                }

                foreach (var ia in indicatorDisaggregators)
                {
                    List<IndicatorDisaggregator> parentDisaggregators = new List<IndicatorDisaggregator>();
                    parentDisaggregators = db.IndicatorDisaggregators.Where(a => a.indicatorId == parentIndicator && a.disaggregatorId == ia.disaggregatorId).ToList();

                    if (parentDisaggregators.Count() == 0)
                    {
                        ia.indicatorId = parentIndicator;
                        db.IndicatorDisaggregators.Add(ia);
                        db.SaveChanges();
                    }

                }
                foreach (var ia in indicatorReferences)
                {
                    List<IndicatorReference> parentReference = new List<IndicatorReference>();
                    parentReference = db.IndicatorReferences.Where(a => a.indicatorId == parentIndicator && a.agencyId == ia.agencyId).ToList();

                    if (parentReference.Count() == 0)
                    {
                        ia.indicatorId = parentIndicator;
                        db.IndicatorReferences.Add(ia);
                        db.SaveChanges();
                    }


                }

                foreach (var ia in projectIndicators)
                {
                    List<ProjectIndicator> parentProjectIndicator = new List<ProjectIndicator>();
                    parentProjectIndicator = db.ProjectIndicators.Where(a => a.indicatorId == parentIndicator && a.projectId == ia.projectId).ToList();

                    if (parentProjectIndicator.Count() == 0)
                    {
                        ia.indicatorId = parentIndicator;
                        db.ProjectIndicators.Add(ia);
                        db.SaveChanges();
                    }


                }


                foreach (var ia in monthlyActuals)
                {
                    List<MonthlyActual> parentActual = new List<MonthlyActual>();
                    parentActual = db.MonthlyActuals.Where(a => a.IndicatorDisaggregators.indicatorId == parentIndicator).ToList();

                    if (parentActual.Count() > 0)
                    {
                        ia.IndicatorDisaggregators.indicatorId = parentIndicator;
                        db.Entry(ia).State = EntityState.Modified;
                        db.SaveChanges();

                    }


                }

                foreach (var ia in monthlyTarget)
                {
                    List<MonthlyTarget> parentTarget = new List<MonthlyTarget>();
                    parentTarget = db.MonthlyTargets.Where(a => a.indicatorId == parentIndicator).ToList();

                    if (parentTarget.Count() > 0)
                    {
                        ia.indicatorId = parentIndicator;
                        db.Entry(ia).State = EntityState.Modified;
                        db.SaveChanges();

                    }


                }

                Indicator indicator = new Indicator();
                indicator = db.Indicators.Find(item);
                db.Indicators.Remove(indicator);
                db.SaveChanges();

            }            //foreach (var item in childIndicators)
                         //{
                         //    List<IndicatorAggregator> ia = db.IndicatorAggregators.Where(i => i.indicatorId == item).ToList();
                         //    List<IndicatorDisaggregator> id = db.IndicatorDisaggregators.Where(i => i.indicatorId == item).ToList();
                         //    List<IndicatorAlias> il = db.IndicatorAlias.Where(i => i.indicatorId == item).ToList();
                         //    List<IndicatorReference> ir = db.IndicatorReferences.Where(i => i.indicatorId == item).ToList();
                         //    List<ReportTemplateIndicator> rt = db.ReportTemplateIndicators.Where(r => r.indicatorId == item).ToList();
                         //    List<MonthlyTarget> mt = db.MonthlyTargets.Where(m => m.indicatorId == item).ToList();

            //    foreach (var indicatoraggregator in ia)
            //    {
            //        if (indicatoraggregator.indicatorId != parentIndicator)
            //        {
            //            indicatoraggregator.indicatorId = parentIndicator;
            //            db.Entry(indicatoraggregator).State = EntityState.Modified;
            //            db.SaveChanges();
            //        }
            //    }
            //    foreach (var indicatordisaggregator in id)
            //    {
            //        if (indicatordisaggregator.indicatorId != parentIndicator)
            //        {
            //            indicatordisaggregator.indicatorId = parentIndicator;
            //            db.Entry(indicatordisaggregator).State = EntityState.Modified;
            //            db.SaveChanges();
            //        }
            //    }
            //    foreach (var indicatoralias in il)
            //    {
            //        if (indicatoralias.indicatorId != parentIndicator)
            //        {
            //            indicatoralias.indicatorId = parentIndicator;
            //            db.Entry(indicatoralias).State = EntityState.Modified;
            //            db.SaveChanges();
            //        }
            //    }
            //    foreach (var indicatorreference in ir)
            //    {
            //        if (indicatorreference.indicatorId != parentIndicator)
            //        {
            //            indicatorreference.indicatorId = parentIndicator;
            //            db.Entry(indicatorreference).State = EntityState.Modified;
            //            db.SaveChanges();
            //        }
            //    }
            //    foreach (var reporttemplate in rt)
            //    {
            //        if (reporttemplate.indicatorId != parentIndicator)
            //        {
            //            reporttemplate.indicatorId = parentIndicator;
            //            db.Entry(reporttemplate).State = EntityState.Modified;
            //            db.SaveChanges();
            //        }
            //    }
            //    foreach (var monthlytarget in mt)
            //    {
            //        if (monthlytarget.indicatorId != parentIndicator)
            //        {
            //            monthlytarget.indicatorId = parentIndicator;
            //            db.Entry(monthlytarget).State = EntityState.Modified;
            //            db.SaveChanges();
            //        }
            //    }
            //    Indicator indicator = db.Indicators.Find(item);
            //    db.Indicators.Remove(indicator);
            //    db.SaveChanges();

            return RedirectToAction("MergeIndicator");
        }



       
        // GET: /ModIndicator/Indicator/Edit/5
        public ActionResult ProjectIndicatorList(Guid projectId)
        {
            ViewBag.projectId = projectId;
            ViewBag.project = db.Projects.Find(projectId);

            ViewBag.projectTitle = db.Projects.Find(projectId).projectShortTitle;
            List<ProjectIndicator> pi = new List<ProjectIndicator>();
            pi = db.ProjectIndicators.Where(p => p.projectId == projectId).GroupBy(p=>p.indicatorId).Select(g=>g.FirstOrDefault()).ToList();
            foreach (var item in pi)
            {
                item.firstDisaggregator = db.Disaggregators.Find(item.disaggregator1);
                item.secondDisaggregator = db.Disaggregators.Find(item.disaggregator2);
            }
            return View(pi);
        }


        public ActionResult CreateProjectIndicator(Guid projectIndicatorId)
        {
            List<ProjectIndicator> projectindicator = new List<ProjectIndicator>();
            ProjectIndicator p = new ProjectIndicator();
            p = db.ProjectIndicators.Find(projectIndicatorId);

            ViewBag.aggregatorList = db.Aggregators.ToList();

            projectindicator = db.ProjectIndicators.Where(pp => pp.projectId == p.projectId && pp.indicatorId == p.indicatorId).ToList();

            foreach (var item in projectindicator)
            {
                if (item.disaggregator1 != null)
                {
                    item.firstDisaggregator = db.Disaggregators.Find(item.disaggregator1);
                }
                if (item.disaggregator2 != null)
                {
                    item.secondDisaggregator = db.Disaggregators.Find(item.disaggregator2);
                }
            }
            ViewBag.projectId = p.projectId;
            ViewBag.ProjectIndicator = p;
            ViewBag.disaggregatorId = new SelectList(db.Disaggregators.OrderBy(item => item.disaggregatorDescription), "Id", "disaggregatorDescription");

            return View(projectindicator);
        }

        [HttpPost]
        public ActionResult CreateProjectIndicator(ProjectIndicator projectIndicator)
        {
            if (ModelState.IsValid)
            {
                projectIndicator.Id = Guid.NewGuid();
                db.ProjectIndicators.Add(projectIndicator);
                db.SaveChanges();
                return RedirectToAction("CreateProjectIndicator", new { projectIndicatorId = projectIndicator.Id });
            }
            return View();
        }


        public ActionResult AggregatorDetail(Guid id)
        {
            List<AggregatorDisaggregator> ad = new List<AggregatorDisaggregator>();

            ad = db.AggregatorDisaggregators.Where(g => g.aggregatorId == id).ToList();
            // ViewBag.disaggregatorId=new SelectList("disaggregatorId",)
            return View(ad);
        }
        [HttpPost]
        public ActionResult EditAggregatorDetail(AggregatorDisaggregator aggregatorDisaggregator)
        {
            if (ModelState.IsValid)
            {

                db.Entry(aggregatorDisaggregator).State = EntityState.Modified;
                db.SaveChanges();
                ViewBag.disaggregatorId = new SelectList(db.Disaggregators, "disaggregatorId", "disaggregatorDescription");

                return RedirectToAction("AggregatorDetail", "Indicator", new { id = aggregatorDisaggregator.aggregatorId });
            }
            return View();
        }

        public ActionResult MakeAggregatorDefault(Guid id)
        {
            List<Aggregator> aggregators = new List<Aggregator>();
            Aggregator aggregator = new Aggregator();
            aggregator = db.Aggregators.Find(id);

            aggregators = db.Aggregators.ToList();
            if (aggregators.Where(a => a.defaultAggregator == true).Count() > 1)
            {
                foreach (var item in aggregators)
                {
                    item.defaultAggregator = false;
                    db.Entry(item).State = EntityState.Modified;
                    db.SaveChanges();
                }

                aggregator.defaultAggregator = true;
                db.Entry(aggregator).State = EntityState.Modified;
                db.SaveChanges();
            }
            else if (aggregators.Where(a => a.defaultAggregator == true).Count() == 0)
            {

                aggregator.defaultAggregator = true;
                db.Entry(aggregator).State = EntityState.Modified;
                db.SaveChanges();
            }

            return RedirectToAction("AggregatorList");
        }



        public ActionResult Edit(Guid id, Guid officeId)
        {
                ViewBag.officeId = officeId;
                Indicator indicator = db.Indicators.Find(id);
            //   ViewBag.indicatorStatusId = new SelectList(db.IndicatorStatus, "indicatorStatusId", "indicatorStatusName", indicator.indicatorStatusId);
            ViewBag.indicatorStatus = db.IndicatorStatus.ToList();
            return View(indicator);
           
           

        }

        //
        // POST: /ModIndicator/Indicator/Edit/5

        [HttpPost]
        public ActionResult Edit(Indicator indicator, Guid officeId)
        {
            ViewBag.officeId=officeId;
            if (ModelState.IsValid)
            {
                string name = db.Indicators.Where(i => i.indicatorDescription == indicator.indicatorDescription && i.indicatorName == indicator.indicatorName && i.Id != indicator.Id).Select(i => i.indicatorName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Indicator with name[" + name + "] Exists";
                    ViewBag.indicatorStatusId = new SelectList(db.IndicatorStatus, "indicatorStatusId", "indicatorStatusName", indicator.indicatorStatusId);
                    return View("Edit");
                }
                else
                {
                    db.Entry(indicator).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), indicator.Id);
                    TempData["SuccessMessage"] = "Success!! Indicator Updated Successfully";
                    return RedirectToAction("EditIndicatorDetail", "Indicator", new { indicatorId = indicator.Id, officeId=ViewBag.officeId });
                }

            }
            ViewBag.indicatorStatusId = new SelectList(db.IndicatorStatus, "indicatorStatusId", "indicatorStatusName", indicator.indicatorStatusId);
            return View(indicator);
        }


        public ActionResult DeleteProjectIndicator(Guid projectIndicatorId)
        {
            ProjectIndicator p = db.ProjectIndicators.Find(projectIndicatorId);
            ProjectIndicator pi = new ProjectIndicator();
            pi = p;
            var projectId = pi.projectId;
            db.ProjectIndicators.Remove(p);
            db.SaveChanges();

            pi = db.ProjectIndicators.Where(pp => pp.projectId == pi.projectId && pp.indicatorId == pi.indicatorId).FirstOrDefault();

            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), p.Id);
            TempData["SuccessMessage"] = "Success!! Project Indicator Deleted Successfully";
            return RedirectToAction("ProjectIndicatorList", new {projectId = projectId });
        }


        //
        // GET: /ModIndicator/Indicator/Delete/5

        public ActionResult Delete(Guid id)
        {
            Indicator indicator = db.Indicators.Find(id);
            return View(indicator);
        }


        // POST: /ModIndicator/Indicator/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            ProjectIndicator indicator = db.ProjectIndicators.Find(id);
            db.ProjectIndicators.Remove(indicator);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), indicator.Id);
            TempData["SuccessMessage"] = "Success!! Indicator Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}