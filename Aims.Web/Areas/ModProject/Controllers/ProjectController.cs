using Aims.Web.Controllers;

namespace Aims.Areas.ModProject.Controllers
{
    using Core;
    using Web;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Entity;
    using System.Data.Entity.Validation;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using Aims.Areas.ModProject.Models;
    using Aims.Models;
    using Aims.ViewModel;
    using System.Reflection;
    using Aims.Areas.ModProject.ViewModels;
    using System.Text;
    using Aims.Areas.ModReport.ViewModels;
    using System.Threading.Tasks;
    using Rotativa;
    using Web.Areas.ModProject.ViewModels;
    using ModReport.ViewModels.Projects;
    using ModMonitoring.Models.Targets;
    using ModBusinessPlan.Models;
    using ModIndicator.Models;
    using Web.Areas.ModProject.Models;
    using System.Web.Mvc.Html;
    using ModMonitoring.ViewModel;
    using Web.Areas.ModMonitoring.Models;
    using Newtonsoft.Json;
    using Web.Areas.ModAmrefOffice.ViewModels;
    using Web.Areas.ModAmrefOffice.Models;
    public class ProjectController : AimsController
    {
        private readonly IEntityRepository<Project> _projectRepository;
        private readonly IEntityRepository<SuperAdmin> _superAdminRepository;
        private readonly IEntityRepository<HQAdmin> _hqAdminRepository;
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        private ActivityLogManager alm = new ActivityLogManager();
        private readonly IProjectSecurityRepository _projectSecurityRepository;
        private readonly IProjectListRepository _projectListRepository;
        private readonly IEntityRepository<ProjectLocation> _projectLocationRepository;
        private readonly IEntityRepository<ProjectPartner> _projectPartnerRepository;
        private readonly IEntityRepository<ProjectCountry> _projectCountryRepository;
        private readonly IEntityRepository<ProjectImplementingOffice> _projectImplementingOfficeRepository;
        private readonly IEntityRepository<ProjectSupportOffice> _projectSupportOfficeRepository;
        private readonly IEntityRepository<ProjectObjective> _projectObjectiveRepository;
        const int pageSize = 10;
        private IEntityRepository<Disaggregator> _disaggregatorRepository;
        private IEntityRepository<Indicator> _indicatorRepository;
        private IEntityRepository<ProjectIndicator> _projectIndicatorRepository;
        private IEntityRepository<AggregatorDisaggregator> _aggregatorDisaggregatorRepository;
        private IEntityRepository<ProjectIndicatorValue> _projectIndicatorValueRepository;
        private readonly ISecurityManager _securityManager;

        public ProjectController(
            IEntityRepository<Project> projectRepository,
            IEntityRepository<SuperAdmin> superAdminRepository,
            IEntityRepository<HQAdmin> hqAdminRepository,
            IProjectSecurityRepository projectSecurityRepository,
            IProjectListRepository projectListRepository,

            IEntityRepository<ProjectLocation> projectLocationRepository,
            IEntityRepository<ProjectPartner> projectPartnerRepository,
            IEntityRepository<ProjectCountry> projectCountryRepository,
            IEntityRepository<ProjectImplementingOffice> projectImplementingOfficeRepository,
            IEntityRepository<ProjectSupportOffice> projectSupportOfficeRepository,
            IEntityRepository<ProjectObjective> projectObjectiveRepository,
            IEntityRepository<Disaggregator> disaggregatorRepository,
            IEntityRepository<Indicator> indicatorRepository,
            IEntityRepository<ProjectIndicator> projectIndicatorRepository,
            IEntityRepository<AggregatorDisaggregator> aggregatorDisaggregatorRepository,
            IEntityRepository<ProjectIndicatorValue> projectIndicatorValueRepository,
            ISecurityManager securityManager

            )
        {
            _projectRepository = projectRepository;
            _projectRepository.Audit = true;

            _superAdminRepository = superAdminRepository;
            _hqAdminRepository = hqAdminRepository;
            _projectSecurityRepository = projectSecurityRepository;
            _projectListRepository = projectListRepository;

            _projectLocationRepository = projectLocationRepository;
            _projectPartnerRepository = projectPartnerRepository;
            //_projectCoRecepientRepository = projectCoRecepientRepository;
            _projectCountryRepository = projectCountryRepository;
            _projectImplementingOfficeRepository = projectImplementingOfficeRepository;
            _projectSupportOfficeRepository = projectSupportOfficeRepository;
            _projectObjectiveRepository = projectObjectiveRepository;
            _disaggregatorRepository = disaggregatorRepository;
            _indicatorRepository = indicatorRepository;
            _projectIndicatorRepository = projectIndicatorRepository;
            _aggregatorDisaggregatorRepository = aggregatorDisaggregatorRepository;
            _projectIndicatorValueRepository = projectIndicatorValueRepository;
            _securityManager = securityManager;
        }


        //
        // GET: /ModProject/Project/

        public ActionResult Index()
        {

            //bool authoriseCreate = projectSecurityRepository.checkProjectCreateRight(HttpContext.User.Identity.Name.ToString());

            //if (authoriseCreate)
            //{
            //    //authorised = true;
            //    ViewBag.authoriseCreate = authoriseCreate;
            //}

            //var projects = db.Projects.Include(p => p.projectStatuses).Include(p => p.projectRecepientTypes).Include(p => p.Persons).Where(p=>p.projectState==true).OrderByDescending(p=>p.startDate).ToList();
            //foreach (var project in projects)
            //{
            //    bool authoriseEdit = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Edit", project.Id);
            //    if (authoriseEdit == true)
            //    {
            //        ViewBag.authoriseEdit = authoriseEdit;
            //    }
            //}

            var person = _projectSecurityRepository.GetPersonfromLoginName(HttpContext.User.Identity.Name.ToString());
            var ha = _hqAdminRepository.GetById(person.Id);
            var sa = _superAdminRepository.GetById(person.Id);

            if (sa != null || ha != null)
            {
                return RedirectToAction("AllProjects");

            }

            else if (_projectSecurityRepository.GetCountryAdminProjects(HttpContext.User.Identity.Name.ToString()).Count() > 0)
            {
                return RedirectToAction("CountryProjects", "Project");

            }
            else if (_projectSecurityRepository.GetProjectUserProjects(HttpContext.User.Identity.Name.ToString()).Count() > 0)
            {

                return RedirectToAction("ProjectsByUserGroup");

            }
            else
            {
                return RedirectToAction("AllProjects");

            }
            return View();

        }

        public ActionResult AllOfficeProjects(Guid officeId)
        {
            ProjectListType plt = new ProjectListType();
            plt.office = db.AmrefOffices.Find(officeId);
            return View(plt);

        }
        //This code will be moved to the projectAdmin controller.
        public ActionResult ProjectDetail(Guid projectId)
        {
            //User.Identity.Name
            //if (_securityManager.UserHasRole())

            ViewBag.projectId = projectId;
            ViewBag.project = db.Projects.Find(projectId);
            //   bool authorised = projectSecurityRepository.checkProjectEditRight(HttpContext.User.Identity.Name.ToString(),Id);
            ProjectDetail pd = new ProjectDetail();
            pd.project = _projectRepository.FindBy(p => p.Id == projectId).FirstOrDefault();
            //  pd.projectStatuses = pd.getProjectStatusById(Id);
            pd.donors = pd.getDonorById(projectId);
            pd.implementingOffices = pd.getImplementingOfficeById(projectId);
            pd.locations = pd.getLocationById(projectId);
            //  pd.projectAttributes = pd.getProjectAttributeById(Id);
            pd.healthSystemBlocks = pd.getHealthSystemBlocksById(projectId);
            pd.strategicDirections = pd.getStrategicDirectionById(projectId);
            pd.projectPartners = pd.getProjectPartnerById(projectId);
            pd.supportOffices = pd.getSupportOfficeById(projectId);
            pd.projectCoRecepients = pd.getProjectCoReceptientById(projectId);
            pd.annualBudgets = pd.getAnnualBudgetById(projectId);
            pd.projectCountries = pd.getCountriesById(projectId);
            pd.projectChallenges = pd.getChallengesById(projectId);
            pd.projectInnovations = pd.getInnovationsById(projectId);
            pd.projectObjectives = pd.getObjectivesById(projectId);
            pd.projectOutputs = pd.getOutputsById(projectId);
            pd.projectOutcomes = pd.getOutcomesById(projectId);
            pd.People = pd.getAllPeople();
            pd.projectOutputs = pd.getOutputsById(projectId);
            pd.projectResearchQuestions = pd.getResearchQuestionsById(projectId);
            pd.projectAchievements = pd.getAchievementsById(projectId);
            pd.projectLessons = pd.getProjectLessonsById(projectId);
            pd.projectMembers = pd.getProjectMembersByProjectId(projectId);
            pd.projectAttributes = pd.getProjectAttributesById(projectId);
            pd.projectRoles = pd.getAllProjectRoles();
            ViewBag.fincancialYearId = new SelectList(pd.getFinancialYears(), "Id", "financialYearName");
            ViewBag.strategicDirectionObjectiveId = new SelectList(db.StrategicDirectionObjectives, "strategicDirectionObjectiveId", "strategicDirectionObjective");
            ViewBag.projectAttributeTypeId = new SelectList(db.ProjectAttributeTypes.Where(p => p.attributeStatus == true), "projectAttributeTypeId", "attributeName");
            ViewBag.userGroupId = new SelectList(db.UserGroup, "userGroupId", "groupName");
            ViewBag.projectRecepientTypeId = new SelectList(db.ProjectRecepientTypes, "Id", "recepientTypeName").AsEnumerable();
            ViewBag.projectRoleId = new SelectList(pd.projectRoles, "projectRoleId", "role");
            return View(pd);
        }


