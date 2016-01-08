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

        //
        // GET: /ModAmrefOffice/AmrefOffice/

        public AmrefOfficeController(
            IEntityRepository<AmrefOffice> amrefOfficeRepository, 
            IEntityRepository<OfficeProgram> officeProgramRepository,
            IEntityRepository<OfficeDepartment> officeDepartmentRepository)
        {
            _amrefOfficeRepository = amrefOfficeRepository;
            _officeProgramRepository = officeProgramRepository;
            _officeDepartmentRepository = officeDepartmentRepository;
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


        public ActionResult OfficeEvaluation()
        {

            return View();
        }





        public ActionResult EditOfficeDetail()
        {
            var officeId = new Guid("FC0484EF-E1FD-4BBC-AF67-27D380E8A84E");
            var aod = new AmrefOfficeDetail();
            aod.amrefOffice =_amrefOfficeRepository.GetById(officeId);
            aod.officePrograms = _officeProgramRepository.FindBy(o => o.amrefOfficeId == officeId);
            aod.officeDepartments = _officeDepartmentRepository.FindBy(o => o.amrefOfficeId == officeId);
            return View(aod);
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