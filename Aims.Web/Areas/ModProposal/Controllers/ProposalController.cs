using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Areas.ModProposal.Models;
using Aims.Models;
using Aims.ViewModel;
using System.Reflection;
using System.Text;
using Rotativa;

namespace Aims.Areas.ModProposal.Controllers
{
    using Web.Areas.ModProposal.ViewModels;

    public class ProposalController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();
        public const int RecordsPerPage = 20;
        //
        // GET: /ModProposal/Proposal/

        public ActionResult Index()
        {
            bool authorised;
            bool authoriseCreate = usermanager.authorizeCreateProp(HttpContext.User.Identity.Name.ToString());
            bool authoriseEdit = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Edit",null);
            bool authoriseDelete = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Delete",null);
            ViewBag.authoriseCreate = authoriseCreate;
            if (authoriseEdit)
            {
                authorised = true;
                ViewBag.authorised = authorised;
            }
            if (authoriseDelete)
            {
                authorised = true;
                ViewBag.authorised = authorised;
            }
            var proposals = db.Proposals.Include(p => p.ProposalStatuses).Include(p => p.Persons).OrderBy(p=>p.proposalShortTitle);
            return View(proposals.ToList());
        }

        public ActionResult proposalPipeline() 
        {
            List<Proposal> Proposals = new List<Proposal>();
                Proposals=db.Proposals.ToList();

            return View(Proposals);
        }

        public ActionResult GlobalProposalList()
        {
            List<Proposal> proposals = new List<Proposal>();

            proposals = db.Proposals.ToList();
            return View();
        }

        public ActionResult proposalTraining() 
        {

            return View();
        }

        public ActionResult generalOpportunity()
        {

            return View();
        }

        public ActionResult anticipatedOpportunity()
        {

            return View();
        }


        public ActionResult opportunityUnderDev()
        {

            return View();
        }



         public ActionResult GetProposals(int? pageNum)
        {
            pageNum = pageNum ?? 0;
            ViewBag.IsEndOfRecords = false;
            if (Request.IsAjaxRequest())
            {
                var proposals = GetRecordsForPage(pageNum.Value);
                ViewBag.IsEndOfRecords = (proposals.Any()) && ((pageNum.Value * RecordsPerPage) >= proposals.Last().Key);
                return PartialView("_CustomerRow", proposals);
            }
            else
            {
                LoadAllProposalsToSession();
                ViewBag.Proposals = GetRecordsForPage(pageNum.Value);
                return View("Index");
            }
        }

        public void LoadAllProposalsToSession()
        {
            var customerRepo = new Dictionary<int, Proposal>();
            var proposals = db.Proposals.ToList();
            int propIndex = 1;
            customerRepo=proposals.ToDictionary(x=>propIndex++,x=>x);
            Session["Proposals"] = customerRepo;
            ViewBag.TotalNumberProposals = proposals.Count();
        }

        public Dictionary<int, Proposal> GetRecordsForPage(int pageNum)
        {
            Dictionary<int, Proposal> proposals = (Session["Proposals"] as Dictionary<int, Proposal>);

            int from = (pageNum * RecordsPerPage);
            int to = from + RecordsPerPage;

            
            return proposals
                .Where(x => x.Key > from && x.Key <= to)
                .OrderBy(x => x.Key)
                .ToDictionary(x => x.Key, x => x.Value);
        }

