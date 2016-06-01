using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModAmrefOffice.Models;
using Aims.Models;
using System.Reflection;
using Aims.ViewModel;
using Aims.Areas.ModProject.ViewModels;
using Aims.Areas.ModProject.Models;
using Aims.Web.Areas.ModAmrefOffice.ViewModels;
using Aims.Core;
using Aims.Web.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Web.Areas.ModIndicator.Models;
using Aims.Areas.ModReport.ViewModels;
using Aims.Areas.ModProposal.Models;
using Newtonsoft.Json;
using Aims.Web.Areas.ModMonitoring.Models;
using Aims.Areas.ModMonitoring.ViewModel;


namespace Aims.Areas.ModAmrefOffice.Controllers
{
    public class AmrefOfficeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        private IEntityRepository<AmrefOffice> _amrefOfficeRepository;
        private IEntityRepository<OfficeProgram> _officeProgramRepository;
        private IEntityRepository<OfficeDepartment> _officeDepartmentRepository;
        private IEntityRepository<Programme> _programmeRepostory;
        private IEntityRepository<Department> _departmentRepository;
        private IEntityRepository<Person> _personRepository;
        private IEntityRepository<DepartmentThemeIndicator> _departmentThemeIndicatorRepository;
        private IEntityRepository<Theme> _themeRepository;
        private IEntityRepository<Indicator> _indicatorRepository;
        private IEntityRepository<FinancialYear> _financialYearRepository;
        private readonly IEntityRepository<DepartmentIndicatorValue> _departmentIndicatorRepository;

        //
        // GET: /ModAmrefOffice/AmrefOffice/

        public AmrefOfficeController(
            IEntityRepository<AmrefOffice> amrefOfficeRepository,
            IEntityRepository<OfficeProgram> officeProgramRepository,
            IEntityRepository<OfficeDepartment> officeDepartmentRepository,
            IEntityRepository<Programme> programmeRepository,
            IEntityRepository<Department> departmentRepository,
            IEntityRepository<Person> personRepository,
            IEntityRepository<DepartmentThemeIndicator> departmentThemeIndicatorRepository,
            IEntityRepository<Theme> themeRepository,
            IEntityRepository<Indicator> indicatorRepository,
            IEntityRepository<FinancialYear> financialYearRepository,
            IEntityRepository<DepartmentIndicatorValue> departmentIndicatorRepository)


        {
            _amrefOfficeRepository = amrefOfficeRepository;
            _officeProgramRepository = officeProgramRepository;
            _officeDepartmentRepository = officeDepartmentRepository;
            _programmeRepostory = programmeRepository;
            _departmentRepository = departmentRepository;
            _personRepository = personRepository;
            _departmentThemeIndicatorRepository = departmentThemeIndicatorRepository;
            _themeRepository = themeRepository;
            _indicatorRepository = indicatorRepository;
            _financialYearRepository = financialYearRepository;
            _departmentIndicatorRepository = departmentIndicatorRepository;
        }

        public ViewResult Index()
        {
            var amrefoffices = db.AmrefOffices.Include(a => a.Country).Include(a => a.AmrefOfficeType).OrderBy(a => a.amrefOfficeName);
            return View(amrefoffices.ToList());
        }

        //
        // GET: /ModAmrefOffice/AmrefOffice/Details/5

        public ActionResult csa(Guid officeId, Guid financialYearId, string month)
        {
            OfficeCSA ocs = new OfficeCSA();
            ViewBag.officeId = officeId;
            ocs.AmrefOffice = db.AmrefOffices.Find(officeId);

            ReportUtils ru = new ReportUtils();
            List<DepartmentIndicator> di = new List<DepartmentIndicator>();
            List<DepartmentThemeIndicator> dti = new List<DepartmentThemeIndicator>();
            ViewBag.financialYearId = db.FinancialYears.ToList();
            ViewBag.currentFyId = ru.getCurrentFinancialYear();
            dti = db.DepartmentThemeIndicators.Where(i => i.OfficeDepartments.amrefOfficeId== officeId).ToList();

            foreach (var item in dti)
            {
                DepartmentIndicator d = new DepartmentIndicator();

                d.indicator = item.Indicators;
                d.departmentThemeIndicatorId = item.themeId;
                d.officeDepartment = item.OfficeDepartments;
                d.theme = item.Themes;
                d.departmentThemeIndicatorId = item.Id;
                d.disaggregators = db.IndicatorDisaggregators.Where(s => s.indicatorId == item.indicatorId).OrderBy(i => i.order).Select(r => r.Disaggregators).ToList();
                di.Add(d);
            }


            ViewBag.NoIndicators = "Sorry, there are no indicators defined for this service unit";

            return View(di);

                      
        }

        public ActionResult CsaReport(Guid officeId, Guid financialYearId, String month)
        {
            ViewBag.officeId = officeId;
            ViewBag.office = db.AmrefOffices.Find(officeId);
            ViewBag.financialYear = db.FinancialYears.Find(financialYearId);
            ViewBag.month = month;

            CSAReport csr = new CSAReport();
            csr.departments = csr.getOfficeDepartments(officeId);
           
            return View(csr);
        }
        public ActionResult AllOfficeProjects(Guid officeId)
        {
            ViewBag.officeId = officeId;
            ProjectListType plt = new ProjectListType();
            plt.office = db.AmrefOffices.Find(officeId);
            return View(plt);

        }

        public ActionResult AllOfficeProjectsME(Guid officeId)
        {
            ViewBag.officeId = officeId;
            ProjectListType plt = new ProjectListType();
            plt.office = db.AmrefOffices.Find(officeId);
            return View(plt);

        }

        public ActionResult MEDashboard(Guid officeId)
        {
            ViewBag.officeId = officeId;


            return View();
        }

        public ActionResult MEServiceUnit(Guid officeId)
        {

            return View();
        }
        public ActionResult NewProposal(Guid officeId)
        {
            ViewBag.officeId = officeId;

            ViewBag.proposalStatusId = new SelectList(db.ProposalStatus.OrderBy(p => p.proposalStatusName), "proposalStatusId", "proposalStatusName");
            ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName");
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears.OrderBy(f => f.financialYearName), "Id", "financialYearName");

