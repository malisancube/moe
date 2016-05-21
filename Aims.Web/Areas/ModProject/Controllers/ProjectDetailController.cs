using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Models;
using Aims.Areas.ModProject.ViewModels;
using Aims.Areas.ModProject.Models;
using Aims.ViewModel;
using System.Reflection;
using Rotativa;
using Aims.Areas.ModReport.ViewModels.Projects;

namespace Aims.Areas.ModProject.Controllers
{
    using Web.Areas.ModProject.Models;
    using Web;

    public class ProjectDetailController : AimsController
    {
        UserManager usermanager = new UserManager();
        readonly IProjectSecurityRepository _projectSecurityRepository;
        //
        // GET: /ModProject/ProjectDetail/

        private AimsDataContext db = new AimsDataContext();

        public ProjectDetailController(IProjectSecurityRepository projectSecurityRepository)
        {
            this._projectSecurityRepository = projectSecurityRepository;
        }

        public ActionResult Index(Guid projectId)
        {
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
            pd.project = db.Projects.Find(projectId);
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName");
            // bool authoriseEdit = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Edit", Id);
            bool authoriseEdit = ViewBag.authoriseEdit = _projectSecurityRepository.CheckProjectEditRight(HttpContext.User.Identity.Name.ToString(), projectId);
            return View(pd);
        }

        public ActionResult pdfIndex(Guid projectId)
        {

            ProjectDetail pd = new ProjectDetail();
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
            return new ViewAsPdf(pd);
        }

