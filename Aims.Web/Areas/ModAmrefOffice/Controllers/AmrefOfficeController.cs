using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Areas.ModAmrefOffice.Models;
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

namespace Aims.Areas.ModAmrefOffice.Controllers
{ 
    public class AmrefOfficeController : Controller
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
            IEntityRepository <FinancialYear>financialYearRepository)
            
        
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
        }

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            var amrefoffices = db.AmrefOffices.Include(a => a.Country).Include(a => a.AmrefOfficeType).OrderBy(a=>a.amrefOfficeName);
            ViewBag.authorised = authorised;
            return View(amrefoffices.ToList());
        }

        //
        // GET: /ModAmrefOffice/AmrefOffice/Details/5

        public ActionResult csa()
        {

            return View();
        }

        public ActionResult Dashboard()
        {
            ProjectDashBoardViewModel pdv = new ProjectDashBoardViewModel();
             
            return View(pdv);
        }


        public ActionResult OfficeMonitoring()
        {

            return View();
        }

        public ActionResult CreateDepartmentIndicator(Guid officeDepartmentId)
        {
            DepartmentIndicator di = new DepartmentIndicator();
            di.amrefOffice = _officeDepartmentRepository.FindBy(d => d.Id == officeDepartmentId).FirstOrDefault().AmrefOffices;
            di.department=_officeDepartmentRepository.FindBy(d => d.Id == officeDepartmentId).FirstOrDefault().Departments;
            di.financialYear = _financialYearRepository.FindBy(y => y.financialYearStatus == true).ToList();
            di.theme = _themeRepository.GetAll().ToList();
            return View(di);
        }


        public ActionResult CreateDepartmentThemeIndicator(Guid officeDepartmentId)
        {
            DepartmentThemeIndicator dti = new DepartmentThemeIndicator();

            dti.officeDepartmentId = officeDepartmentId;
            ViewBag.ThemeId= new SelectList(_themeRepository.GetAll(),"Id","themeName");
            
            return View(dti);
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
            theme = _themeRepository.GetById(id);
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
        public ActionResult CreateOfficeDepartment(OfficeDepartment officeDepartment, String departmentHead)
        {
            officeDepartment.Id = Guid.NewGuid();
            officeDepartment.personId = _personRepository.FindBy(p => p.FullName == departmentHead).FirstOrDefault().Id;
            _officeDepartmentRepository.Add(officeDepartment);
            _officeDepartmentRepository.Save();
            return RedirectToAction("EditOfficeDetail", "AmrefOffice", new { officeId = officeDepartment.amrefOfficeId });
        }

       
        public ActionResult OfficeEvaluation()
        {

            return View();
        }
        public JsonResult LoadPerson(string term)
        {
            var personlist = (from p in db.People where p.FullName.ToLower().Contains(term.ToLower()) || p.FirstMidName.ToLower().Contains(term.ToLower()) ||p.LastName.ToLower().Contains(term.ToLower()) select new { FullName = p.FullName, Id = p.Id }).ToList();
            return Json(personlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult LoadPersons(string term)
        {
            var personlist = _personRepository.FindBy(p => p.FullName.ToLower().Contains(term.ToLower())).ToList();
            return Json(personlist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult EditOfficeDetail()
        {
            var officeId = new Guid("FC0484EF-E1FD-4BBC-AF67-27D380E8A84E");
            var aod = new AmrefOfficeDetail();
            aod.amrefOffice =_amrefOfficeRepository.GetById(officeId);
            aod.officePrograms = _officeProgramRepository.FindBy(o => o.amrefOfficeId == officeId);
            aod.officeDepartments = _officeDepartmentRepository.FindBy(o => o.amrefOfficeId == officeId);
            aod.department = _departmentRepository.GetAll();
            aod.program = _programmeRepostory.GetAll();
            aod.people = _personRepository.GetAll();
            return View(aod);
        }

        [HttpPost]
        public ActionResult CreateOfficeProgram(OfficeProgram officeprogram)
        {
            officeprogram.Id = Guid.NewGuid();
            _officeProgramRepository.Add(officeprogram);
            _officeProgramRepository.Save();
            return RedirectToAction("EditOfficeDetail", new { officeId=officeprogram.amrefOfficeId});
        }

        public ActionResult ProgrammeList()
        {
            IEnumerable<Programme> p = new List<Programme>();
            p = _programmeRepostory.GetAll();
            return View(p);
        }
        public ActionResult CreateProgramme()
        {
            

            return View();
        }
       
        [HttpPost]
        public ActionResult CreateProgramme(Programme p)
        {
            p.Id = Guid.NewGuid();
           _programmeRepostory.Add(p);
            _programmeRepostory.Save();

            return RedirectToAction("ProgrammeList");
        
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

        public ActionResult CreateDepartment()
        {

            return View();
        }

        

        [HttpPost]
        public ActionResult CreateDepartment(Department department)
        {
            department.Id = Guid.NewGuid();
            _departmentRepository.Add(department);
            _departmentRepository.Save();

            return RedirectToAction("DepartmentList");
        }

        public ActionResult OfficeProjects()
        {
            List<Project> projects = new List<Project>();
            projects = db.Projects.ToList();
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

        public ActionResult ProgramDashboard()
        {


            return View();
        }


        public ActionResult ProgramBusinessPlanSummary()
        {


            return View();
        }


        public ActionResult ProgramBusinessPlanPerformance()
        {


            return View();
        }


        public ActionResult OfficeSummary()
        {


            return View();
        }


        public ActionResult ProgramProjectList()
        {


            return View();
        }

        public ActionResult ProgramProposalList()
        {


            return View();
        }

        public ActionResult ProgramCSA()
        {

            return View();
        }


        public ActionResult ProgramMonitoring()
        {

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
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.countryId = new SelectList(db.Countries.Where(c => c.countryActive == true).OrderBy(c => c.countryName), "countryId", "countryName");
                ViewBag.amrefOfficeTypeId = new SelectList(db.AmrefOfficeTypes.Where(a => a.officeTypeStatus == true).OrderBy(a => a.AmrefOfficeTypeName), "Id", "AmrefOfficeTypeName");

            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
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
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                AmrefOffice amrefoffice = _amrefOfficeRepository.GetById(id);
                ViewBag.countryId = new SelectList(db.Countries.Where(c => c.countryActive == true), "countryId", "countryName", amrefoffice.countryId);
                ViewBag.amrefOfficeTypeId = new SelectList(db.AmrefOfficeTypes.Where(a => a.officeTypeStatus == true), "Id", "AmrefOfficeTypeName", amrefoffice.amrefOfficeTypeId);
                return View(amrefoffice);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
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