        //  public ActionResult DeleteProgramProject(Guid )

        public ActionResult projectSetup(Guid projectId)
        {

            ViewBag.projectId = projectId;
            ViewBag.project = db.Projects.Find(projectId);
            //   bool authorised = projectSecurityRepository.checkProjectEditRight(HttpContext.User.Identity.Name.ToString(),Id);
            ProjectDetail pd = new ProjectDetail();
            pd.project = db.Projects.Find(projectId);
            //_projectRepository.FindBy(p=>p.Id==projectId).FirstOrDefault();
            //  pd.projectStatuses = pd.getProjectStatusById(Id);
            pd.donors = pd.getDonorById(projectId);
            pd.implementingOffices = pd.getImplementingOfficeById(projectId);
            pd.locations = pd.getLocationById(projectId);
            //  pd.projectAttributes = pd.getProjectAttributeById(Id);
            pd.healthSystemBlocks = pd.getHealthSystemBlocksById(projectId);
            pd.strategicDirections = pd.getStrategicDirectionById(projectId);
            pd.projectPartners = pd.getProjectPartnerById(projectId);
            pd.supportOffices = pd.getSupportOfficeById(projectId);
            pd.projectCoRecepients = pd.getProjectCoReceptientById(projectId);
            pd.annualBudgets = pd.getAnnualBudgetById(projectId);
            pd.projectCountries = pd.getCountriesById(projectId);
            pd.projectChallenges = pd.getChallengesById(projectId);
            pd.projectInnovations = pd.getInnovationsById(projectId);
            pd.projectObjectives = pd.getObjectivesById(projectId);
            pd.projectOutputs = pd.getOutputsById(projectId);
            pd.projectOutcomes = pd.getOutcomesById(projectId);
            pd.People = pd.getAllPeople();
            pd.projectOutputs = pd.getOutputsById(projectId);
            pd.projectResearchQuestions = pd.getResearchQuestionsById(projectId);
            pd.projectAchievements = pd.getAchievementsById(projectId);
            pd.projectLessons = pd.getProjectLessonsById(projectId);
            pd.projectMembers = pd.getProjectMembersByProjectId(projectId);
            pd.projectAttributes = pd.getProjectAttributesById(projectId);
            pd.projectRoles = pd.getAllProjectRoles();
            ViewBag.fincancialYearId = new SelectList(pd.getFinancialYears(), "Id", "financialYearName");
            ViewBag.strategicDirectionObjectiveId = new SelectList(db.StrategicDirectionObjectives, "strategicDirectionObjectiveId", "strategicDirectionObjective");
            ViewBag.projectAttributeTypeId = new SelectList(db.ProjectAttributeTypes.Where(p => p.attributeStatus == true), "projectAttributeTypeId", "attributeName");
            ViewBag.userGroupId = new SelectList(db.UserGroup, "userGroupId", "groupName");
            ViewBag.projectRecepientTypeId = new SelectList(db.ProjectRecepientTypes, "Id", "recepientTypeName").AsEnumerable();
            ViewBag.projectRoleId = new SelectList(pd.projectRoles, "projectRoleId", "role");
            return View(pd);
        }

        public ActionResult projectActuals(Guid projectId)
        {
            ReportUtils ru = new ReportUtils();
            Guid financialYearId = ru.getCurrentFinancialYear().Id;
            List<ProjectIndicator> projectIndicators = new List<ProjectIndicator>();
            List<IndicatorDataSet> ids = new List<IndicatorDataSet>();
            ViewBag.projectId = projectId;
            ViewBag.project = db.Projects.Find(projectId);

            projectIndicators = db.ProjectIndicators.Where(pi => pi.projectId == projectId).GroupBy(i => i.indicatorId).Select(g => g.FirstOrDefault()).Distinct().ToList();

            foreach (var item in projectIndicators)
            {
                if (item.indicatorId != null)
                {
                    IndicatorDataSet d = new IndicatorDataSet(projectId, financialYearId, item.indicatorId);

                    if (d != null)
                    {

                        ids.Add(d);
                    }
                }
            }
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "Id", "financialYearName");

            return View(ids);
        }


        [HttpPost]
        public ActionResult projectActuals(List<IndicatorDataSet> dataset, Guid financialYearId, string month)
        {
            var projectId = dataset.First().project.Id;
            var indicatorsExist = _projectIndicatorValueRepository
                                .GetAll()
                                .Any(i => i.projectId == projectId && i.fincancialYearId == financialYearId && i.month == month);
            if (indicatorsExist)
            {
                return RedirectToAction("EditProjectActuals",
                    new
                    {
                        projectId = projectId,
                        financialYearId = financialYearId,
                        month = month
                    });
            }

            foreach (var row in dataset)
            {
                var indicatorRow = new ProjectIndicatorValue {
                    Id = Guid.NewGuid(),
                    indicatorId = row.indicator.Id,
                    projectId = row.project.Id,
                    ActualValue = !string.IsNullOrEmpty(row.ActualValue) ? row.ActualValue : row.disaggregators?[0]?.ActualValue,
                    DisaggregatorValue = JsonConvert.SerializeObject(row.disaggregators),
                    month = month,
                    dateReported = DateTime.Now,
                    fincancialYearId = financialYearId,
                    approved = false,
                    confirmed = false,
                    comments = string.Empty,
                };
                _projectIndicatorValueRepository.Add(indicatorRow);
                _projectIndicatorValueRepository.Save();
            }
            return RedirectToAction("ReportingSummary", new { projectId = dataset.First().project.Id, financialYearId = financialYearId });
        }


        public ActionResult EditProjectActuals(Guid projectId, Guid financialYearId, String month)
        {
            month.Trim();
            //var indicators = _projectIndicatorValueRepository
            //                .GetAll()
            //                .Where(i => i.projectId == projectId && i.fincancialYearId == financialYearId && i.month == month)
            //                .ToList();
            //indicators.ForEach(i =>
            //{
            //    i.Projects = _projectRepository.GetById(i.projectId);
            //    i.Disaggregators = JsonConvert.DeserializeObject<List<DisaggregatorSet>>(i.DisaggregatorValue);
            //});

            List<ProjectIndicatorValue> indicators = new List<ProjectIndicatorValue>();
            indicators = db.ProjectIndicatorValues.Where(p => p.projectId == projectId && p.fincancialYearId == financialYearId && p.month.Trim() == month).ToList();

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
            return View(indicators);
        }