        public ActionResult NewProposal()
        {
            bool authorised = usermanager.authorizeCreateProp(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                ViewBag.proposalStatusId = new SelectList(db.ProposalStatus.OrderBy(p => p.proposalStatusName), "proposalStatusId", "proposalStatusName");
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName");
                ViewBag.fincancialYearId = new SelectList(db.FinancialYears.OrderBy(f => f.financialYearName), "fincancialYearId", "financialYearName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add a project";
            }
            return View();
        }















        public ActionResult ProposalToPdf()
        {
            bool authorised;
            bool authoriseCreate = usermanager.authorizeCreateProp(HttpContext.User.Identity.Name.ToString());
            bool authoriseEdit = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Edit", null);
            bool authoriseDelete = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Delete", null);
            ViewBag.authoriseCreate = authoriseCreate;
            if (authoriseEdit)
            {
                authorised = true;
                ViewBag.authorised = authorised;
            }
            if (authoriseDelete)
            {
                authorised = true;
                ViewBag.authorised = authorised;
            }
            var proposals = db.Proposals.Include(p => p.ProposalStatuses).Include(p => p.Persons).OrderBy(p => p.proposalShortTitle);
            return new ViewAsPdf(proposals.ToList());
        }

        public ActionResult ExportData(String exportTo)
        {
            bool authorised;
            bool authoriseCreate = usermanager.authorizeCreateProp(HttpContext.User.Identity.Name.ToString());
            bool authoriseEdit = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Edit", null);
            bool authoriseDelete = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Delete", null);
            ViewBag.authoriseCreate = authoriseCreate;
            if (authoriseEdit)
            {
                authorised = true;
                ViewBag.authorised = authorised;
            }
            if (authoriseDelete)
            {
                authorised = true;
                ViewBag.authorised = authorised;
            }
            
            //object to get the file type to download
            object exportToFile = new StringBuilder(exportTo.ToUpper()).ToString();

            //for excel format
            if(exportToFile.Equals("CSV"))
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
            var proposals = db.Proposals.Include(p => p.ProposalStatuses).Include(p => p.Persons).OrderBy(p => p.proposalShortTitle);
            return View(proposals.ToList());
        }

        //
        // GET: /ModProposal/Proposal/Details/5

        public ActionResult Details(Guid id )
        {
            Proposal proposal = db.Proposals.Find(id);
            if (proposal == null)
            {
                return HttpNotFound();
            }
            return View(proposal);
        }

        //
        // GET: /ModProposal/Proposal/Create

        public ActionResult Dashboard()
        {
            var dashboard = new ProposalDashBoardViewModel();
            //dashboard.SuccessRates
            
            return View(dashboard);
        }


        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeCreateProp(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                ViewBag.proposalStatusId = new SelectList(db.ProposalStatus.OrderBy(p=>p.proposalStatusName), "proposalStatusId", "proposalStatusName");
                ViewBag.personId = new SelectList(db.People.OrderBy(p=>p.emailAddress), "Id", "FullName");
                ViewBag.fincancialYearId = new SelectList(db.FinancialYears.OrderBy(f => f.financialYearName), "fincancialYearId", "financialYearName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add a project";
                return View();
            }
           
        }

        //
        // POST: /ModProposal/Proposal/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Proposal proposal)
        {
            if (ModelState.IsValid)
            {
                string exist = db.Proposals.Where(p => p.proposalShortTitle == proposal.proposalShortTitle).Select(p => p.proposalShortTitle).FirstOrDefault();
                if (!String.IsNullOrEmpty(exist))
                {
                    TempData["FailMessage"] = "Failed!! Proposal with title [" + exist + "] exists";
                    ViewBag.proposalStatusId = new SelectList(db.ProposalStatus.OrderBy(p => p.proposalStatusName), "proposalStatusId", "proposalStatusName");
                    ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName");
                    return View("Create");
                }
                else
                {
                    proposal.proposalId = Guid.NewGuid();
                    db.Proposals.Add(proposal);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposal.proposalId);
                    TempData["SuccessMessage"] = "Success!! Proposal Added Successfully";
                    return RedirectToAction("Edit", "ProposalDetail", new { proposalId = proposal.proposalId });
                }
               
            }

            ViewBag.proposalStatusId = new SelectList(db.ProposalStatus, "proposalStatusId", "proposalStatusName", proposal.proposalStatusId);
            ViewBag.personId = new SelectList(db.People, "Id", "LastName", proposal.personId);
            return View(proposal);
        }

        //
        // GET: /ModProposal/Proposal/Edit/5

        public ActionResult Edit(Guid id)
        {
            Proposal proposal = db.Proposals.Find(id);
            if (proposal == null)
            {
                return HttpNotFound();
            }
             bool authorised = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(),id);
             if (authorised)
             {
                 ViewBag.proposalStatusId = new SelectList(db.ProposalStatus.OrderBy(p => p.proposalStatusName), "proposalStatusId", "proposalStatusName", proposal.proposalStatusId);
                 ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName", proposal.personId);
                 ViewBag.fincancialYearId = new SelectList(db.FinancialYears.OrderBy(f => f.financialYearName), "fincancialYearId", "financialYearName", proposal.fincancialYearId);
              
                 return View(proposal);
             }
             else
             {
                 TempData["UnAuthorised"] = "You are not Authorised to edit this project";
                 return View();
             }
        }

        //
        // POST: /ModProposal/Proposal/Edit/5

        [HttpPost]
      
        public ActionResult Edit(Proposal proposal)
        {
            if (ModelState.IsValid)
            {
                string exist = db.Proposals.Where(p => p.proposalShortTitle == proposal.proposalShortTitle && p.proposalId!=proposal.proposalId).Select(p => p.proposalShortTitle).FirstOrDefault();
                if (!String.IsNullOrEmpty(exist))
                {
                    TempData["FailMessage"] = "Failed!! Proposal with title [" + exist + "] exists";
                    ViewBag.proposalStatusId = new SelectList(db.ProposalStatus.OrderBy(p => p.proposalStatusName), "proposalStatusId", "proposalStatusName",proposal.proposalStatusId);
                    ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName",proposal.personId);
                    return View("Create");
                }
                else
                {
                    db.Entry(proposal).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposal.proposalId);
                    TempData["SuccessMessage"] = "Success!! Proposal Added Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            ViewBag.proposalStatusId = new SelectList(db.ProposalStatus, "proposalStatusId", "proposalStatusName", proposal.proposalStatusId);
            ViewBag.personId = new SelectList(db.People, "Id", "LastName", proposal.personId);
            return View(proposal);
        }

        //
        // GET: /ModProposal/Proposal/Delete/5

        public ActionResult Delete(Guid id )
        {
            Proposal proposal = db.Proposals.Find(id);
            if (proposal == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(),id);
            if (authorised)
            {
                return View(proposal);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete this proposal";
                return View();
            }
        }

        //
        // POST: /ModProposal/Proposal/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            Proposal proposal = db.Proposals.Find(id);
            db.Proposals.Remove(proposal);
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