        public JsonResult LoadStrategicDirections(string term)
        {
            var sdlist = (from sd in db.StrategicDirections where sd.strategicDirectionName.ToLower().Contains(term.ToLower()) || sd.StrategicDirectionNumber.Contains(term) && sd.strategicDirectionStatus == true select new { sdName = sd.strategicDirectionName + "-" + sd.StrategicDirectionNumber, strategicDirectionId = sd.strategicDirectionId }).Distinct().ToList();
            return Json(sdlist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadHealthSystemBlocks(string term)
        {
            var hsblist = (from hsb in db.HealthSystemBlocks where hsb.healthSystemBlockName.ToLower().Contains(term.ToLower()) && hsb.healthSystemBlockStatus == true select new { hsbName = hsb.healthSystemBlockName, healthSystemBlockId = hsb.healthSystemBlockId });
            return Json(hsblist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadCountries(string term)
        {
            var countrylist = (from country in db.Countries where country.countryName.ToLower().Contains(term.ToLower()) && country.countryActive == true select new { countryName = country.countryName, countryId = country.Id }).ToList();
            return Json(countrylist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadDonors(string term)
        {
            var donorlist = (from d in db.Donors where d.donorName.ToLower().Contains(term.ToLower()) || d.donorAbbrev.ToLower().Contains(term.ToLower()) && d.donorActive == true select new { donorName = d.donorName, donorId = d.donorId }).ToList();
            return Json(donorlist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadOffices(string term)
        {
            var officelist = (from office in db.AmrefOffices where office.amrefOfficeName.ToLower().Contains(term.ToLower()) && office.amrefOfficeStatus == true select new { officeNamme = office.amrefOfficeName, amrefOfficeId = office.Id }).ToList();
            return Json(officelist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadLocations(string term)
        {
            var loclist = (from loc in db.Locations where loc.locationName.ToLower().Contains(term.ToLower()) && loc.locationStatus == true select new { LocationName = loc.locationName, locationId = loc.locationId }).ToList();
            return Json(loclist, JsonRequestBehavior.AllowGet);
        }
        //
        // GET: /ModProject/ProjectDetail/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        [HttpPost]
        public JsonResult PostJson(ProjectLesson projectlesson)
        {
            string result = "";
            if (ModelState.IsValid)
            {
                string name = db.ProjectLessons.Where(p => p.projectLessonName == projectlesson.projectLessonName && p.projectId == projectlesson.projectId).Select(p => p.projectLessonName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    result = "Failed!! Project Lesson with Name [" + name + "] Exists.";
                    //return Json(TempData["FailMessage"],JsonRequestBehavior.AllowGet);
                }
                else
                {
                    projectlesson.Id = Guid.NewGuid();
                    db.ProjectLessons.Add(projectlesson);
                    db.SaveChanges();
                    // al.saveActivityLog(this.GetType().Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectlesson.Id);
                    result = "Success!!  Project Lesson Added Successfully";
                    //return RedirectToAction("Edit", "ProjectDetail", new { Id = projectlesson.Id });
                    // return Json(TempData["SuccessMessage"],JsonRequestBehavior.AllowGet);
                }

            }

            //ViewBag.Id = new SelectList(db.Projects, "Id", "projectTitle", projectlesson.Id);
            return Json(result, JsonRequestBehavior.AllowGet);
            //return Json(new
            //{
            //    redirectUrl = Url.Action("Edit", "ProjectDetail", new { Id=projectlesson.Id}),result=result
            //},JsonRequestBehavior.AllowGet);
        }

        //
        // GET: /ModProject/ProjectDetail/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModProject/ProjectDetail/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /ModProject/ProjectDetail/Edit/5

        public ActionResult ProjectNarrative(Guid projectId)
        {
            //   bool authorised = projectSecurityRepository.checkProjectEditRight(HttpContext.User.Identity.Name.ToString(),Id);
            bool authorised = _projectSecurityRepository.CheckProjectEditRight(HttpContext.User.Identity.Name.ToString(), projectId);
            if (authorised == true)
            {
                ProjectDetail pd = new ProjectDetail();
                pd.project = pd.getProject(projectId);
                //  pd.projectStatuses = pd.getProjectStatusById(Id);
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
                ViewBag.fincancialYearId = new SelectList(db.FinancialYears.Where(f => f.financialYearStatus == true), "fincancialYearId", "financialYearName");
                ViewBag.healthSystemBlockId = new SelectList(db.HealthSystemBlocks.Where(h => h.healthSystemBlockStatus == true), "healthSystemBlockId", "healthSystemBlockName");
                ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections.Where(s => s.strategicDirectionStatus == true), "strategicDirectionId", "strategicDirectionName");
                ViewBag.projectAttributeTypeId = new SelectList(db.ProjectAttributeTypes.Where(p => p.attributeStatus == true), "projectAttributeTypeId", "attributeName");
                ViewBag.userGroupId = new SelectList(db.UserGroup, "userGroupId", "groupName");
                return View(pd);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit this project detail information";
                ViewBag.userGroupId = new SelectList(db.UserGroup, "userGroupId", "groupName");
                return View();
            }

        }

        public ActionResult Edit(Guid projectId)
        {
            //   bool authorised = projectSecurityRepository.checkProjectEditRight(HttpContext.User.Identity.Name.ToString(),Id);
            bool authorised = _projectSecurityRepository.CheckProjectEditRight(HttpContext.User.Identity.Name.ToString(), projectId);
            if (authorised == true)
            {
                ProjectDetail pd = new ProjectDetail();
                pd.project = pd.getProject(projectId);
                pd.projectCoRecepients = pd.getProjectCoReceptientById(projectId);
                //  pd.projectStatuses = pd.getProjectStatusById(Id);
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
                ViewBag.fincancialYearId = new SelectList(db.FinancialYears.Where(f => f.financialYearStatus == true), "fincancialYearId", "financialYearName");
                ViewBag.healthSystemBlockId = new SelectList(db.HealthSystemBlocks.Where(h => h.healthSystemBlockStatus == true), "healthSystemBlockId", "healthSystemBlockName");
                ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections.Where(s => s.strategicDirectionStatus == true), "strategicDirectionId", "strategicDirectionName");
                ViewBag.projectAttributeTypeId = new SelectList(db.ProjectAttributeTypes.Where(p => p.attributeStatus == true), "projectAttributeTypeId", "attributeName");
                ViewBag.userGroupId = new SelectList(db.UserGroup, "userGroupId", "groupName");
                ViewBag.projectRecepientType = new SelectList(db.ProjectRecepientTypes, "projectRecepientTypeId", "projectRecepientTypeName");
                return View(pd);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit this project detail information";
                ViewBag.userGroupId = new SelectList(db.UserGroup, "userGroupId", "groupName");
                return View();
            }

        }


       



        //
        // POST: /ModProject/ProjectDetail/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /ModProject/ProjectDetail/Delete/5
        [HttpPost]
        public ActionResult AddProjectCoRecepient(ProjectCoRecepient projectcorecepient)
        {
            if (ModelState.IsValid)
            {
                projectcorecepient.projectCoRecepientId = Guid.NewGuid();
                db.ProjectCoRecepients.Add(projectcorecepient);
                db.SaveChanges();
            }
            return RedirectToAction("projectSetup", "Project", new { projectId = projectcorecepient.ProjectId });

        }
        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModProject/ProjectDetail/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here
 
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