        [HttpPost]
        public ActionResult EditProjectActuals(List<ProjectIndicatorValue> projectIndicatorValue)
        {
            foreach (var row in projectIndicatorValue)
            {
                // var indicatorRow = _projectIndicatorValueRepository.GetById(row.Id);
                ProjectIndicatorValue indicatorRow = new ProjectIndicatorValue();
                indicatorRow.Id = row.Id;
                indicatorRow.ActualValue = !string.IsNullOrEmpty(row.ActualValue) ? row.ActualValue : null;
                indicatorRow.DisaggregatorValue = JsonConvert.SerializeObject(row.Disaggregators);
                indicatorRow.month = row.month;
                indicatorRow.indicatorId = row.indicatorId;
                indicatorRow.ActualValue = row.ActualValue;
                indicatorRow.approved = false;
                indicatorRow.projectId = row.projectId;
                indicatorRow.dateReported = DateTime.Now;
                indicatorRow.fincancialYearId = row.fincancialYearId;
                indicatorRow.confirmed = false;
                indicatorRow.comments = string.Empty;

                //db.Entry(indicatorRow).State = EntityState.Modified;
                //db.SaveChanges();

                _projectIndicatorValueRepository.Edit(indicatorRow, i => i.Id == row.Id);
            }
            return RedirectToAction("ReportingSummary", new { projectId = projectIndicatorValue.First().Projects.Id, financialYearId = projectIndicatorValue.First().fincancialYearId });
        }

        public ActionResult ReportingSummary(Guid projectId, Guid financialYearId)
        {
            ReportUtils ru = new ReportUtils();
            ProjectPerformanceReport pmr = new ProjectPerformanceReport();
            if (financialYearId == Guid.Empty)
            {
                financialYearId = ru.getCurrentFinancialYear().Id;
            }
            ViewBag.projectId = projectId;
            ViewBag.project = db.Projects.Find(projectId);
            ViewBag.projectYtdAchievement = pmr.getProjectYtdAchieved(projectId, financialYearId);
            ViewBag.financialYear = db.FinancialYears.Find(financialYearId);
            ProjectReportingSummary pr = new ProjectReportingSummary();
            List<ProjectReportingSummary> prs = new List<ProjectReportingSummary>();
            prs = pr.getSummaryReport(projectId, financialYearId);
            return View(prs);
        }




        public ActionResult selectReportingFy(Guid projectId)
        {
            ViewBag.projectId = projectId;
            List<FinancialYear> financialYears = new List<FinancialYear>();
            ReportUtils ru = new ReportUtils();
            financialYears = db.FinancialYears.ToList();
            ViewBag.fy = ru.getCurrentFinancialYear();
            @ViewBag.financialYears = financialYears;
            return View();
        }

        public ActionResult selectTargetReportingFy(Guid projectId)
        {
            ViewBag.projectId = projectId;
            List<FinancialYear> financialYears = new List<FinancialYear>();
            ReportUtils ru = new ReportUtils();
            financialYears = db.FinancialYears.ToList();
            ViewBag.fy = ru.getCurrentFinancialYear();
            @ViewBag.financialYears = financialYears;
            return View();
        }

        public ActionResult TargetSetting(Guid projectId, Guid financialYearId)
        {
            List<MonthlyTarget> mt = new List<MonthlyTarget>();

            mt = db.MonthlyTargets.Where(m => m.projectId == projectId && m.fincancialYearId == financialYearId).ToList();

            if(mt.Count()<=0)
            {
                return RedirectToAction("CreateMonthlyTarget", new { projectId = projectId, financialYearId = financialYearId });
            }
            else
            {
                return RedirectToAction("EditTarget", new { projectId = projectId, financialYearId = financialYearId });
            }

            return View();
        }