            return View();
        }

        [HttpPost]
        public ActionResult NewProposal(Proposal proposal, Guid officeId, Guid? officeProgramId)

        {
            AmrefOffice ao = new AmrefOffice();
            ProposalSubmittingOffice pso = new ProposalSubmittingOffice();
            ao = db.AmrefOffices.Find(officeId);
            proposal.Id = Guid.NewGuid();
            db.Proposals.Add(proposal);
            db.SaveChanges();

            pso.amrefOfficeId = officeId;
            pso.proposalSubmittingOfficeId = Guid.NewGuid();
            pso.proposalId = proposal.Id;

            db.ProposalSubmittingOffices.Add(pso);
            db.SaveChanges();

            //if (officeProgramId==Guid.Empty)
            //{
            //    ProgramProposal pp = new ProgramProposal();
            //    pp.Id = Guid.NewGuid();
            //    pp.proposalId = proposal.proposalId;
            //    pp.officeProgramId = officeProgramId;
            //    db.ProgramProposals.Add(pp);
            //    db.SaveChanges();
            //}

            return RedirectToAction("AllOfficeProposals", "AmrefOffice", new { officeId = officeId });
        }


        public ActionResult AllOfficeProposals(Guid officeId)
        {
            ViewBag.officeId = officeId;
            ViewBag.office = db.AmrefOffices.Find(officeId);

            ReportUtils rutils = new ReportUtils();
            FinancialYear fy = new FinancialYear();
            fy = rutils.getCurrentFinancialYear();
            ViewBag.financialYear = fy;
            List<Proposal> proposals = new List<Proposal>();
            List<Proposal> proposalsSupported = new List<Proposal>();
            List<Proposal> proposalImplementing = new List<Proposal>();
            List<Proposal> proposalSubmitting = new List<Proposal>();
            proposalsSupported = db.ProposalSupportOffices.Where(o => o.amrefOfficeId == officeId && o.Proposals.fincancialYearId == fy.Id).Select(p => p.Proposals).ToList();
            proposalImplementing = db.ProposalImplementingOffices.Where(i => i.amrefOfficeId == officeId && i.Proposal.fincancialYearId == fy.Id).Select(p => p.Proposal).ToList();
            proposalSubmitting = db.ProposalSubmittingOffices.Where(s => s.amrefOfficeId == officeId && s.Proposals.fincancialYearId == fy.Id).Select(s => s.Proposals).ToList();
            proposals.AddRange(proposalsSupported);
            proposals.AddRange(proposalImplementing);
            proposals.AddRange(proposalSubmitting);

            proposals.Distinct();
            return View(proposals);
        }

        public ActionResult officeOpenProjects(Guid officeId)
        {
            ViewBag.officeId = officeId;
            ViewBag.office = db.AmrefOffices.Find(officeId);
            OfficeDashboard od = new OfficeDashboard();

            return View(od.getOpenProjectsList(officeId));

        }

        public ActionResult officeClosedProjects(Guid officeId)
        {
            ViewBag.officeId = officeId;
            FinancialYear fy = new FinancialYear();
            ViewBag.office = db.AmrefOffices.Find(officeId);
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            fy = cpr.getCurrentFinancialYear();
           

            return View(cpr.projectsListEndedInPreviousFy(fy.Id, officeId));

        }


        public ActionResult officeProjectsClosingInFy(Guid officeId)
        {
            ViewBag.officeId = officeId;
            FinancialYear fy = new FinancialYear();
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            fy = cpr.getCurrentFinancialYear();
            ViewBag.financialYear = fy;
            ViewBag.office = db.AmrefOffices.Find(officeId);
            return View(cpr.projectsEndedInFinancialYear(fy.Id,officeId));
        }
        public ActionResult Dashboard(String Office, Guid? officeId)
        {
            OfficeDashboard od = new OfficeDashboard();
            AmrefOffice amrefoffice = new AmrefOffice();
            ViewBag.Office = Office;
            ViewBag.officeId = officeId;
            if (Office != null)
            {
                amrefoffice = db.AmrefOffices.Where(a => a.Country.countryCode == Office).FirstOrDefault();
                if (amrefoffice == null)
                {
                    ViewBag.noPresence = "Sorry, Amref does not have offices in the Country you selected";
                    return RedirectToAction("../../Home/Index", new { noCountry = 1 });

                }
                od = od.getDashboardValues(amrefoffice.Id);
                od.officePrograms=od.getOfficePrograms(amrefoffice.Id);
            }

            else if (officeId!=new Guid("00000000-0000-0000-0000-000000000000"))
            {
                amrefoffice = db.AmrefOffices.Find(officeId);
                od = od.getDashboardValues(amrefoffice.Id);
                od.officePrograms = od.getOfficePrograms(amrefoffice.Id);


            }
            else
            {
                ViewBag.noPresence = "Sorry, Amref does not have offices in the Country you selected";
                return RedirectToAction("../../Home/Index", new { noCountry = 1 });

            }

            return View(od);
        }





        public ActionResult ProposalsToPrc(Guid officeId)
        {
            ReportUtils ru = new ReportUtils();
            FinancialYear fy = new FinancialYear();
            fy = ru.getCurrentFinancialYear();
            ViewBag.officeId = officeId;
            ViewBag.office = db.AmrefOffices.Find(officeId);
            ViewBag.financialYear = fy;
            List<Proposal> proposal = new List<Proposal>();
            proposal=db.ProposalSubmittingOffices.Where(s => s.amrefOfficeId == officeId && s.Proposals.fincancialYearId == fy.Id).Select(p=>p.Proposals).ToList();
            return View(proposal);
        }

        public ActionResult SuccessfulProposals(Guid officeId)
        {
            ReportUtils ru = new ReportUtils();
            FinancialYear fy = new FinancialYear();
            fy = ru.getCurrentFinancialYear();
            ViewBag.officeId = officeId;
            ViewBag.office = db.AmrefOffices.Find(officeId);
            ViewBag.financialYear = fy;
            List<Proposal> proposal = new List<Proposal>();
            proposal= db.ProposalSubmittingOffices.Where(s => s.amrefOfficeId == officeId && s.Proposals.fincancialYearId==fy.Id && s.Proposals.ProposalStatuses.proposalStatusName == "SUCCESSFUL").Select(p=>p.Proposals).ToList();

            return View(proposal);
        }

        public ActionResult DeclinedProposals(Guid officeId)
        {
            ReportUtils ru = new ReportUtils();
            FinancialYear fy = new FinancialYear();
            fy = ru.getCurrentFinancialYear();
            ViewBag.officeId = officeId;
            ViewBag.office = db.AmrefOffices.Find(officeId);
            ViewBag.financialYear = fy;
            List<Proposal> proposal = new List<Proposal>();
            proposal = db.ProposalSubmittingOffices.Where(s => s.amrefOfficeId == officeId && s.Proposals.fincancialYearId == fy.Id && s.Proposals.ProposalStatuses.proposalStatusName == "DECLINED").Select(p => p.Proposals).ToList();
            return View(proposal);
        }

        public ActionResult OfficeMonitoring()
        {

            return View();
        }

        
        public ActionResult CreateDepartmentThemeIndicator(Guid officeDepartmentId)
        {
            DepartmentThemeIndicator dti = new DepartmentThemeIndicator();

            dti.officeDepartmentId = officeDepartmentId;
            ViewBag.ThemeId = new SelectList(_themeRepository.GetAll(), "Id", "themeName");
            ViewBag.officeDepartment = db.OfficeDepartments.Find(officeDepartmentId);
            return View(dti);
        }

        [HttpPost]
        public ActionResult CreateDepartmentThemeIndicator(DepartmentThemeIndicator departmentThemeIndicator, String indicatorName)
        {
            departmentThemeIndicator.Id = Guid.NewGuid();
            departmentThemeIndicator.indicatorId = db.Indicators.Where(s => s.indicatorName == indicatorName).FirstOrDefault().Id;
            db.DepartmentThemeIndicators.Add(departmentThemeIndicator);
            db.SaveChanges();

            return RedirectToAction("ListDepartmentIndicators", "AmrefOffice", new { officeDepartmentId = departmentThemeIndicator.officeDepartmentId });
        }

        public ActionResult EditDepartmentThemeIndicator(Guid Id)
        {
            DepartmentThemeIndicator dti = new DepartmentThemeIndicator();
            dti = db.DepartmentThemeIndicators.Find(Id);
            ViewBag.ThemeId = _themeRepository.GetAll();

            return View(dti);
        }

        [HttpPost]

        public ActionResult EditDepartmentThemeIndicator(DepartmentThemeIndicator departmentThemeIndicator)
        {
            _departmentThemeIndicatorRepository.Edit(departmentThemeIndicator, t => t.Id == departmentThemeIndicator.Id);
            _departmentThemeIndicatorRepository.Save();

            return RedirectToAction("ListDepartmentIndicators", "AmrefOffice", new { officeDepartmentId = departmentThemeIndicator.officeDepartmentId });

        }


        public ActionResult ListDepartmentIndicators(Guid officeDepartmentId, Guid officeId)
        {
            ViewBag.OfficeDepartment = db.OfficeDepartments.Where(d => d.Id == officeDepartmentId).FirstOrDefault();
            ViewBag.officeId = db.OfficeDepartments.Find(officeDepartmentId).amrefOfficeId; 
            List<DepartmentThemeIndicator> dti = new List<DepartmentThemeIndicator>();
            dti = db.DepartmentThemeIndicators.Where(d => d.officeDepartmentId == officeDepartmentId).ToList();
            return View(dti);
        }

        public ActionResult DeleteDepartmentIndicator(Guid Id)
        {
            DepartmentThemeIndicator dti = new DepartmentThemeIndicator();
            OfficeDepartment od = new OfficeDepartment();
            dti = db.DepartmentThemeIndicators.Find(Id);
            od = db.OfficeDepartments.Find(dti.officeDepartmentId);
            db.DepartmentThemeIndicators.Remove(dti);
            db.SaveChanges();
            return RedirectToAction("ListDepartmentIndicators", "AmrefOffice", new { officeDepartmentId = od.Id });
        }

        public ActionResult ThemeIndicatorDisaggregator(Guid indicatorId, Guid officeId)
        {
            ViewBag.indicator = db.Indicators.Find(indicatorId);
            ViewBag.officeId = officeId;

            ViewBag.disaggregators = db.Disaggregators.ToList().OrderBy(item => item.disaggregatorDescription);
            List<IndicatorDisaggregator> indicatorDisaggregator = db.IndicatorDisaggregators.Where(d => d.indicatorId == indicatorId).ToList();

            return View(indicatorDisaggregator);

        }

        [HttpPost]
        public ActionResult EditThemeIndicatorDisaggregatorOrder(List<IndicatorDisaggregator> id, Guid officeId)
        {
            ViewBag.officeId = officeId;
            foreach (var item in id)
            {
                
                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
            }
            ViewBag.indicatorId = id.FirstOrDefault().indicatorId;

            return RedirectToAction("ThemeIndicatorDisaggregator", new { indicatorId = ViewBag.indicatorId, officeId=officeId});
        }
        [HttpPost]
        public ActionResult ThemeIndicatorDisaggregator(IndicatorDisaggregator indicatorDisaggregator, Guid officeId)
        {
            indicatorDisaggregator.indicatorDisaggregatorId = Guid.NewGuid();
            db.IndicatorDisaggregators.Add(indicatorDisaggregator);
            db.SaveChanges();

            return RedirectToAction("ThemeIndicatorDisaggregator", "AmrefOffice", new { indicatorId = indicatorDisaggregator.indicatorId, officeId=officeId });

        }


        public ActionResult DeleteThemeIndicatorDisaggregator(Guid indicatorDisaggregatorId, Guid officeId)
        {
            ViewBag.officeId = officeId;
            IndicatorDisaggregator idd = new IndicatorDisaggregator();
            idd = db.IndicatorDisaggregators.Find(indicatorDisaggregatorId);
            Indicator indicator = db.Indicators.Find(idd.indicatorId);
            db.IndicatorDisaggregators.Remove(idd);
            db.SaveChanges();
            return RedirectToAction("ThemeIndicatorDisaggregator", "AmrefOffice", new { indicatorId = indicator.Id, officeId=officeId });

        }

        public ActionResult CreateDepartmentIndicatorValues(Guid officeDepartmentId)
        {
            ViewBag.officeId = db.OfficeDepartments.Find(officeDepartmentId).amrefOfficeId;
            ReportUtils ru = new ReportUtils();
            OfficeDepartment od = db.OfficeDepartments.Find(officeDepartmentId);
            ViewBag.department = od;
            List<DepartmentIndicator> di = new List<DepartmentIndicator>();
            List<DepartmentThemeIndicator> dti = new List<DepartmentThemeIndicator>();
            ViewBag.financialYearId = db.FinancialYears.ToList();
            ViewBag.currentFyId = ru.getCurrentFinancialYear();
            dti = db.DepartmentThemeIndicators.Where(i => i.officeDepartmentId == officeDepartmentId).ToList();

            foreach (var item in dti)
            {
                DepartmentIndicator d = new DepartmentIndicator();
               
                Guid financialYearId = ru.getCurrentFinancialYear().Id;
                d.indicator = item.Indicators;
                d.departmentThemeIndicatorId = item.themeId;
                d.officeDepartment = item.OfficeDepartments;
                d.theme = item.Themes;
                d.departmentThemeIndicatorId = item.Id;
                d.disaggregators = db.IndicatorDisaggregators.Where(s => s.indicatorId == item.indicatorId).OrderBy(i=>i.order).Select(r => r.Disaggregators).ToList();
                di.Add(d);
            }
            
            
                ViewBag.NoIndicators = "Sorry, there are no indicators defined for this service unit";
            
            return View(di);
        }


        public ActionResult AddDepartmentidicatorValue(Guid indicatorId, Guid officeDepartmentId, Guid financialYearId, String month)
        {
            ViewBag.officeId = db.OfficeDepartments.Find(officeDepartmentId).amrefOfficeId;
            ViewBag.fy = db.FinancialYears.Find(financialYearId);
            ViewBag.officeDepartmentId = officeDepartmentId;
            ViewBag.month = month;
            ReportUtils ru = new ReportUtils();
            OfficeDepartment od = db.OfficeDepartments.Find(officeDepartmentId);
            ViewBag.department = od;
            List<DepartmentIndicator> di = new List<DepartmentIndicator>();
            List<DepartmentThemeIndicator> dti = new List<DepartmentThemeIndicator>();
            ViewBag.financialYearId = db.FinancialYears.ToList();
            ViewBag.currentFyId = ru.getCurrentFinancialYear();
            dti = db.DepartmentThemeIndicators.Where(i => i.officeDepartmentId == officeDepartmentId&&i.indicatorId==indicatorId).ToList();

            foreach (var item in dti)
            {
                DepartmentIndicator d = new DepartmentIndicator();

                d.indicator = item.Indicators;
                d.departmentThemeIndicatorId = item.themeId;
                d.officeDepartment = item.OfficeDepartments;
                d.theme = item.Themes;
                d.departmentThemeIndicatorId = item.Id;
                d.disaggregators = db.IndicatorDisaggregators.Where(s => s.indicatorId == item.indicatorId).OrderBy(i => i.order).Select(r => r.Disaggregators).ToList();
                di.Add(d);
            }

            
            ViewBag.NoIndicators = "Sorry, there are no indicators defined for this service unit";

            return View(di);
        }


        [HttpPost]
        public ActionResult CreateDepartmentIndicatorValues(List<DepartmentIndicator> departmentIndicatorValue, Guid financialYearId, string month)
        {

            month = month.Trim();
            var officeDepartmentId = departmentIndicatorValue.First().officeDepartment.Id;
            var indicatorsExist = _departmentIndicatorRepository
                                .GetAll()
                                .Any(i => i.OfficeDepartmentId == officeDepartmentId && i.financialYearId == financialYearId && i.month == month);
            //if (indicatorsExist)
            //{
            //    return RedirectToAction("EditDepartmentIndicatorValues",
            //        new
            //        {
            //            officeDepartmentId = officeDepartmentId,
            //            financialYearId = financialYearId,
            //            month = month
            //        });
            //}

            foreach (var row in departmentIndicatorValue)
            {
                var indicatorRow = new DepartmentIndicatorValue
                {
                    Id = Guid.NewGuid(),
                    indicatorId = row.indicator.Id,
                    ActualValue = !string.IsNullOrEmpty(row.ActualValue) ? row.ActualValue : row.disaggregators?[0]?.ActualValue,
                    DisaggregatorValue = JsonConvert.SerializeObject(row.disaggregators),
                    month = month.Trim(),
                    departmentThemeIndicatorId = row.departmentThemeIndicatorId,
                    datePosted = DateTime.Now,
                    indicatorValue = row.ActualValue,
                    financialYearId = financialYearId,
                    OfficeDepartmentId = row.officeDepartment.Id,
                    approved = false,
                };
                _departmentIndicatorRepository.Add(indicatorRow);
                _departmentIndicatorRepository.Save();
            }
            return RedirectToAction("DepartmentReportSummary", "AmrefOffice",new { officeDepartmentId= officeDepartmentId, financialYearId=financialYearId, month=month });
        }


        public ActionResult SelectMonthlyReport(Guid officeDepartmentId, String source)
        {
            ViewBag.officeId = db.OfficeDepartments.Find(officeDepartmentId).amrefOfficeId;
            ViewBag.financialYears = db.FinancialYears.ToList();
            ViewBag.officeDepartmentId = officeDepartmentId;
            ViewBag.officeDepartment = db.OfficeDepartments.Find(officeDepartmentId);
            ViewBag.source = source;
            return View();
        }

        [HttpPost]

        public ActionResult SelectMonthlyReport(Guid officeDepartmentId, Guid financialYearId, string month, string source)
        {

            if (source == "report")
            { 
                return RedirectToAction("DepartmentReportSummary", "AmrefOffice", new { officeDepartmentId = officeDepartmentId, financialYearId = financialYearId, month = month });
            }
            else
            {
                return RedirectToAction("EditDepartmentIndicatorValues", "AmrefOffice", new { officeDepartmentId = officeDepartmentId, financialYearId = financialYearId, month = month });

            }

            
        }
        public ActionResult EditDepartmentIndicatorValues(Guid officeDepartmentId, Guid financialYearId, string month)
        {
            ViewBag.officeId = db.OfficeDepartments.Find(officeDepartmentId).amrefOfficeId;
            var indicators = _departmentIndicatorRepository
                .AllIncluding(i => i.OfficeDepartments, i => i.FinancialYears)
                .Where(i => i.OfficeDepartmentId == officeDepartmentId && i.financialYearId == financialYearId && i.month.Trim() == month)
                .ToList();
            indicators.ForEach(i =>
            {
                i.Disaggregators = JsonConvert.DeserializeObject<List<Disaggregator>>(i.DisaggregatorValue);
            });

            ViewBag.department = indicators.First().OfficeDepartments;
            return View(indicators);
        }


        [HttpPost]
        public ActionResult EditDepartmentIndicatorValues(List<DepartmentIndicator> departmentIndicatorValue)
        {
            
            foreach (var row in departmentIndicatorValue)
            {
                var indicatorRow = _departmentIndicatorRepository.GetById(row.Id);
                indicatorRow.ActualValue = !string.IsNullOrEmpty(row.ActualValue) ? row.ActualValue : row.disaggregators?[0]?.ActualValue;
                indicatorRow.DisaggregatorValue = JsonConvert.SerializeObject(row.disaggregators);
                indicatorRow.month = row.month;
                indicatorRow.departmentThemeIndicatorId = row.departmentThemeIndicatorId;
                indicatorRow.datePosted = DateTime.Now;
                indicatorRow.indicatorValue = row.ActualValue;
                indicatorRow.financialYearId = row.financialYear.Id;
                indicatorRow.OfficeDepartmentId = row.officeDepartment.Id;
                indicatorRow.approved = false;

                                             
                 _departmentIndicatorRepository.Edit(indicatorRow, i => i.Id == row.Id);
                 _departmentIndicatorRepository.Save();
                
            }
            return RedirectToAction("DepartmentReportSummary","AmrefOffice",new { officeDepartmentId=departmentIndicatorValue.First().officeDepartment.Id, financialYearId=departmentIndicatorValue.First().financialYear.Id,month=departmentIndicatorValue.First().month});
        }

        
        public ActionResult DepartmentReportSummary(Guid officeDepartmentId, Guid financialYearId, string month)

        {
            ViewBag.financialYearId = financialYearId;

            ViewBag.month = month.Trim();
            ViewBag.officeId = db.OfficeDepartments.Find(officeDepartmentId).amrefOfficeId;
            /*  var indicators = _departmentIndicatorRepository
                  .AllIncluding(i => i.OfficeDepartments, i => i.FinancialYears)
                  .Where(i => i.OfficeDepartmentId == officeDepartmentId && i.financialYearId == financialYearId && i.month == month)
                  .ToList();
              indicators.ForEach(i =>
              {
                  i.Disaggregators = JsonConvert.DeserializeObject<List<Disaggregator>>(i.DisaggregatorValue);
              });
              */
            month = month.Trim();
            List<DepartmentIndicatorValue> indicators = db.DepartmentIndicatorValues.Where(v => v.OfficeDepartmentId == officeDepartmentId && v.financialYearId == financialYearId && v.month.Trim() == month.Trim()).ToList();

            foreach (var item in indicators)
            {

                item.Disaggregators = JsonConvert.DeserializeObject<List<Disaggregator>>(item.DisaggregatorValue);
                item.financialYearId = financialYearId;
            }

            //ViewBag.department = indicators.First().OfficeDepartments;
            ViewBag.officeDepartment = db.OfficeDepartments.Find(officeDepartmentId);
            ViewBag.financialYear = db.FinancialYears.Find(financialYearId);
            return View(indicators);

        }

        [HttpPost]
        public ActionResult CreateDepartmentIndicator(DepartmentThemeIndicator departmentThemeIndicator)
        {
            _departmentThemeIndicatorRepository.Add(departmentThemeIndicator);
            _departmentThemeIndicatorRepository.Save();
            return View();
        }

        public JsonResult LoadIndicators(string term)
        {
            var indicatorlist = (from i in db.Indicators where i.indicatorName.ToLower().Contains(term.ToLower()) || i.indicatorDescription.Contains(term) select new { indicatorName = i.indicatorName, indicatorId = i.Id }).Distinct().ToList();
            return Json(indicatorlist, JsonRequestBehavior.AllowGet);
        }


        public ActionResult CreateDepartmentIndicatorValue()
        {

            return View();
        }


        public ActionResult DepartmentIndicatorValueList()
        {


            return View();
        }

        public ActionResult approveDepartmentIndicator()
        {
            return View();
        }

        public ActionResult ApproveMonthlyDepartmentUpdate(Guid officeDepartmentId, String Month, Guid financialYearId)
        {

            return View();
        }

        public ActionResult ApproveMonthlyProjectActual(Guid projectImplementingOfficeId, String month, Guid financialYearId)
        {
            ViewBag.project = db.ProjectImplementingOffices.Find(projectImplementingOfficeId).Projects;
            Guid projectId = ViewBag.project.projectId;
            List<ProjectIndicatorValue> indicators = new List<ProjectIndicatorValue>();
            ViewBag.indicators = db.ProjectIndicatorValues.Where(p => p.projectId == projectId && p.fincancialYearId == financialYearId && p.month.Trim() == month).ToList();

            foreach (var item in indicators)
            {
                item.Projects = db.Projects.Find(projectId);
                item.Disaggregators = JsonConvert.DeserializeObject<List<DisaggregatorSet>>(item.DisaggregatorValue);
            }

            ViewBag.month = month;
            ViewBag.projectId = projectId;
            //ViewBag.project = indicators.First();
            ViewBag.financialYear = db.FinancialYears.Find(financialYearId);
            ViewBag.fincancialYearId = financialYearId;
           
            return View();
        }




        public ActionResult SelectApprovalTime(Guid officeId)
        {
            ViewBag.officeId = officeId;
            ReportUtils ru = new ReportUtils();
            ru.financialYear = ru.getCurrentFinancialYear();
            ViewBag.financialYear = ru.financialYear;
            ViewBag.financialYears = db.FinancialYears.ToList();
            AmrefOfficeDetail officeDetail = new AmrefOfficeDetail();
            officeDetail.amrefOffice = db.AmrefOffices.Find(officeId);
            officeDetail.officeDepartments = db.OfficeDepartments.Where(d => d.amrefOfficeId == officeId).ToList();
            return View(officeDetail);

        }

        [HttpPost]
        public ActionResult SelectApprovalTime(Guid officeId, Guid financialYearId, String month)
        {


            return RedirectToAction("CsaReport","AmrefOffice",new { officeId=officeId,financialYearId=financialYearId, month=month});
        }
        public ActionResult ApproveDepartmentMonthlyUpdate(ApproveDepartmentUpdate departmentUpdate)
        {
            departmentUpdate.Id = Guid.NewGuid();
            
            return View();

        }

        public ActionResult CreateTheme()
        {

            return View();
        }


        [HttpPost]
        public ActionResult CreateTheme(Theme theme)
        {
            theme.Id = Guid.NewGuid();
            _themeRepository.Add(theme);
            _themeRepository.Save();


            return RedirectToAction("ThemeList");
        }
        public ActionResult ThemeList()
        {
            IEnumerable<Theme> themes;
            themes = _themeRepository.GetAll();
            return View(themes);
        }

        public ActionResult EditTheme(Guid id)
        {
            Theme theme = new Theme();
            theme = db.Themes.Find(id);
            return View(theme);
        }

        [HttpPost]
        public ActionResult EditTheme(Theme theme)
        {
            _themeRepository.Edit(theme, t => t.Id == theme.Id);
            _themeRepository.Save();

            return RedirectToAction("ThemeList");

        }



        [HttpPost]
        public ActionResult CreateOfficeDepartment(OfficeDepartment officeDepartment)
        {
            officeDepartment.Id = Guid.NewGuid();
           // officeDepartment.personId = _personRepository.FindBy(p => p.FullName == departmentHead).FirstOrDefault().Id;
            _officeDepartmentRepository.Add(officeDepartment);
            _officeDepartmentRepository.Save();
            return RedirectToAction("EditOfficeDetail", "AmrefOffice", new { officeId = officeDepartment.amrefOfficeId });
        }

        [HttpPost]

        public ActionResult EditOfficeDepartment(OfficeDepartment officeDepartment, Guid dpt, Guid officeDepartmentId, Guid deptHead)
        {
            officeDepartment = db.OfficeDepartments.Find(officeDepartmentId);
            officeDepartment.personId = deptHead;
            officeDepartment.departmentId = dpt;

            _officeDepartmentRepository.Edit(officeDepartment, d => d.Id == officeDepartment.Id);
            _officeDepartmentRepository.Save();
           
            return RedirectToAction("EditOfficeDetail", "AmrefOffice", new { officeId = officeDepartment.amrefOfficeId });
        }

        public ActionResult DeleteOfficeDepartment(Guid id)
        {
            OfficeDepartment officeDepartment = new OfficeDepartment();
            officeDepartment = db.OfficeDepartments.Find(id);
            Guid officeId = officeDepartment.amrefOfficeId;
            db.OfficeDepartments.Remove(officeDepartment);
            db.SaveChanges();

            return RedirectToAction("EditOfficeDetail", "AmrefOffice", new { officeId = officeId });
        }

        public ActionResult OfficeEvaluation()
        {

            return View();
        }
        public JsonResult LoadPerson(string term)
        {
            var personlist = (from p in db.People where p.FullName.ToLower().Contains(term.ToLower()) || p.FirstMidName.ToLower().Contains(term.ToLower()) || p.LastName.ToLower().Contains(term.ToLower()) select new { FullName = p.FullName, Id = p.Id }).ToList();
            return Json(personlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult LoadPersons(string term)
        {
            var personlist = _personRepository.FindBy(p => p.FullName.ToLower().Contains(term.ToLower())).ToList();
            return Json(personlist, JsonRequestBehavior.AllowGet);
        }


        public ActionResult AllAmrefOffices()
        {
            List<AmrefOffice> offices = new List<AmrefOffice>();

            offices = db.AmrefOffices.ToList();

            return View(offices);
        }



        public ActionResult EditOfficeDetail(Guid officeId)
        {
            ViewBag.officeId = officeId;
            ViewBag.personId = db.People.ToList().OrderBy(p=>p.FullName);
            AmrefOfficeDetail aod = new AmrefOfficeDetail();
            /* aod.amrefOffice = _amrefOfficeRepository.GetById(officeId);
             aod.officePrograms = _officeProgramRepository.FindBy(o => o.amrefOfficeId == officeId);
             aod.officeDepartments = _officeDepartmentRepository.FindBy(o => o.amrefOfficeId == officeId);
             aod.department = _departmentRepository.GetAll();
             aod.program = _programmeRepostory.GetAll();
             aod.people = _personRepository.GetAll();*/

            aod.amrefOffice = db.AmrefOffices.Find(officeId);
            aod.officePrograms = db.OfficePrograms.Where(p => p.amrefOfficeId == officeId).ToList();
            aod.officeDepartments = db.OfficeDepartments.Where(d => d.amrefOfficeId == officeId).ToList();
            aod.department = db.Departments.ToList().OrderBy(t=>t.DepartmentName);
            aod.program = db.Programmes.ToList().OrderBy(i=>i.programme);
            aod.people = db.People.ToList();
            return View(aod);
        }


        public ActionResult DeleteOfficeProgram(Guid Id)
        {
            AmrefOffice amrefOffice = new AmrefOffice();
            
           OfficeProgram officeProgram = new OfficeProgram();
            officeProgram = db.OfficePrograms.Find(Id);
            amrefOffice = db.AmrefOffices.Find(officeProgram.amrefOfficeId);
            db.OfficePrograms.Remove(officeProgram);
            db.SaveChanges();

            return RedirectToAction("EditOfficeDetail", "AmrefOffice", new { officeId = amrefOffice.Id });
            

        }


        [HttpPost]
        public ActionResult EditOfficeProgram(OfficeProgram officeProgram, Guid progHead)
        {
            officeProgram.personId = progHead;
            db.Entry(officeProgram).State = EntityState.Modified;
            db.SaveChanges();

            return RedirectToAction("EditOfficeDetail", "AmrefOffice", new { officeId = officeProgram.amrefOfficeId });
        }

        [HttpPost]
        public ActionResult CreateOfficeProgram(OfficeProgram officeprogram, Guid FullName)
        {
            officeprogram.personId = FullName;
            officeprogram.Id = Guid.NewGuid();
            _officeProgramRepository.Add(officeprogram);
            _officeProgramRepository.Save();
            return RedirectToAction("EditOfficeDetail", new { officeId = officeprogram.amrefOfficeId });
        }

        public ActionResult ProgrammeList(Guid officeId)
        {
            ViewBag.officeId = officeId;

            IEnumerable<OfficeProgram> p = new List<OfficeProgram>();
            p = _officeProgramRepository.FindBy(pp => pp.amrefOfficeId == officeId);
            return View(p);
        }
        public ActionResult CreateProgramme(Guid officeId)
        {
            ViewBag.officeId = officeId;

            List<Programme> programmes = new List<Programme>();
                programmes=db.Programmes.ToList();
            ViewBag.programmes = programmes;


            return View();
        }



        [HttpPost]
        public ActionResult CreateProgramme(Programme p,Guid officeId)
        {
            ViewBag.officeId = officeId;
            p.Id = Guid.NewGuid();
            _programmeRepostory.Add(p);
            _programmeRepostory.Save();


            List<Programme> programmes = new List<Programme>();
            programmes = db.Programmes.ToList();
            ViewBag.programmes = programmes;

            return RedirectToAction("CreateProgramme", "AmrefOffice", new {officeId=officeId});

        }

        public ActionResult EditProgram(Guid id, Guid officeId)
        {
            ViewBag.officeId = officeId;

            Programme p = db.Programmes.Find(id);

            return View(p);

        }

        [HttpPost]
        public ActionResult EditProgram(Programme p,Guid officeId)
        {
            db.Entry(p).State = EntityState.Modified;
            db.SaveChanges();

            return RedirectToAction("CreateProgramme", "AmrefOffice", new { officeId = officeId });
        }


        public ActionResult DeleteProgram(Guid id, Guid officeId)
        {
            ViewBag.officeId = officeId;

            Programme p = new Programme();
            p = db.Programmes.Find(id);

            db.Programmes.Remove(p);
            db.SaveChanges();

            return RedirectToAction("CreateProgramme", "AmrefOffice", new { officeId = officeId });
        }

        public ActionResult programList()
        {
            List<Programme> program = new List<Programme>();

            program = db.Programmes.ToList();
            return View();
        }

        public ActionResult countryAdmin(Guid officeId, int code)
        {
            ViewBag.officeId = officeId;

            if (code!= 20)
            {
                return RedirectToAction("Index", "../../Home");
            }
            ViewBag.officeId = officeId;


            return View();
        }


        public ActionResult CreateProgramIndicators(Guid officeProgramId)
        {
            
            List<Indicator> indicators = new List<Indicator>();
            List<ProgramProject> programProjects = new List<ProgramProject>();
            programProjects = db.ProgramProjects.Where(p => p.officeProgramId == officeProgramId).ToList();

            foreach (var item in programProjects)
            {
                List<Indicator> projectIndicators = new List<Indicator>();
                projectIndicators = db.ProjectIndicators.Where(p => p.projectId == item.projectId).Select(i=>i.Indicators).ToList();
                if (projectIndicators.Count() > 0)
                {
                    foreach(var i in projectIndicators)
                    {
                        if (!(indicators.Contains(i)))
                        {
                            indicators.Add(i);
                        }
                    }
                    
                }
            }

          indicators.Distinct();
            ViewBag.indicators = indicators;
            ViewBag.officeProgram = db.OfficePrograms.Find(officeProgramId);
            ViewBag.officeProgramId = officeProgramId;
            return View();
        }

        [HttpPost]
        public ActionResult CreateProgramIndicators(Guid officeProgramId, String indicatorName, List<Guid> secondaryIndicator)
        {
            Indicator primaryIndicator = new Indicator();
            primaryIndicator = db.Indicators.Where(i => i.indicatorName == indicatorName).FirstOrDefault();
            ProgramMonitoringIndicator pmi = new ProgramMonitoringIndicator();
            pmi.Id = Guid.NewGuid();
            pmi.indicatorId = primaryIndicator.Id;
            pmi.officeProgramId = officeProgramId;
            pmi.active = true;
            ProgramMonitoringIndicator test = new ProgramMonitoringIndicator();
            test = db.ProgramMonitoringIndicators.Where(p => p.officeProgramId == officeProgramId && p.indicatorId == primaryIndicator.Id).FirstOrDefault();
            if (test == null)
            {
                db.ProgramMonitoringIndicators.Add(pmi);
                db.SaveChanges();
                foreach (var item in secondaryIndicator)
                {
                    if(item!=pmi.indicatorId)
                    { 
                    ProgramIndicatorSubIndicator pis = new ProgramIndicatorSubIndicator();
                    pis.Id = Guid.NewGuid();
                    pis.programMonitoringIndicatorId = pmi.Id;
                    pis.indicatorId = item;
                    db.ProgramIndicatorSubIndicators.Add(pis);
                    db.SaveChanges();
                    }
                }
            }
            else
            {
                foreach (var item in secondaryIndicator)
                {
                    if(item!=test.indicatorId)
                    { 
                    ProgramIndicatorSubIndicator pis = new ProgramIndicatorSubIndicator();
                    pis.Id = Guid.NewGuid();
                    pis.programMonitoringIndicatorId = test.Id;
                    pis.indicatorId = item;
                    db.ProgramIndicatorSubIndicators.Add(pis);
                    db.SaveChanges();
                    }
                }
            }
            
            ViewBag.officeProgramId = officeProgramId;

            return RedirectToAction("OfficeProgramMonitoringIndicators","AmrefOffice",new { officeProgramId= ViewBag.officeProgramId });
        }

        public ActionResult OfficeProgramMonitoringIndicators(Guid officeProgramId)
        {
            ViewBag.officeProgramId = officeProgramId;
            ProgramIndicatorViewModel pivm = new ProgramIndicatorViewModel();
            List<ProgramIndicatorViewModel> programMIndicators = new List<ProgramIndicatorViewModel>();
            programMIndicators = pivm.getProgramIndicators(officeProgramId);
            
            return View(programMIndicators);
        }

        public ActionResult CreateProgramProposal(Guid officeProgramId)
        {
            ViewBag.officeId = db.OfficePrograms.Find(officeProgramId).amrefOfficeId;
            ViewBag.officeProgramId = officeProgramId;
            ViewBag.proposalStatusId = new SelectList(db.ProposalStatus.OrderBy(p => p.proposalStatusName), "proposalStatusId", "proposalStatusName");
            ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName");
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears.OrderBy(f => f.financialYearName), "Id", "financialYearName");


            return View();
        }

        [HttpPost]
        public ActionResult CreateProgramProposal(Proposal proposal, Guid officeProgramId)
        {
            ViewBag.officeProgramId = officeProgramId;
            ViewBag.officeId = db.OfficePrograms.Find(officeProgramId).amrefOfficeId;

            proposal.Id = Guid.NewGuid();
            db.Proposals.Add(proposal);
            db.SaveChanges();

            ProgramProposal pp = new ProgramProposal();
            pp.Id = Guid.NewGuid();
            pp.officeProgramId = officeProgramId;
            pp.proposalId = proposal.Id;
            db.ProgramProposals.Add(pp);
            db.SaveChanges(); 

            return RedirectToAction("ProgramProposalList", "AmrefOffice", new { officeProgramId = officeProgramId });
        }

        [HttpPost]
        public ActionResult EditProgramme(Programme p)
        {
          //  _programmeRepostory.Edit();
          //  _programmeRepostory.Save();


            return RedirectToAction("ProgrammeList");
        }

        public ActionResult DepartmentList()
        {

            var departments = _departmentRepository.GetAll();

            return View(departments);
        }

        public ActionResult CreateDepartment(Guid officeId)
        {
            ViewBag.officeId = officeId;
            List<Department> depts = new List<Department>();
            depts = db.Departments.ToList();
            ViewBag.departments = depts;
            return View();
        }

        

        [HttpPost]
        public ActionResult CreateDepartment(Department department, Guid officeId)
        {
            department.Id = Guid.NewGuid();
            _departmentRepository.Add(department);
            _departmentRepository.Save();

            return RedirectToAction("countryAdmin","AmrefOffice", new { officeId=officeId});
        }

        public ActionResult EditDepartment(Guid id, Guid officeId)
       {
            ViewBag.officeId = officeId;

            Department d = new Department();
            d = db.Departments.Find(id);

            List<Person> people = new List<Person>();
            people = db.People.ToList();
            ViewBag.people = people;
            return View(d);

        }

        [HttpPost]
        public ActionResult EditDepartment(Department d, Guid officeId)
        {
            db.Entry(d).State = EntityState.Modified;
            db.SaveChanges();

            return RedirectToAction("CreateDepartment", "AmrefOffice", new { officeId = officeId });
        }

        public ActionResult DeleteDepartment(Guid id, Guid officeId)
        {
            Department d = new Department();
            d = db.Departments.Find(id);
            db.Departments.Remove(d);
            db.SaveChanges();

            return RedirectToAction("CreateDepartment", "AmrefOffice", new { officeId = officeId });

        }
        public ActionResult OfficeProjects(Guid officeId)
        {
            CountryofficeProgrammeReport copr = new CountryofficeProgrammeReport();
            copr.financialYear = copr.getCurrentFinancialYear();
            
            ViewBag.officeId = officeId;
            ViewBag.office = db.AmrefOffices.Find(officeId);
            List<Project> projects = new List<Project>();
            projects = copr.getOpenProjectsInCurrentFinancialYear(copr.financialYear.Id, officeId);
            return View(projects);
        }


        public ActionResult OfficeGrants()
        {

            return View();
        }


        public ActionResult OfficeEnterprise()
        {

            return View();
        }


        public ActionResult OfficeProgramSummary()
        {

            return View();
        }


        public ActionResult OfficeBPlanPerformance()
        {

            return View();
        }



        //Office Program Actions

        public ActionResult ProgramDashboard(Guid officeProgramId)
        {
            OfficeProgram officeProgram = new OfficeProgram();
            ReportUtils ru = new ReportUtils();
            ru.financialYear = ru.getCurrentFinancialYear();

            ViewBag.LastYear = ru.financialYear.startDate.Year;
            ViewBag.ThisYear = ru.financialYear.endDate.Year;
            ViewBag.officeId = db.OfficePrograms.Find(officeProgramId).amrefOfficeId;
            ViewBag.officeProgram = db.OfficePrograms.Find(officeProgramId);
            ViewBag.office = db.AmrefOffices.Find(officeProgram.amrefOfficeId);
            ViewBag.officeProgramId = officeProgramId;
            ViewBag.openProjects = db.ProgramProjects.Where(p => p.officeProgramId == officeProgramId).Count();
            ViewBag.projectsClosingThisFy = db.ProgramProjects.Where(p => p.officeProgramId == officeProgramId && p.Projects.endDate.Year == ru.financialYear.endDate.Year).Count();
            ViewBag.projectsClosedLastFy = db.ProgramProjects.Where(p => p.officeProgramId == officeProgramId && p.Projects.endDate.Year == (ru.financialYear.endDate.Year - 1)).Count();
            ViewBag.proposalsToPrc = db.ProgramProposals.Where(p => p.officeProgramId == officeProgramId && p.Proposals.fincancialYearId == ru.financialYear.Id).Count();
            ViewBag.AwardedProposals = db.ProgramProposals.Where(p => p.officeProgramId == officeProgramId && p.Proposals.fincancialYearId == ru.financialYear.Id && p.Proposals.ProposalStatuses.proposalStatusName == "SUCCESSFUL").Count();
            ViewBag.DeclinedProposals = db.ProgramProposals.Where(p => p.officeProgramId == officeProgramId && p.Proposals.fincancialYearId == ru.financialYear.Id && p.Proposals.ProposalStatuses.proposalStatusName == "DECLINED").Count();


            officeProgram = db.OfficePrograms.Find(officeProgramId);
            ProgramDashboard pd = new ProgramDashboard();
            pd.programProjects = pd.getProgramProjects(officeProgramId);
            pd.financialYear = ru.financialYear;
            return View(pd);
        }


        
        public ActionResult ProgramBusinessPlanSummary()
        {


            return View();
        }


        public ActionResult ProgramBusinessPlanPerformance()
        {


            return View();
        }


        public ActionResult OfficeSummary(Guid officeId)
        {
            ViewBag.officeId = officeId;

            return View();
        }


        public ActionResult ProgramProjectList(Guid officeProgramId)
        {
            ViewBag.officeProgramId = officeProgramId;
            ViewBag.officeId = db.OfficePrograms.Find(officeProgramId).amrefOfficeId;
            ViewBag.OfficeProgram = db.OfficePrograms.Find(officeProgramId);

            List<ProgramProject> programProjects = new List<ProgramProject>();

            programProjects = db.ProgramProjects.Where(pp => pp.officeProgramId == officeProgramId).ToList();
          

            return View(programProjects);
        }


        public ActionResult CreateProgramProject(Guid officeProgramId)
        {
            CountryofficeProgrammeReport copr = new CountryofficeProgrammeReport();
            copr.financialYear = copr.getCurrentFinancialYear();
            OfficeProgram op = new OfficeProgram();
            op = db.OfficePrograms.Find(officeProgramId);
            List<Project> projects = new List<Project>();

            projects = copr.getOpenProjectsInCurrentFinancialYear(copr.financialYear.Id, op.amrefOfficeId);

            ViewBag.officeProgramId = officeProgramId;
            ViewBag.officeId = db.OfficePrograms.Find(officeProgramId).amrefOfficeId;
            ViewBag.OfficeProgram = op;
            ViewBag.projectId = new SelectList(projects,"Id","projectShortTitle");

                  return View();
        }

        [HttpPost]
        public ActionResult CreateProgramProject(ProgramProject programProject)
        {
            ProgramProject testProject = new ProgramProject();
            testProject = db.ProgramProjects.Where(p => p.officeProgramId == programProject.officeProgramId && p.projectId == programProject.projectId).FirstOrDefault();
            if (testProject == null)
            {
                programProject.Id = Guid.NewGuid();
                db.ProgramProjects.Add(programProject);
                db.SaveChanges();

                return RedirectToAction("ProgramProjectList", "AmrefOffice", new { officeProgramId = programProject.officeProgramId });
            }
            else
            {
                ViewBag.exists = "Sorry, that project has already been added to this program";
                return RedirectToAction("ProgramProjectList", "AmrefOffice", new { officeProgramId = programProject.officeProgramId });
            }

            return View();
        }

        public ActionResult DeleteProgramProject(Guid programProjectId)
        {
            ProgramProject pp = new ProgramProject();
            pp = db.ProgramProjects.Find(programProjectId);
            ViewBag.officeId = pp.OfficePrograms.amrefOfficeId;
            ViewBag.officeProgramId = pp.officeProgramId;
            db.ProgramProjects.Remove(pp);
            db.SaveChanges();

            return RedirectToAction("ProgramProjectList",new { officeProgramId = ViewBag.officeProgramId });
        }

        public ActionResult ProgramProposalList(Guid officeProgramId)
        {
            ViewBag.officeProgramId = officeProgramId;
            ViewBag.officeId = db.OfficePrograms.Find(officeProgramId).amrefOfficeId;
            ViewBag.OfficeProgram = db.OfficePrograms.Find(officeProgramId);


            List<ProgramProposal> programProposals = new List<ProgramProposal>();

            programProposals = db.ProgramProposals.Where(pp => pp.officeProgramId == officeProgramId).ToList();

            return View(programProposals);
        }


        public ActionResult OfficePrograms(Guid officeId)
        {
            ViewBag.officeId = officeId;

            List<OfficeProgram> officeProgram = new List<OfficeProgram>();

            officeProgram = db.OfficePrograms.Where(p => p.amrefOfficeId == officeId).ToList();
            ViewBag.Office = db.AmrefOffices.Find(officeId);

            return View(officeProgram);
        }

        public ActionResult OfficeDepartments(Guid officeId)
        {
            ViewBag.officeId = officeId;
            List<OfficeDepartment> officeDepartments = new List<OfficeDepartment>();

            officeDepartments = db.OfficeDepartments.Where(d => d.amrefOfficeId == officeId).ToList();
            return View(officeDepartments);
        }
        public ActionResult ProgramCSA()
        {
           
            return View();
        }


        public ActionResult ProgramMonitoring(Guid officeId)
        {

            ViewBag.officeId = officeId;

            return View();
        }

        public ActionResult ProgramEvaluation()
        {


            return View();
        }


        public ActionResult ProgramProjectProfile()
        {


            return View();
        }


        public ActionResult ProgramProposalProfile()
        {
            return View();
        }


        //End of Program Actions
        public ViewResult Details(Guid id)
        {
            AmrefOffice amrefoffice = _amrefOfficeRepository.GetById(id);
            return View(amrefoffice);
        }

       
       
        //
        // GET: /ModAmrefOffice/AmrefOffice/Create

        public ActionResult Create()
        {
            
                ViewBag.countryId = new SelectList(db.Countries.Where(c => c.countryActive == true).OrderBy(c => c.countryName), "countryId", "countryName");
                ViewBag.amrefOfficeTypeId = new SelectList(db.AmrefOfficeTypes.Where(a => a.officeTypeStatus == true).OrderBy(a => a.AmrefOfficeTypeName), "Id", "AmrefOfficeTypeName");
            
                return View();
            
        } 

        //
        // POST: /ModAmrefOffice/AmrefOffice/Create

        [HttpPost]
        public ActionResult Create(AmrefOffice amrefoffice)
        {
            if (ModelState.IsValid)
            {
                string officeName = _amrefOfficeRepository.FindBy(a => a.amrefOfficeName == amrefoffice.amrefOfficeName && a.Id!=amrefoffice.Id).Select(a => a.amrefOfficeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(officeName))
                {
                    TempData["FailMessage"] = "Failed!! Amref Office with Name [" + officeName + "] Exists.";
                    ViewBag.countryId = new SelectList(db.Countries.Where(c => c.countryActive == true).OrderBy(c => c.countryName), "countryId", "countryName");
                    ViewBag.amrefOfficeTypeId = new SelectList(db.AmrefOfficeTypes.Where(a => a.officeTypeStatus == true).OrderBy(a => a.AmrefOfficeTypeName), "Id", "AmrefOfficeTypeName");
            
                    return View("Create");
                }
                else
                {
                    amrefoffice.Id = Guid.NewGuid();
                    _amrefOfficeRepository.Add(amrefoffice);
                    _amrefOfficeRepository.Save();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), amrefoffice.Id);
                    TempData["SuccessMessage"] = "Success!! Amref Office Added Successfully";
                    return RedirectToAction("Index");  
                }
               
            }

            ViewBag.countryId = new SelectList(db.Countries.Where(c => c.countryActive == true).OrderBy(c => c.countryName), "countryId", "countryName");
            ViewBag.amrefOfficeTypeId = new SelectList(db.AmrefOfficeTypes.Where(a => a.officeTypeStatus == true).OrderBy(a => a.AmrefOfficeTypeName), "Id", "AmrefOfficeTypeName");
            
            return View(amrefoffice);
        }
        
        //
        // GET: /ModAmrefOffice/AmrefOffice/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            
                AmrefOffice amrefoffice = _amrefOfficeRepository.GetById(id);
                ViewBag.countryId = new SelectList(db.Countries.Where(c => c.countryActive == true), "Id", "countryName", amrefoffice.countryId);
                ViewBag.amrefOfficeTypeId = new SelectList(db.AmrefOfficeTypes.Where(a => a.officeTypeStatus == true), "Id", "AmrefOfficeTypeName", amrefoffice.amrefOfficeTypeId);
                return View(amrefoffice);
            
            
           
        }

        //
        // POST: /ModAmrefOffice/AmrefOffice/Edit/5

        [HttpPost]
        public ActionResult Edit(AmrefOffice amrefoffice)
        {
            if (ModelState.IsValid)
            {

                string officeName = _amrefOfficeRepository.FindBy(a => a.amrefOfficeName == amrefoffice.amrefOfficeName && a.Id!=amrefoffice.Id).Select(a => a.amrefOfficeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(officeName))
                {
                    TempData["FailMessage"] = "Failed!! Amref Office with Name [" + officeName + "] Exists.";
                    ViewBag.countryId = new SelectList(db.Countries.Where(c => c.countryActive == true), "countryId", "countryName", amrefoffice.countryId);
                    ViewBag.amrefOfficeTypeId = new SelectList(db.AmrefOfficeTypes.Where(a => a.officeTypeStatus == true), "Id", "AmrefOfficeTypeName", amrefoffice.amrefOfficeTypeId);
                    return View("Edit");
                }
                else
                {
                    _amrefOfficeRepository.Edit(amrefoffice, o => o.Id == amrefoffice.Id);
                    _amrefOfficeRepository.Save();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), amrefoffice.Id);
                    TempData["SuccessMessage"] = "Success!! Amref Office Updated Successfully";
                    return RedirectToAction("Index");
                }
               
            }
            ViewBag.countryId = new SelectList(db.Countries.Where(c => c.countryActive == true), "countryId", "countryName", amrefoffice.countryId);
            ViewBag.amrefOfficeTypeId = new SelectList(db.AmrefOfficeTypes.Where(a => a.officeTypeStatus == true), "Id", "AmrefOfficeTypeName", amrefoffice.amrefOfficeTypeId);
            return View(amrefoffice);
        }
        public ActionResult Deactivate(Guid amrefOfficeId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                AmrefOffice amrefoffice = _amrefOfficeRepository.GetById(amrefOfficeId);
                amrefoffice.amrefOfficeStatus = false;
                _amrefOfficeRepository.Edit(amrefoffice, o => o.Id == amrefoffice.Id);
                _amrefOfficeRepository.Save();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to access this module";
                return View("Index");
            }
            
        }
        public ActionResult Activate(Guid amrefOfficeId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                AmrefOffice amrefoffice = _amrefOfficeRepository.GetById(amrefOfficeId);
                amrefoffice.amrefOfficeStatus = true;
                _amrefOfficeRepository.Edit(amrefoffice, o => o.Id == amrefoffice.Id);
                _amrefOfficeRepository.Save();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to access this module";
                return View("Index");
            }
            
        }
        //
        // GET: /ModAmrefOffice/AmrefOffice/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                AmrefOffice amrefoffice = _amrefOfficeRepository.GetById(id);
                return View(amrefoffice);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ModAmrefOffice/AmrefOffice/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            AmrefOffice amrefoffice = _amrefOfficeRepository.GetById(id);
            _amrefOfficeRepository.Delete(amrefoffice);
            _amrefOfficeRepository.Save();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), amrefoffice.Id);
            TempData["SuccessMessage"] = "Success!! Amref Office Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}