        public ActionResult EditTarget(Guid projectId, Guid financialYearId)
        {
            List<MonthlyTarget> mt = db.MonthlyTargets.Where(m => m.projectId.Equals(projectId) && m.fincancialYearId == financialYearId).ToList();
            ViewBag.projectId = projectId;
            ViewBag.financialYearId = financialYearId;
            ViewBag.ProjectTitle = db.Projects.Find(projectId).projectShortTitle;
            ViewBag.financialYearName = db.FinancialYears.Find(financialYearId).financialYearName;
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
        public ActionResult EditTarget(List<MonthlyTarget> monthlytarget, Guid projectId, Guid financialYearId)
        {
            if (ModelState.IsValid)
            {
                foreach (MonthlyTarget mt in monthlytarget)
                {
                    mt.projectId = projectId;
                    db.Entry(mt).State = EntityState.Modified;
                    db.SaveChanges();
                }

                return RedirectToAction("monthlyTarget", "Project", new { projectId = projectId, fincancialYearId = financialYearId });
            }
            //ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName", monthlytarget.fincancialYearId);
            // ViewBag.Id = new SelectList(db.Projects, "Id", "projectShortTitle", monthlytarget.Id);
            return View(monthlytarget);
        }


        public JsonResult LoadStrategicObjectives(string term)
        {
            var sdlist = (from sd in db.StrategicDirectionObjectives where sd.strategicDirectionObjective.ToLower().Contains(term.ToLower())  select new { sdName = sd.strategicDirectionObjective , strategicDirectionId = sd.strategicDirectionObjectiveId }).Distinct().ToList();
            return Json(sdlist, JsonRequestBehavior.AllowGet);
        }

       public ActionResult Dashboard(Guid projectId) 
        {
            ViewBag.projectId = projectId;
            ViewBag.project = db.Projects.Find(projectId);
            var dashboard = new ProjectDashBoardViewModel();
            dashboard.getCompletedTasks(projectId);
            dashboard.getProgramaticPerformance(projectId);
            dashboard.getpendingTasks(projectId);
            dashboard.allProjectTasks(projectId);
            dashboard.getProjectActivites(projectId);
            dashboard.getProjectMembers(projectId);
            dashboard.getProfileCompletionPercentage(projectId);
        //    dashboard.Reload();
            return View(dashboard);
        }

        public ActionResult projectIndicatorActuals(Guid projectId)
        {
            List<ProjectDoubleAggregationIndicator> pdai = new List<ProjectDoubleAggregationIndicator>();
            List<ProjectIndicator> projectIndicators = new List<ProjectIndicator>();
            List<Aggregator> aggregators = new List<Aggregator>();
            projectIndicators = _projectIndicatorRepository.FindBy(i => i.projectId == projectId).ToList();
            aggregators = projectIndicators.Select(i => i.Aggregators).Distinct().ToList();

                       
            return View(pdai);
        }

        public ActionResult AddProject()
        {
            ViewBag.projectStatusId = new SelectList(db.ProjectStatus.OrderBy(p => p.projectStatusName), "Id", "projectStatusName");
            ViewBag.projectRecepientTypeId = new SelectList(db.ProjectRecepientTypes.OrderBy(p => p.recepientTypeName), "Id", "recepientTypeName");
            ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName");
            return View();
        }

        public ActionResult AddProjectProfile()
        {

            return View();
        }

        public ActionResult EditProject(Project project)
        {
            ViewBag.projectStatusId = new SelectList(db.ProjectStatus.OrderBy(p => p.projectStatusName), "Id", "projectStatusName", project.projectStatusId);
            ViewBag.projectRecepientTypeId = new SelectList(db.ProjectRecepientTypes.OrderBy(p => p.recepientTypeName), "Id", "recepientTypeName", project.projectRecepientTypeId);
            ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName", project.personId);

            return View();
        }

        public ActionResult EditProjectProfile()
        {

            return View();
        }


        public ActionResult monthlyTarget(Guid projectId, Guid fincancialYearId)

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

        public ActionResult CreateMonthlyTarget(Guid projectId, Guid financialYearId)
        {
            ReportUtils ru = new ReportUtils();
            ViewBag.projectId=projectId;
            ViewBag.project = db.Projects.Find(projectId);
            ViewBag.financialYearId = db.FinancialYears.Find(financialYearId);
            MonthlyTarget mt = new MonthlyTarget();
            mt.Indicators = db.ProjectIndicators.Where(i => i.projectId == projectId).Select(i => i.Indicators).Distinct().ToList();
            if (mt.Indicators.Count() <= 0)
            {
                TempData["NoTemplate"] = "There are no indicators available for this project.  Please adopt an indicator template";
                ViewBag.noIndicatorTemplates = "There are no indicator templates selected.  Please adopt an indicator template";
            }
            // ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "Id", "financialYearName");

        //    ViewBag.financialYearId = db.FinancialYears.ToList();
            // ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle");
            return View(mt);
        }


        [HttpPost]
        public ActionResult CreateMonthlyTarget(List<MonthlyTarget> monthlytarget, Guid financialYearId, Guid projectId)
        {

            if (ModelState.IsValid)
            {
                foreach (MonthlyTarget mt in monthlytarget)
                {
                    if (!(mt.October.Equals(null) && mt.November.Equals(null) && mt.December.Equals(null) && mt.January.Equals(null) && mt.February.Equals(null) && mt.February.Equals(null) && mt.March.Equals(null) && mt.April.Equals(null) && mt.May.Equals(null) && mt.June.Equals(null) && mt.July.Equals(null) && mt.August.Equals(null) && mt.September.Equals(null)))
                    {
                        mt.projectId = projectId;
                        mt.monthlyTargetId = Guid.NewGuid();
                        mt.fincancialYearId = financialYearId;
                        db.MonthlyTargets.Add(mt);
                        db.SaveChanges();
                    }
                }
                return RedirectToAction("monthlyTarget", "Project", new { projectId = projectId, fincancialYearId = financialYearId });
            }

            //ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName", monthlytarget.fincancialYearId);
            // ViewBag.Id = new SelectList(db.Projects, "Id", "projectShortTitle", monthlytarget.Id);
            return View(monthlytarget);
        }


        public ActionResult SelectReportingPeriod(Guid projectId)
       {
            List<FinancialYear> financialYears = new List<FinancialYear>();

            financialYears = db.FinancialYears.ToList();
            return View();
        }


        public ActionResult EditMonthlyTarget(Guid projectId, Guid fincancialYearId)
        {
            // List<MonthlyTarget> mt = db.MonthlyTargets.Where(m => m.projectId==projectId && m.fincancialYearId == fincancialYearId).ToList();
            List<MonthlyTarget> mt = new List<MonthlyTarget>();
            mt = (from m in db.MonthlyTargets where m.projectId == projectId && m.fincancialYearId == fincancialYearId select m).ToList();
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


        [HttpPost]
        public ActionResult SaveEditMonthlyTarget(List<MonthlyTarget> monthlytarget, Guid projectId, Guid fincancialYearId)
        {
            if (ModelState.IsValid)
            {
                foreach (MonthlyTarget mt in monthlytarget)
                {
                    mt.projectId = projectId;
                    db.Entry(mt).State = EntityState.Modified;
                    db.SaveChanges();
                }

                return RedirectToAction("monthlyTarget", "Project", new { projectId = projectId, fincancialYearId = fincancialYearId });
            }
            //ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName", monthlytarget.fincancialYearId);
            // ViewBag.Id = new SelectList(db.Projects, "Id", "projectShortTitle", monthlytarget.Id);
            return View(monthlytarget);
        }

        [HttpPost]
        public ActionResult EditProjectCoRecepient(ProjectCoRecepient projectcorecepient)

        {
            if (ModelState.IsValid)
            {
                db.Entry(projectcorecepient).State = EntityState.Modified;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Success!! Project Added Successfully";
                return RedirectToAction("ProjectSetup", "Project", new { projectId = projectcorecepient.ProjectId});
                
            }
            else
            {
                TempData["Update Failed!!"] = "Error! The changes you made were not saved";
                return RedirectToAction("ProjectSetup");
            }


            return View();

        }



        public JsonResult LoadCountries(string term)
        {
            var countrylist = (from country in db.Countries where country.countryName.ToLower().Contains(term.ToLower()) && country.countryActive == true select new { countryName = country.countryName, countryId = country.Id }).ToList();
            return Json(countrylist, JsonRequestBehavior.AllowGet);
        }



        public ActionResult ProjectMemberList(Guid projectId)
        {
            
            ViewBag.projectTitle = db.Projects.Find(projectId).projectShortTitle;
            List<ProjectMember> pm = new List<ProjectMember>();

            pm = db.ProjectMembers.Where(p=>p.projectId==projectId).ToList();

            return View(pm);
        }

        public ActionResult AddProjectMember(Guid projectId)
        {
            Project project = db.Projects.Find(projectId);
            ViewBag.projectId = projectId;
            ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName", project.personId);
            ViewBag.ProjectRoleId = new SelectList(db.ProjectRoles, "projectRoleId", "role");    

            return View();
        }


        [HttpPost]
        public ActionResult AddProjectMember(ProjectMember projectmember)
        {
            ViewBag.projectId = projectmember.projectId;
            if (ModelState.IsValid)
            {
                projectmember.Id = Guid.NewGuid();
                projectmember.active = true;
                db.ProjectMembers.Add(projectmember);
                db.SaveChanges();
                return RedirectToAction("projectSetup",new { projectId=ViewBag.projectId});
            }

            return View();
        }

        public ActionResult EditProjecMember(Guid projectMemberId)
        {
            ProjectMember pm = new ProjectMember();
            
            pm = db.ProjectMembers.Where(p => p.Id == projectMemberId).FirstOrDefault();
            Project project = new Project();
            project = db.Projects.Find(pm.projectId);
            ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName", pm.personId);
            ViewBag.ProjectRoleId = new SelectList(db.ProjectRoles, "projectRoleId", "role",pm.projectRoleId);

            return View(pm);
        }

        [HttpPost]
        public ActionResult EditProjecMember(ProjectMember projectmember)
        {
            if (ModelState.IsValid)
            {
                db.Entry(projectmember).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("ProjectMemberList");
            }

            return View();
        }

        public ActionResult ApproveProjectMember(Guid id)
        {
            ProjectMember pm = new ProjectMember();

            pm = db.ProjectMembers.Find(id);
            pm.active = true;

            db.Entry(pm).State = EntityState.Modified;
            db.SaveChanges();

            return RedirectToAction("ProjectMemberList");
        }


        public ActionResult DeactivateProjectMember(Guid id)
        {
            ProjectMember pm = new ProjectMember();

            pm = db.ProjectMembers.Find(id);
            pm.active = false;

            db.Entry(pm).State = EntityState.Modified;
            db.SaveChanges();

            return RedirectToAction("ProjectMemberList");
        }

        public ActionResult DeleteProjectMember(Guid projectMemberId)

        {
            ProjectMember pm = new ProjectMember();
            pm = db.ProjectMembers.Find(projectMemberId);
            ViewBag.projectId = pm.projectId;
            db.ProjectMembers.Remove(pm);
            db.SaveChanges();
            return RedirectToAction("projectSetup", "Project", new { projectId = ViewBag.projectId });
            
        }

        public ActionResult CreateProjectActivity(Guid projectId)
        {
            ViewBag.projectId = projectId;
            ViewBag.project = db.Projects.Find(projectId);
            //   bool authorised = projectSecurityRepository.checkProjectEditRight(HttpContext.User.Identity.Name.ToString(),Id);
            ProjectDetail pd = new ProjectDetail();
            pd.project = db.Projects.Find(projectId);
            //_projectRepository.FindBy(p=>p.Id==projectId).FirstOrDefault();
            //  pd.projectStatuses = pd.getProjectStatusById(Id);
            pd.donors = pd.getDonorById(projectId);
            pd.implementingOffices = pd.getImplementingOfficeById(projectId);
            pd.locations = pd.getLocationById(projectId);
            //  pd.projectAttributes = pd.getProjectAttributeById(Id);
            pd.healthSystemBlocks = pd.getHealthSystemBlocksById(projectId);
            pd.strategicDirections = pd.getStrategicDirectionById(projectId);
            pd.projectPartners = pd.getProjectPartnerById(projectId);
            pd.supportOffices = pd.getSupportOfficeById(projectId);
            pd.projectCoRecepients = pd.getProjectCoReceptientById(projectId);
            pd.annualBudgets = pd.getAnnualBudgetById(projectId);
            pd.projectCountries = pd.getCountriesById(projectId);
            pd.projectChallenges = pd.getChallengesById(projectId);
            pd.projectInnovations = pd.getInnovationsById(projectId);
            pd.projectObjectives = pd.getObjectivesById(projectId);
            pd.projectOutputs = pd.getOutputsById(projectId);
            pd.projectOutcomes = pd.getOutcomesById(projectId);
            pd.People = pd.getAllPeople();
            pd.projectOutputs = pd.getOutputsById(projectId);
            pd.projectResearchQuestions = pd.getResearchQuestionsById(projectId);
            pd.projectAchievements = pd.getAchievementsById(projectId);
            pd.projectLessons = pd.getProjectLessonsById(projectId);
            pd.projectMembers = pd.getProjectMembersByProjectId(projectId);
            pd.projectAttributes = pd.getProjectAttributesById(projectId);
            pd.projectRoles = pd.getAllProjectRoles();
            ViewBag.fincancialYearId = new SelectList(pd.getFinancialYears(), "Id", "financialYearName");
            ViewBag.strategicDirectionObjectiveId = new SelectList(db.StrategicDirectionObjectives, "strategicDirectionObjectiveId", "strategicDirectionObjective");
            ViewBag.projectAttributeTypeId = new SelectList(db.ProjectAttributeTypes.Where(p => p.attributeStatus == true), "projectAttributeTypeId", "attributeName");
            ViewBag.userGroupId = new SelectList(db.UserGroup, "userGroupId", "groupName");
            ViewBag.projectRecepientTypeId = new SelectList(db.ProjectRecepientTypes, "Id", "recepientTypeName").AsEnumerable();
            ViewBag.projectRoleId = new SelectList(pd.projectRoles, "projectRoleId", "role");
            return View(pd);
        }

        [HttpPost]

        public ActionResult CreateProjectActivity(ProjectActivity projectActivity)
        {
            projectActivity.Id = Guid.NewGuid();

            db.ProjectActivities.Add(projectActivity);
            db.SaveChanges();
            return RedirectToAction("ProjectActivityList", "Project", new { projectId = projectActivity.projectId });

            
        }

        public ActionResult EditProjectActivity(Guid projectActivityId)
        {
            ProjectActivity projectactivity = new ProjectActivity();
            projectactivity = db.ProjectActivities.Find(projectActivityId);
            ViewBag.personId = new SelectList(db.ProjectMembers.Where(p => p.projectId == projectactivity.projectId).Select(p => p.People).OrderBy(p => p.FullName), "Id", "FullName", projectactivity.personId);
            ViewBag.projectId = projectactivity.projectId;
            return View(projectactivity);
        }

        [HttpPost]
        public ActionResult EditProjectActivity(ProjectActivity projectactivity)
        {
            if(ModelState.IsValid)
            {
                db.Entry(projectactivity).State = EntityState.Modified;
                db.SaveChanges();
            return RedirectToAction("ProjectActivityList", "Project", new { projectId = projectactivity.projectId });
            }
            return View();
        }

        public ActionResult ProjectActivityList(Guid projectId)
        {
           
            List<ProjectActivity> projectActivity = new List<ProjectActivity>();
           
            projectActivity = db.ProjectActivities.Where(a => a.projectId == projectId).ToList();
            foreach (var item in projectActivity)
            {
                item.Persons = db.People.Find(item.personId);
            }
            ViewBag.projectTitle = db.Projects.Find(projectId).projectShortTitle;
            ViewBag.projectId = projectId;
            ViewBag.project = db.Projects.Find(projectId);
            
            return View(projectActivity);

        }

        public ActionResult CreateProjectRole()
        {


            return View();
        }

        [HttpPost]
        public ActionResult CreateProjectRole(ProjectRole projectRole)
        {
            if (ModelState.IsValid)
            {
                projectRole.projectRoleId = Guid.NewGuid();
                db.ProjectRoles.Add(projectRole);
                db.SaveChanges();
                return RedirectToAction("CreateProjectRole");
            }
            return View();
        }

        public ActionResult EditProjectRole(Guid projectRoleId)
        {
            ProjectRole projectRole = new ProjectRole();

            projectRole = db.ProjectRoles.Where(r => r.projectRoleId == projectRoleId).FirstOrDefault();

            return View(projectRole);

        }

           [HttpPost]
        public ActionResult EditProjectRole(ProjectRole projectRole)
        {

            if (ModelState.IsValid)
            {
                db.Entry(projectRole).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("ProjectRoleList");
            }

            return View();
        }

        public ActionResult ProjectRoleList()
        {
            List<ProjectRole> projectRoles = new List<ProjectRole>();
            projectRoles = db.ProjectRoles.ToList();
            return View(projectRoles);
        }


        public async Task<ActionResult> Profile()
        {
           Guid projectId = new Guid("af893718-1575-47d8-b7ab-c1b4f171c722");
           ProjectDetail pd = new ProjectDetail();
            pd.projectProfileReport = new ProjectProfileReport();
            pd.projectProfileReport = pd.projectProfileReport.checkProfileCompleteness(projectId);
            pd.project = pd.getProject(projectId);
            // pd.projectStatuses = pd.getProjectStatusById(Id);
            pd.donors = pd.getDonorById(projectId);
            pd.implementingOffices = pd.getImplementingOfficeById(projectId);
            pd.locations = pd.getLocationById(projectId);
            //  pd.projectAttributes = pd.getProjectAttributeById(Id);
            pd.healthSystemBlocks = pd.getHealthSystemBlocksById(projectId);
            pd.strategicDirections = pd.getStrategicDirectionById(projectId);
            pd.projectPartners = pd.getProjectPartnerById(projectId);
            pd.supportOffices = pd.getSupportOfficeById(projectId);
            pd.annualBudgets = pd.getAnnualBudgetById(projectId);
            pd.projectCountries = pd.getCountriesById(projectId);
            pd.projectChallenges = pd.getChallengesById(projectId);
            pd.projectInnovations = pd.getInnovationsById(projectId);
            pd.projectObjectives = pd.getObjectivesById(projectId);
            pd.projectOutputs = pd.getOutputsById(projectId);
            pd.projectOutcomes = pd.getOutcomesById(projectId);
            pd.projectOutputs = pd.getOutputsById(projectId);
            pd.projectResearchQuestions = pd.getResearchQuestionsById(projectId);
            pd.projectAchievements = pd.getAchievementsById(projectId);
            pd.projectLessons = pd.getProjectLessonsById(projectId);
            pd.projectAttributes = pd.getProjectAttributesById(projectId);

            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName");
            // bool authoriseEdit = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Edit", Id);
            bool authoriseEdit = ViewBag.authoriseEdit = _projectSecurityRepository.CheckProjectEditRight(HttpContext.User.Identity.Name.ToString(), projectId);
            return View(pd);
            
        }

        private async Task<ProjectProfileViewModel> GetProfileDetails(Guid id)
        {
            var profile = new ProjectProfileViewModel {ProjectId = id};

            profile.Locations = await _projectLocationRepository.FindBy(p => p.projectId == profile.ProjectId)
                .Select(p => new LocationViewModel {Name = p.Locations.locationName})
                .ToListAsync();

            //profile.CoRecepients = await _projectCoRecepientRepository.FindBy(p => p.ProjectId == profile.ProjectId)
            //    .Select(p => new CoRecepientViewModel {Name = p.Name})
            //    .ToListAsync();

            profile.Countries = await _projectCountryRepository.FindBy(p => p.projectId == profile.ProjectId)
                .Select(p => new CountryViewModel {Name = p.Countrys.countryName})
                .ToListAsync();

            profile.Partners = await _projectPartnerRepository.FindBy(p => p.projectId == profile.ProjectId)
                .Select(p => new ProjectPartnerViewModel {Name = p.partnerName})
                .ToListAsync();

            profile.ImplementingOffices =
                await _projectImplementingOfficeRepository.FindBy(p => p.projectId == profile.ProjectId)
                    .Select(p => new ImplementingOfficeViewModel {Name = p.AmrefOffices.amrefOfficeName})
                    .ToListAsync();

            profile.SupportingOffices = await _projectSupportOfficeRepository.FindBy(p => p.projectId == profile.ProjectId)
                .Select(p => new SupportingOfficeViewModel {Name = p.AmrefOffices.amrefOfficeName})
                .ToListAsync();

            profile.ProjectObjectives = await _projectObjectiveRepository.FindBy(p => p.projectId == profile.ProjectId)
                .Select(p => new ProjectObjectiveViewModel { Name = p.projectObjectiveName })
                .ToListAsync();
            
            return profile;
        }

        public ActionResult Target(Guid projectId)
        {
           
            
            FinancialYear fy = new FinancialYear();
            ReportUtils ru = new ReportUtils();
            Guid fyid = ru.getCurrentFinancialYear().Id;
            fy = db.FinancialYears.Where(f=>f.Id==fyid).FirstOrDefault();

            List<MonthlyTarget>  target = new List<MonthlyTarget>();
            //Todo: Load data
            target = db.MonthlyTargets.Where(p => p.projectId == projectId&&p.fincancialYearId==fy.Id).ToList();
            return View(target);
        }

        public ActionResult Results(Guid projectId) 
        {
            List<ProjectDoubleAggregationIndicator> results = new List<ProjectDoubleAggregationIndicator>();
            List<Indicator> indicators = new List<Indicator>();
            indicators = db.ProjectIndicators.Where(p => p.projectId == projectId).GroupBy(i=>i.indicatorId).Select(g=>g.FirstOrDefault()).Distinct().Select(p => p.Indicators).ToList();

            foreach (var indicator in indicators)
            {
                ProjectDoubleAggregationIndicator pdd = new ProjectDoubleAggregationIndicator();
                pdd.indicator = indicator;
                pdd.projectIndicators = pdd.getProjectIndicators(indicator.Id);
                results.Add(pdd);
               
            }
            return View(results);
        }

      
        public ActionResult CountryProjects()
        {
            string LoginName = HttpContext.User.Identity.Name.ToString();
            var projects = _projectSecurityRepository.GetCountryAdminProjects(LoginName);

            return View(projects);
        }

        public async Task<ActionResult> ProjectsByUserGroup()
        {
            var loginName = HttpContext.User.Identity.Name;
            var projects = _projectSecurityRepository.GetProjectUserProjects(loginName);
            return View(projects);
        }

        public async Task<ActionResult> AllProjects()
        {
            var pl = await _projectRepository
                .GetAll()
                .Include(i => i.ProjectStrategicDirections)
                .ToListAsync();
            return View(pl);

        }

        public ActionResult allProjectsPdf()
        {
            // Todo : A better way need to be made here
            //ProjectListRepository pl = new ProjectListRepository();
            var pl = _projectListRepository as ProjectListRepository;

            //stream the file on browser
            return new ViewAsPdf(pl);

            //activate this to allow download of file
            /*return new ViewAsPdf(pl)
            {
                FileName = "Report.pdf",
                CustomSwitches = "--print-media-type"
            };*/ 

        }

        public ActionResult ProjectsGlobal(Guid officeId)
        {
            ViewBag.officeId = officeId;
            ProjectListType plt = new ProjectListType();

            plt.getAllProjects();
            return View(plt);

        }

        public ActionResult allProjectsExcel(String exportTo)
        {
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
            var pl = _projectListRepository as ProjectListRepository;
            return View(pl);
        }

        public ActionResult ProjectLogs()
        {
            string loginName = HttpContext.User.Identity.Name.ToString();
            string controllerName = this.GetType().Name.ToString();
            //var logs = alm.ProjectLog(this.GetType().Name.ToString(), loginName);
            //var logs = db.ActivityLogs.OrderBy(a => a.activityTime).ToList();
            Guid personId = usermanager.getPersonIdFromUserName(loginName);
            bool superAdmin = usermanager.authorizeSuperAdmin(loginName);
            string email = db.People.Find(personId).emailAddress;
            bool countryAdmin;
            Guid officeId;

            ProjectUserGroup projectManager;
            List<Project> projectAdmin;
            Guid id = Guid.Parse("CD90CB38-B064-4233-8FA1-CE4B5924EAFE");
            Guid checkId;
            List<Project> projects = new List<Project>();
            Simulator sim = db.Simulators.Where(s => s.adminId == personId && s.status == true).FirstOrDefault();
            if (sim != null)
            {
                countryAdmin = usermanager.checkCountryAdmin(sim.personId);
                officeId = db.CountryAdmins.Where(c => c.personId == sim.personId).Select(c => c.amrefOfficeId).FirstOrDefault();
                projectManager = db.ProjectUserGroups.Where(p => p.emailAddress == sim.Persons.emailAddress && p.groupRoleId == id && p.approved == true).FirstOrDefault();
                projectAdmin = db.Projects.Where(p => p.personId == sim.personId).ToList();
                checkId = sim.personId;
                projects = (from pi in db.ProjectImplementingOffices where pi.amrefOfficeId == officeId select pi.Projects).ToList();
            }
            else
            {
                countryAdmin = usermanager.checkCountryAdmin(personId);
                officeId = db.CountryAdmins.Where(c => c.personId == personId).Select(c => c.amrefOfficeId).FirstOrDefault();
                projectManager = db.ProjectUserGroups.Where(p => p.emailAddress == email && p.groupRoleId == id && p.approved == true).FirstOrDefault();
                projectAdmin = db.Projects.Where(p => p.personId == personId).ToList();
                checkId = personId;
                 projects = (from pi in db.ProjectImplementingOffices where pi.amrefOfficeId == officeId select pi.Projects).ToList();
            }
            if (superAdmin == true)
            {
                var logs = db.ActivityLogs.Where(a => a.ObjectName == controllerName).OrderByDescending(a => a.activityTime).ToList();
                return View(logs);

            }
            else
                if (countryAdmin == true)
                {

                   
                    if (projects != null)
                    {
                        foreach (var item in projects)
                        {

                            var logs = db.ActivityLogs.Where(a => a.ObjectName == controllerName && a.recordId == item.Id).OrderByDescending(a => a.activityTime).ToList();
                            return View(logs);


                        }
                    }
                       
                    
                    
                }
                else if (projectAdmin != null)
                {
                  //  List<Project> projects = (from pr in db.Projects where pr.Id == Id select pr).ToList();
                    foreach (var item in projectAdmin)
                    {
                        var logs = db.ActivityLogs.Where(a => a.ObjectName == controllerName && a.recordId == item.Id).OrderByDescending(a=>a.activityTime).ToList();
                        return View(logs);
                    }
                }
                else if (projectManager != null)
                {
                    List<Project> projects1 = (from pr in db.ProjectUserGroups where pr.emailAddress == email select pr.Projects).ToList();
                    foreach (var item in projects1)
                    {
                        var logs = db.ActivityLogs.Where(a => a.ObjectName == controllerName && a.recordId == item.Id).OrderByDescending(a => a.activityTime).ToList();
                        return View(logs);
                    }
                }
            return View();
           
        }
        //public ActionResult GeneratePDF()
        //{
        //    return new Rotativa.ActionAsPdf("Index");
        //}

        public ActionResult AdvancedProjects(List<Guid> strategicDirectionId, List<Guid> implementingOfficeId, List<Guid> supportOfficeId, List<Guid> countryIds, Guid? donorId, string budgetCret, string currencyType, int? amount)
        {
            bool authorised;
            bool authoriseCreate = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Create", null);
            bool authoriseEdit = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Edit", null);
            bool authoriseDelete = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Delete", null);
            if (authoriseCreate)
            {
                authorised = true;
                ViewBag.authorised = authorised;
            }
            if (authoriseEdit)
            {
                authorised = true;
                ViewBag.authorised = authorised;
            }
            var projects = db.Projects.Include(p => p.projectStatuses).Include(p => p.projectRecepientTypes).Include(p => p.Persons).OrderBy(p=>p.startDate);
            List<Project> projectList = new List<Project>();
            if (strategicDirectionId != null)
            {
                foreach (var sdId in strategicDirectionId)
                {
                    var p1 = db.projectStrategicDirections.Where(s => s.strategicDirectionId == sdId).Select(s => s.Project).ToList();
                    foreach (var item in p1)
                    {
                        projectList.Add(item);
                    }
                    
                }

            }

            else
                if (implementingOfficeId != null)
                {
                   
                        foreach (var officeId in implementingOfficeId)
                        {
                            var p2 = db.ProjectImplementingOffices.Where(a => a.amrefOfficeId == officeId).Select(a => a.Projects).ToList();
                            foreach (var item in p2)
                            {
                                projectList.Add(item);
                            }
                         
                        }
                    

                }
                else if (supportOfficeId != null)
                {
                    foreach (var officeId in supportOfficeId)
                    {
                        var p3 = db.ProjectSupportOffices.Where(a => a.amrefOfficeId == officeId).Select(a => a.Projects).ToList();
                        foreach (var item in p3)
                        {
                            projectList.Add(item);
                        }

                    }
                }
                else if (countryIds != null)
                {
                    foreach (var countryId in countryIds)
                    {
                        var p4 = db.ProjectCountries.Where(a => a.countryId == countryId).Select(a => a.Projects).ToList();
                        foreach (var item in p4)
                        {
                            projectList.Add(item);
                        }
                    }
                }
                else if (donorId != null)
                {
                    var p5 = db.ProjectDonors.Where(d => d.donorId == donorId).Select(d => d.Project).ToList();
                    foreach (var item in p5)
                    {
                        projectList.Add(item);
                    }
                }
                else if (budgetCret == "Min" && amount>0)
                {
                    if (currencyType == "All")
                    {
                        var p6 = db.Projects.Where(p => p.totalBudget > amount).ToList();
                        foreach (var item in p6)
                        {
                            projectList.Add(item);
                        }
                    }
                    else
                    {
                        var p7 = db.Projects.Where(p => p.totalBudget > amount && p.currencyType==currencyType).ToList();
                        foreach (var item in p7)
                        {
                            projectList.Add(item);
                        }
                    }
                }
                else if (budgetCret == "Equals" && amount > 0)
                {
                    if (currencyType == "All")
                    {
                        var p6 = db.Projects.Where(p => p.totalBudget == amount).ToList();
                        foreach (var item in p6)
                        {
                            projectList.Add(item);
                        }
                    }
                    else
                    {
                        var p7 = db.Projects.Where(p => p.totalBudget == amount && p.currencyType == currencyType).ToList();
                        foreach (var item in p7)
                        {
                            projectList.Add(item);
                        }
                    }
                }
                else if (budgetCret == "Max" && amount > 0)
                {
                    if (currencyType == "All")
                    {
                        var p6 = db.Projects.Where(p => p.totalBudget < amount).ToList();
                        foreach (var item in p6)
                        {
                            projectList.Add(item);
                        }
                    }
                    else
                    {
                        var p7 = db.Projects.Where(p => p.totalBudget < amount && p.currencyType == currencyType).ToList();
                        foreach (var item in p7)
                        {
                            projectList.Add(item);
                        }
                    }
                }
                //else
                //{
                //    ProjectListRepository = db.Projects.ToList();
                //}

            
            ViewBag.donors = new SelectList(db.ProjectDonors.Select(d => d.Donors).OrderBy(d => d.donorName).Distinct(), "donorId", "donorName");
            return View(projectList.Distinct().OrderBy(p=>p.startDate));
        }
        public ActionResult Deactivate(Guid projectId)
        {
            Project project = db.Projects.Find(projectId);
            project.projectState = false;
            db.Entry(project).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("AdvancedProjects");
        }

        public ActionResult DeactivateAtIndex(Guid projectId)
        {
            Project project = db.Projects.Find(projectId);
            project.projectState = false;
            db.Entry(project).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
   
        public ActionResult Activate(Guid projectId)
        {
            Project project = db.Projects.Find(projectId);
            project.projectState = true;
            db.Entry(project).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("AdvancedProjects");
        }
        public ActionResult SearchProjectLog(Guid ?projectId)
        {
            string loginName = HttpContext.User.Identity.Name.ToString();
            Guid personId = usermanager.getPersonIdFromUserName(loginName);
            bool superAdmin;
            bool countryAdmin;
            Guid officeId;
            Simulator sim = db.Simulators.Where(s => s.adminId == personId && s.status == true).FirstOrDefault();
            if (sim != null)
            {
                countryAdmin = usermanager.checkCountryAdmin(sim.personId);
                superAdmin = usermanager.checkSuperAdmin(sim.personId);
                officeId = db.CountryAdmins.Where(c => c.personId == sim.personId).Select(c => c.amrefOfficeId).FirstOrDefault();
               
                
            }
            else
            {
                countryAdmin = usermanager.checkCountryAdmin(personId);
                superAdmin = usermanager.checkSuperAdmin(personId);
                officeId = db.CountryAdmins.Where(c => c.personId == personId).Select(c => c.amrefOfficeId).FirstOrDefault();
            }
            if (superAdmin == true)
            {
                ViewBag.amrefOfficeId = new SelectList(db.ProjectImplementingOffices.Select(p => p.AmrefOffices).Where(a => a.amrefOfficeStatus == true).OrderBy(a => a.amrefOfficeName).Distinct(), "Id", "amrefOfficeName");

            }
            else if (countryAdmin == true)
            {
                ViewBag.amrefOfficeId = new SelectList(db.ProjectImplementingOffices.Select(p => p.AmrefOffices).Where(a => a.amrefOfficeStatus == true && a.Id == officeId).OrderBy(a => a.amrefOfficeName).Distinct(), "Id", "amrefOfficeName");

            }
            else
            {
                ViewBag.amrefOfficeId = ViewBag.amrefOfficeId = new SelectList(db.ProjectImplementingOffices.Select(p => p.AmrefOffices).Where(a => a.amrefOfficeStatus == true && a.Id == officeId).OrderBy(a => a.amrefOfficeName).Distinct(), "Id", "amrefOfficeName");

            }
            List<ActivityLog> activityLogs = new List<ActivityLog>();
            
            
            var logs = db.ActivityLogs.Where(a => a.recordId == projectId).ToList();
            foreach (var item in logs)
            {
                activityLogs.Add(item);
            }
            List<ProjectImplementingOffice> pio = db.ProjectImplementingOffices.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pio)
            {
                var pioLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in pioLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectSupportOffice> pso = db.ProjectSupportOffices.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pso)
            {
                var psoLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in psoLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectLocation> pl = db.ProjectLocations.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pl)
            {
                var plLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in plLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectCountry> pc = db.ProjectCountries.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pc)
            {
                var pcLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in pcLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectStrategicDirection> psd = db.projectStrategicDirections.Where(p => p.projectId == projectId).ToList();
            foreach (var item in psd)
            {
                var psdLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in psdLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectHeathSystemBlock> phsb = db.ProjectHeathSystemBlocks.Where(p => p.projectId == projectId).ToList();
            foreach (var item in phsb)
            {
                var phsbLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in phsbLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectObjective> po = db.ProjectObjectives.Where(p => p.projectId == projectId).ToList();
            foreach (var item in po)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectOutput> poutput = db.ProjectOutputs.Where(p => p.projectId == projectId).ToList();
            foreach (var item in poutput)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectOutcome> poutcome = db.ProjectOutcomes.Where(p => p.projectId == projectId).ToList();
            foreach (var item in poutcome)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectLesson> plesson = db.ProjectLessons.Where(p => p.projectId == projectId).ToList();
            foreach (var item in plesson)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectInnovation> pinn = db.ProjectInnovations.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pinn)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectResearchQuestion> psr = db.ProjectResearchQuestions.Where(p => p.projectId == projectId).ToList();
            foreach (var item in psr)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectDonor> pd = db.ProjectDonors.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pd)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectPartner> pp = db.ProjectPartners.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pp)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectAchievement> pa = db.ProjectAchievements.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pa)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectAnnualBudget> pab = db.ProjectAnnualBudgets.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pab)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectAttribute> pat = db.ProjectAttributes.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pat)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            if (projectId != null)
            {
                ViewBag.projectTitle = "For "+db.Projects.Find(projectId).projectShortTitle;
            }
            else
            {
                ViewBag.projectTitle = "";
            }
           
            return View(activityLogs.Distinct().OrderByDescending(a=>a.activityTime));
        }
        public ActionResult ProjectManagerLog(Guid? projectId)
        {
            string loginName = HttpContext.User.Identity.Name.ToString();
            Guid personId = usermanager.getPersonIdFromUserName(loginName);
            bool superAdmin = usermanager.authorizeSuperAdmin(loginName);
            List<Project> projectAdmin;
            List<Project> projectManager;
            string email = db.People.Find(personId).emailAddress;
            Guid id = Guid.Parse("CD90CB38-B064-4233-8FA1-CE4B5924EAFE");
            List<Project> projects = new List<Project>();
            Simulator sim = db.Simulators.Where(s => s.adminId == personId && s.status == true).FirstOrDefault();
            if (sim != null)
            {
                projectAdmin = db.Projects.Where(p => p.personId == sim.personId).ToList();
                projectManager = db.ProjectUserGroups.Where(p => p.emailAddress == sim.Persons.emailAddress && p.groupRoleId == id && p.approved == true).Select(p => p.Projects).ToList();
            
            }
            else
            {
                projectAdmin = db.Projects.Where(p => p.personId == personId).ToList();
                projectManager = db.ProjectUserGroups.Where(p => p.emailAddress == email && p.groupRoleId == id && p.approved == true).Select(p => p.Projects).ToList();
            
            }
            foreach (var item in projectAdmin)
            {
                projects.Add(item);
            }
            foreach (var item in projectManager)
            {
                projects.Add(item);
            }
            if (superAdmin == true)
            {
                ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle");
            }
            else
            {
                ViewBag.projectId = new SelectList(projects.Distinct(), "Id", "projectShortTitle");
            }
            List<ActivityLog> activityLogs = new List<ActivityLog>();


            var logs = db.ActivityLogs.Where(a => a.recordId == projectId).ToList();
            foreach (var item in logs)
            {
                activityLogs.Add(item);
            }
            List<ProjectImplementingOffice> pio = db.ProjectImplementingOffices.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pio)
            {
                var pioLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in pioLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectSupportOffice> pso = db.ProjectSupportOffices.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pso)
            {
                var psoLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in psoLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectLocation> pl = db.ProjectLocations.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pl)
            {
                var plLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in plLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectCountry> pc = db.ProjectCountries.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pc)
            {
                var pcLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in pcLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectStrategicDirection> psd = db.projectStrategicDirections.Where(p => p.projectId == projectId).ToList();
            foreach (var item in psd)
            {
                var psdLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in psdLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectHeathSystemBlock> phsb = db.ProjectHeathSystemBlocks.Where(p => p.projectId == projectId).ToList();
            foreach (var item in phsb)
            {
                var phsbLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in phsbLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectObjective> po = db.ProjectObjectives.Where(p => p.projectId == projectId).ToList();
            foreach (var item in po)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectOutput> poutput = db.ProjectOutputs.Where(p => p.projectId == projectId).ToList();
            foreach (var item in poutput)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectOutcome> poutcome = db.ProjectOutcomes.Where(p => p.projectId == projectId).ToList();
            foreach (var item in poutcome)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectLesson> plesson = db.ProjectLessons.Where(p => p.projectId == projectId).ToList();
            foreach (var item in plesson)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectInnovation> pinn = db.ProjectInnovations.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pinn)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectResearchQuestion> psr = db.ProjectResearchQuestions.Where(p => p.projectId == projectId).ToList();
            foreach (var item in psr)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectDonor> pd = db.ProjectDonors.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pd)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectPartner> pp = db.ProjectPartners.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pp)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectAchievement> pa = db.ProjectAchievements.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pa)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectAnnualBudget> pab = db.ProjectAnnualBudgets.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pab)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            List<ProjectAttribute> pat = db.ProjectAttributes.Where(p => p.projectId == projectId).ToList();
            foreach (var item in pat)
            {
                var poLog = db.ActivityLogs.Where(a => a.recordId == item.Id).ToList();
                foreach (var ac in poLog)
                {
                    activityLogs.Add(ac);
                }
            }
            if (projectId != null)
            {
                ViewBag.projectTitle = "For " + db.Projects.Find(projectId).projectShortTitle;
            }
            else
            {
                ViewBag.projectTitle = "";
            }

            return View(activityLogs.Distinct().OrderByDescending(a => a.activityTime));
        }

        public ActionResult DeleteProjectActivity(Guid id)
        {
            ProjectActivity pa = new ProjectActivity();

            pa = db.ProjectActivities.Find(id);
            ViewBag.projectId = pa.projectId;

            db.ProjectActivities.Remove(pa);
            db.SaveChanges();

            return RedirectToAction("ProjectActivityList", new { projectId = ViewBag.projectId });
        }

        public JsonResult GetProjectsByCountry(Guid amrefOfficeId)
        {
            List<Project> projects = (from pi in db.ProjectImplementingOffices where pi.amrefOfficeId == amrefOfficeId select pi.Projects).ToList();
            var projectData = projects.Select(p => new SelectListItem { Text = p.projectLongTitle.ToString(), Value = p.Id.ToString() });

            return Json(projectData, JsonRequestBehavior.AllowGet);
        }
        //
        // GET: /ModProject/Project/Details/5

        public ActionResult Details(Guid id)
        {
            Project project = db.Projects.Find(id);
            if (project == null)
            {
                return HttpNotFound();
            }
            return View(project);
        }

        //
        // GET: /ModProject/Project/Create

        public ActionResult Create()
        {
                
                
                ViewBag.projectStatusId = new SelectList(db.ProjectStatus.OrderBy(p=>p.projectStatusName), "Id", "projectStatusName");
                ViewBag.projectRecepientTypeId = new SelectList(db.ProjectRecepientTypes.OrderBy(p=>p.recepientTypeName), "Id", "recepientTypeName");
                ViewBag.personId = new SelectList(db.People.OrderBy(p=>p.emailAddress), "Id", "FullName");
                return View();
           
        }

        //
        // POST: /ModProject/Project/Create

        [HttpPost]  
        public ActionResult Create(Project project)
        {
            if (ModelState.IsValid)
            {
                string exists = db.Projects.Where(p => p.projectShortTitle == project.projectShortTitle).Select(p => p.projectShortTitle).FirstOrDefault();
                if (!String.IsNullOrEmpty(exists))
                {
                    TempData["FailMessage"] = "Failed!! Project with title [" + exists + "] exists.";
                    ViewBag.projectStatusId = new SelectList(db.ProjectStatus.OrderBy(p => p.projectStatusName), "Id", "projectStatusName");
                    ViewBag.projectRecepientTypeId = new SelectList(db.ProjectRecepientTypes.OrderBy(p => p.recepientTypeName), "Id", "recepientTypeName");
                    ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName");
                    return View("Create");
                }
                else
                {
                    project.Id = Guid.NewGuid();
                    project.managerEmail = db.People.Find(project.personId).emailAddress;
                    project.projectState = true;
                    db.Projects.Add(project);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), project.Id);
                    TempData["SuccessMessage"] = "Success!! Project Added Successfully";
                    return RedirectToAction("projectSetup", "Project", new { projectId = project.Id });
                }
               
            }

            ViewBag.projectStatusId = new SelectList(db.ProjectStatus, "Id", "projectStatusName", project.projectStatusId);
            ViewBag.projectRecepientTypeId = new SelectList(db.ProjectRecepientTypes, "Id", "recepientTypeName", project.projectRecepientTypeId);
            ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName", project.personId);
            return View(project);
        }

        //
        // GET: /ModProject/Project/Edit/5

        public ActionResult Edit(Guid id)
        {
            Project project = db.Projects.Find(id);
            ViewBag.projectId = project.Id;
            if (project == null)
            {
                return HttpNotFound();
            }
                ViewBag.projectStatusId = new SelectList(db.ProjectStatus.OrderBy(p=>p.projectStatusName), "Id", "projectStatusName", project.projectStatusId);
                ViewBag.projectRecepientTypeId = new SelectList(db.ProjectRecepientTypes.OrderBy(p=>p.recepientTypeName), "Id", "recepientTypeName", project.projectRecepientTypeId);
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName", project.personId);
                return View(project);
           
            
            //return View(project);
        }

        //
        // POST: /ModProject/Project/Edit/5

        [HttpPost]
        public ActionResult Edit(Project project)
        {

            project.managerEmail = db.People.Find(project.personId).emailAddress;
            db.Entry(project).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), project.Id);
                    TempData["SuccessMessage"] = "Success!! Project Edited Successfully";
                    return RedirectToAction("projectSetup", "Project", new { projectId = project.Id });
             
                
            
            ViewBag.projectStatusId = new SelectList(db.ProjectStatus, "Id", "projectStatusName", project.projectStatusId);
            ViewBag.projectRecepientTypeId = new SelectList(db.ProjectRecepientTypes, "Id", "recepientTypeName", project.projectRecepientTypeId);
            ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName", project.personId);
            return View(project);
        }

        //
        // GET: /ModProject/Project/Delete/5

        public ActionResult Delete(Guid id)
        {
            Project project = db.Projects.Find(id);
            if (project == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(),id);
            if (authorised == true)
            {
                return View(project);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete this project";
                return View();
            }
        }
        public string ProjectName(Guid projectId)
        {
            return db.Projects.Find(projectId).projectShortTitle;

        }
        //
        // POST: /ModProject/Project/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            Project project = db.Projects.Find(id);
            db.Projects.Remove(project);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Project Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}