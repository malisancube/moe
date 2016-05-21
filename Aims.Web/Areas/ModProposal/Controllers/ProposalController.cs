using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProposal.Models;
using Aims.Models;
using Aims.ViewModel;
using System.Reflection;
using System.Text;
using Rotativa;

namespace Aims.Areas.ModProposal.Controllers
{
    using Web.Areas.ModProposal.Models;
    using ViewModel;
    using Web.Areas.ModProposal.ViewModels;
    using ModReport.ViewModels;
    using ModBusinessPlan.Models;
    using ModAmrefOffice.Models;
    using Web.Areas.ModAmrefOffice.Models;
    using System.IO;

    public class ProposalController : AimsController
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
            var proposals = db.Proposals.Include(p => p.ProposalStatuses).Include(p => p.People).OrderBy(p=>p.proposalShortTitle);
            return View(proposals.ToList());
        }

        public ActionResult proposalPipeline() 
        {
            List<Proposal> Proposals = new List<Proposal>();
                Proposals=db.Proposals.Where(p=>p.receivedBy==(Guid.Empty)).ToList();

            return View(Proposals);
        }

        public ActionResult SignedOffproposals()
        {
            List<Proposal> proposals = new List<Proposal>();
            ReportUtils ru = new ReportUtils();
            FinancialYear fy = new FinancialYear();
            fy = ru.getCurrentFinancialYear();

            proposals = db.Proposals.Where(p => p.closed == false&& p.received==true).ToList();
            ViewBag.proposalStatus = db.ProposalStatus.ToList();

            return View(proposals);
        }

        [HttpPost]
        public ActionResult SignedOffproposals(Guid proposalId, Guid proposalStatusId, string closed)
        {
            Proposal proposal = new Proposal();
            proposal = db.Proposals.Find(proposalId);
            proposal.proposalStatusId = proposalStatusId;
            if (closed != null)
            {
                proposal.closed = true;
            }

            db.Entry(proposal).State = EntityState.Modified;
            db.SaveChanges();

            return RedirectToAction("SignedOffProposals","Proposal");
        }

        public ActionResult SuccessfulProposals()
        {
            List<Proposal> proposals = new List<Proposal>();

            proposals = db.Proposals.Where(p => p.ProposalStatuses.proposalStatusName == "SUCCESSFUL").ToList();

            return View(proposals);
        }

        public ActionResult DeclinedProposals()
        {
            List<Proposal> proposals = new List<Proposal>();

            proposals = db.Proposals.Where(p => p.ProposalStatuses.proposalStatusName == "DECLINED").ToList();

            return View(proposals);
        }

        public ActionResult ReceiveProposal(Guid proposalId)
        {
            Proposal proposal = new Proposal();
            proposal = db.Proposals.Find(proposalId);

            proposal.received = true;
            proposal.dateReceived = DateTime.Today;
            proposal.receivedBy = new Guid("17100CB6-B98A-4E2D-996F-ABEF4870F0B2");
            db.Entry(proposal).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("AssignReviewer","Proposal", new {proposalId=proposalId });
    }
        public ActionResult AssignReviewer(Guid proposalId)
        {
            Proposal proposal = new Proposal();
            ProposalReviewer apr = new ProposalReviewer();
            proposal = db.Proposals.Find(proposalId);
            ViewBag.proposalId = db.Proposals.Find(proposalId);
            ViewBag.proposal = proposal;
            ViewBag.ProposalReviews = db.ProposalReviewerComments.Where(r => r.ProposalReviewers.proposalId == proposalId).ToList();

            apr.proposalId = proposalId;
            
           return View(apr);
        }

        [HttpPost]
        public ActionResult AssignReviewer(ProposalReviewer apr, String reviewerId, String readerId)
        {
            apr.dateAssigned = DateTime.Today;
            apr.readerId = db.People.Where(p => p.FullName == readerId).FirstOrDefault().Id;
            apr.Id = Guid.NewGuid();
            apr.reviewerId = db.People.Where(p => p.FullName == reviewerId).FirstOrDefault().Id;
            
                db.ProposalReviewers.Add(apr);
                db.SaveChanges();
                return RedirectToAction("CreateAssistantReviewer", "Proposal",new {proposalId=apr.proposalId });

        }

        public ActionResult EditAssignReviewer(Guid proposalReviewerId)
        {
            ProposalReviewer pr = db.ProposalReviewers.Find(proposalReviewerId);

            return View(pr);
        }

        [HttpPost]
        public ActionResult EditAssignReviewer(ProposalReviewer proposalReviewer, String reviewerId, String readerId)
        {
            proposalReviewer.dateAssigned = DateTime.Today;
            proposalReviewer.readerId = db.People.Where(p => p.FullName == readerId).FirstOrDefault().Id;

            if (ModelState.IsValid)
            {

                db.Entry(proposalReviewer).State = EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("AssignedReviewersList", "Proposal", new { proposalId = proposalReviewer.proposalId });
            }

            return View();

        }

        public ActionResult AssignedReviewersList(Guid proposalId)
        {
            List<ProposalAssistantReviewer> proposals = new List<ProposalAssistantReviewer>();
            proposals = db.ProposalAssistantReviewers.Where(ar => ar.proposalId == proposalId).ToList();
            ViewBag.proposalId = proposalId;
            return View(proposals);
        }

        public ActionResult CreateAssistantReviewer(Guid proposalId)
        {
            ProposalDetail pd = new ProposalDetail();
            Proposal proposal = db.Proposals.Find(proposalId);

            pd.proposal = pd.getProposal(proposalId);
            pd.donorList = pd.getDonorsById(proposalId);
            pd.implementingOfficeList = pd.getImplementingOfficesById(proposalId);
            pd.locationList = pd.getLocationsById(proposalId);
            pd.objectiveList = pd.getObjectivesById(proposalId);
            pd.strategicDirectionList = pd.getStrategicDirectionById(proposalId);
            pd.submissionList = pd.getSubmissionsById(proposalId);
            pd.submittingOfficeList = pd.getSubmittingOfficesById(proposalId);
            pd.supportOfficeList = pd.getSupportOfficeById(proposalId);
            pd.proposalFeedbacks = pd.getFeedbacksById(proposalId);
            pd.proposalCorecepients = pd.getProposalCorecepients(proposalId);
            pd.proposalReviewers = pd.getProposalReviewers(proposalId);
            pd.proposalAssistantReviewers = pd.getProposalAssistantReviewer(proposalId);

            ViewBag.proposalSubmissionTypeId = new SelectList(db.ProposalSubmissionTypes, "proposalSubmissionTypeId", "submissionTypeName");

            return View(pd);
        }

        [HttpPost]
        public ActionResult CreateAssistantReviewer(ProposalAssistantReviewer proposalAssistantReviewer, String reviewerId)
        {
            Person person = new Person();

            person = db.People.Where(p => p.FullName == reviewerId).FirstOrDefault();
            proposalAssistantReviewer.Id = Guid.NewGuid();
            proposalAssistantReviewer.personId = person.Id;
            proposalAssistantReviewer.active = true;

            db.ProposalAssistantReviewers.Add(proposalAssistantReviewer);
            db.SaveChanges();

            return RedirectToAction("CreateAssistantReviewer", "Proposal",new {proposalId=proposalAssistantReviewer.proposalId });
        }

        public ActionResult ProposalReviewerCommentList(Guid proposalId, Guid personId)
        {
            ReviewerViewModel rvm = new ReviewerViewModel();

            rvm = rvm.getReviewerDetail(proposalId, personId);

            return View(rvm);
        }

        public ActionResult SubmitReviewComment(Guid proposalId)
        {
            ProposalDetail pd = new ProposalDetail();
            Proposal proposal = db.Proposals.Find(proposalId);

            pd.proposal = pd.getProposal(proposalId);
            pd.donorList = pd.getDonorsById(proposalId);
            pd.implementingOfficeList = pd.getImplementingOfficesById(proposalId);
            pd.locationList = pd.getLocationsById(proposalId);
            pd.objectiveList = pd.getObjectivesById(proposalId);
            pd.strategicDirectionList = pd.getStrategicDirectionById(proposalId);
            pd.submissionList = pd.getSubmissionsById(proposalId);
            pd.submittingOfficeList = pd.getSubmittingOfficesById(proposalId);
            pd.supportOfficeList = pd.getSupportOfficeById(proposalId);
            pd.proposalFeedbacks = pd.getFeedbacksById(proposalId);
            pd.proposalCorecepients = pd.getProposalCorecepients(proposalId);

            ViewBag.proposalSubmissionTypeId = new SelectList(db.ProposalSubmissionTypes, "proposalSubmissionTypeId", "submissionTypeName");



            return View(pd);
        }

        [HttpPost]
        public ActionResult UploadSubmittedReview(ProposalSubmission proposalsubmission, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                proposalsubmission.proposalSubmissionId = Guid.NewGuid();
                proposalsubmission.reviewerSubmission = true;
                // Verify that the user selected a file
                if (file != null && file.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(file.FileName);
                    proposalsubmission.docfilename = fileName;
                    var path = Path.Combine(Server.MapPath("~/App_Data/uploads/proposals/"), proposalsubmission.proposalSubmissionId.ToString() + "-" + fileName);
                    file.SaveAs(path);

                }
                db.ProposalSubmissions.Add(proposalsubmission);
                db.SaveChanges();

                al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsubmission.proposalSubmissionId);
                return RedirectToAction("AssignedProposals", "Proposal");
            }

            ViewBag.proposalSubmissionTypeId = new SelectList(db.ProposalSubmissionTypes, "proposalSubmissionTypeId", "submissionTypeName", proposalsubmission.proposalSubmissionTypeId);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalsubmission.proposalId);
            return View(proposalsubmission);
        }

        public ActionResult NewProposals()
        {
            List<Proposal> proposals = new List<Proposal>();

            proposals = db.Proposals.Where(p => p.received == false && p.dateReceived == null && p.receivedBy == null).ToList();

            return View(proposals);
        }

        public ActionResult ReviewProposals(Guid personId)
        {
            List<ProposalReviewer> pr = new List<ProposalReviewer>();
            pr = db.ProposalReviewers.Where(p => p.reviewerId == personId && p.Proposals.received == false).ToList();
            return View();
        }


        public ActionResult AddProposalReviewerComment(Guid proposalReviewerId)
        {
            ProposalReviewer pr = new ProposalReviewer();
            pr = db.ProposalReviewers.Find(proposalReviewerId);
            ProposalReviewerComment prc = new ProposalReviewerComment();
            prc.personId = pr.reviewerId;
            prc.ProposalReviewers = pr;
            prc.proposalReviewerId = pr.Id;

            return View(prc);
        }

        [HttpPost]
        public ActionResult AddProposalReviewerComment(ProposalReviewerComment proposalreviewerComment)
        {
            if (ModelState.IsValid)
            {
                proposalreviewerComment.Id = Guid.NewGuid();
                db.ProposalReviewerComments.Add(proposalreviewerComment);
                db.SaveChanges();
                return RedirectToAction("ProposalReviewList", "Proposal", new { personId = proposalreviewerComment.personId });
            }
            return View();
        }
        public ActionResult SubmitToDonor(Guid proposalReviewerCommentId)
        {
            ProposalReviewerComment prc = new ProposalReviewerComment();
            prc = db.ProposalReviewerComments.Find(proposalReviewerCommentId);
            prc.submittedToDonor = true;
            prc.dateSubmittedToDonor = DateTime.Today;
            db.Entry(prc).State = EntityState.Modified;
            db.SaveChanges();
            return View();

        }
        


        public ActionResult ProposalDetail(Guid proposalId)
        {
            ProposalDetail pd = new ProposalDetail();
            Proposal proposal = db.Proposals.Find(proposalId);

            pd.proposal = pd.getProposal(proposalId);
            pd.donorList = pd.getDonorsById(proposalId);
            pd.implementingOfficeList = pd.getImplementingOfficesById(proposalId);
            pd.locationList = pd.getLocationsById(proposalId);
            pd.objectiveList = pd.getObjectivesById(proposalId);
            pd.strategicDirectionList = pd.getStrategicDirectionById(proposalId);
            pd.submissionList = pd.getSubmissionsById(proposalId);
            pd.submittingOfficeList = pd.getSubmittingOfficesById(proposalId);
            pd.supportOfficeList = pd.getSupportOfficeById(proposalId);
            pd.proposalFeedbacks = pd.getFeedbacksById(proposalId);
            pd.proposalCorecepients = pd.getProposalCorecepients(proposalId);

            ViewBag.proposalSubmissionTypeId = new SelectList(db.ProposalSubmissionTypes, "proposalSubmissionTypeId", "submissionTypeName");


            return View(pd);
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

        public JsonResult LoadPerson(string term)
        {
            var personlist = (from p in db.People where p.FullName.ToLower().Contains(term.ToLower()) || p.FirstMidName.ToLower().Contains(term.ToLower()) || p.LastName.ToLower().Contains(term.ToLower()) select new { FullName = p.FullName, Id = p.Id }).ToList();
            return Json(personlist, JsonRequestBehavior.AllowGet);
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
            
                ViewBag.proposalStatusId = new SelectList(db.ProposalStatus.OrderBy(p => p.proposalStatusName), "proposalStatusId", "proposalStatusName");
                ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName");
                ViewBag.fincancialYearId = new SelectList(db.FinancialYears.OrderBy(f => f.financialYearName), "Id", "financialYearName");
            return View();
        }


        [HttpPost]

        public ActionResult NewProposal(Proposal proposal)
        {
            
                proposal.Id = Guid.NewGuid();
                db.Proposals.Add(proposal);
                db.SaveChanges();
                return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposal.Id });
            
        }


        public ActionResult AssignedProposals()
        {
            List<Proposal> proposals = new List<Proposal>();
            proposals = db.Proposals.Where(p => p.received==true&&p.closed==false).ToList();
            ProposalDetail pd = new ViewModel.ProposalDetail();

            
            return View(proposals);
        }

        public ActionResult EditProposalDetail(Guid proposalId)
        {

            ProposalDetail pd = new ProposalDetail();
            Proposal proposal = db.Proposals.Find(proposalId);

            pd.proposal = pd.getProposal(proposalId);
            pd.donorList = pd.getDonorsById(proposalId);
            pd.implementingOfficeList = pd.getImplementingOfficesById(proposalId);
            pd.locationList = pd.getLocationsById(proposalId);
            pd.objectiveList = pd.getObjectivesById(proposalId);
            pd.strategicDirectionList = pd.getStrategicDirectionById(proposalId);
            pd.submissionList = pd.getSubmissionsById(proposalId);
            pd.submittingOfficeList = pd.getSubmittingOfficesById(proposalId);
            pd.supportOfficeList = pd.getSupportOfficeById(proposalId);
            pd.proposalFeedbacks = pd.getFeedbacksById(proposalId);
            pd.proposalCorecepients = pd.getProposalCorecepients(proposalId);

            ViewBag.proposalSubmissionTypeId = new SelectList(db.ProposalSubmissionTypes, "proposalSubmissionTypeId", "submissionTypeName");


            return View(pd);
        }


        [HttpPost]
        public ActionResult CreateSubmittingOffice(ProposalSubmittingOffice proposalsubmittingoffice, Guid proposalId, string officeName)
        {
            
            string name1 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == true).Select(a => a.amrefOfficeName).FirstOrDefault();
            string name2 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();
            var emp = db.AmrefOffices.Find(proposalsubmittingoffice.amrefOfficeId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                proposalsubmittingoffice.amrefOfficeId = db.AmrefOffices.Where(a => a.amrefOfficeName == name1).Select(a => a.Id).FirstOrDefault();
                string office = db.ProposalSubmittingOffices.Where(p => p.amrefOfficeId == proposalsubmittingoffice.amrefOfficeId && p.proposalId == proposalsubmittingoffice.proposalId).Select(p => p.AmrefOffices.amrefOfficeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(office))
                {
                    TempData["FailMessage"] = "Failed!! proposal Implementing Office with name [" + office + "] Exists";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalsubmittingoffice.proposalId });
                }
                else
                {
                    proposalsubmittingoffice.proposalSubmittingOfficeId = Guid.NewGuid();

                    db.ProposalSubmittingOffices.Add(proposalsubmittingoffice);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsubmittingoffice.proposalSubmittingOfficeId);
                    TempData["SuccessMessage"] = "Success!!  proposal Implementing Office Added Successfully";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalsubmittingoffice.proposalId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {

                TempData["WarningMessage"] = "Amref Office with name [" + name2 + "] is Unavailable";
                return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalsubmittingoffice.proposalId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! Amref Office [" + officeName + "] is not available in the database";
                return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalsubmittingoffice.proposalId });
            }
            if (emp != null)
            {

                string proposalOffice = db.ProposalSubmittingOffices.Where(pa => pa.amrefOfficeId == proposalsubmittingoffice.amrefOfficeId && pa.proposalId == proposalsubmittingoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string activeOffice = db.AmrefOffices.Where(a => a.Id == proposalsubmittingoffice.amrefOfficeId && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();

                if (!String.IsNullOrEmpty(proposalOffice))
                {
                    TempData["FailMessage"] = "Failed!! proposal Implementing Office with name [" + proposalOffice + "] Exists";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalsubmittingoffice.proposalId });
                }
                if (!String.IsNullOrEmpty(activeOffice))
                {
                    TempData["WarningMessage"] = "Amref Office with name [" + activeOffice + "] is Unavailable";
                    return RedirectToAction("EdtiProposalDetail", "Proposal", new { proposalId = proposalsubmittingoffice.proposalId });
                }
                else
                {
                    proposalsubmittingoffice.proposalSubmittingOfficeId = Guid.NewGuid();

                    db.ProposalSubmittingOffices.Add(proposalsubmittingoffice);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsubmittingoffice.proposalSubmittingOfficeId);
                    TempData["SuccessMessage"] = "Success!!  proposal Implementing Office Added Successfully";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalsubmittingoffice.proposalId });
                }

            }
            return View(proposalsubmittingoffice);
        }

        public ActionResult Deleteproposalsubmittingoffice(Guid id, Guid proposalId)
        {
            ProposalSubmittingOffice proposalSubmittingOffice = new ProposalSubmittingOffice();
            proposalSubmittingOffice = db.ProposalSubmittingOffices.Find(id);
            
            db.ProposalSubmittingOffices.Remove(proposalSubmittingOffice);
            db.SaveChanges();

            return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalId });
        }

        [HttpPost]
        public ActionResult AddProposalCorecepient(ProposalCorecepient proposalCorecepient)
        {
            if (ModelState.IsValid)
            {
                proposalCorecepient.proposalCorecepientId = Guid.NewGuid();
                db.ProposalCorecepients.Add(proposalCorecepient);
                db.SaveChanges();
            }
            return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalCorecepient.proposalId });
        }


        [HttpPost]
        public ActionResult EditProposalCorecepient(ProposalCorecepient proposalCorecepient)
        {
         if(ModelState.IsValid)
             {
                    db.Entry(proposalCorecepient).State = EntityState.Modified;
                    db.SaveChanges();
                return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalCorecepient.proposalId });
            }
            return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalCorecepient.proposalId });
        }


        public ActionResult CreateProgramProposal(Guid officeProgramId)
        {
            AmrefOffice office = new AmrefOffice();

            office = db.OfficePrograms.Find(officeProgramId).AmrefOffices;
            ViewBag.officeId = office.Id;
            ViewBag.proposalStatusId = new SelectList(db.ProposalStatus.OrderBy(p => p.proposalStatusName), "proposalStatusId", "proposalStatusName");
            ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName");
            ViewBag.fincancialYearId = db.FinancialYears.ToList();
            ViewBag.officeProgram = db.OfficePrograms.Find(officeProgramId);
            
            return View();
        }

        [HttpPost]
        public ActionResult CreateProgramProposal(Proposal proposal, Guid officeProgramId)
        {
            proposal.Id = Guid.NewGuid();
            
            ProgramProposal programProposal = new ProgramProposal();
            OfficeProgram op = new OfficeProgram();
            ProposalImplementingOffice pio = new ProposalImplementingOffice();
            op = db.OfficePrograms.Find(officeProgramId);
            ViewBag.officeId = op.amrefOfficeId;


            ReportUtils ru = new ReportUtils();
            ViewBag.fincancialYearId = ru.getCurrentFinancialYear();
            db.Proposals.Add(proposal);
            db.SaveChanges();

            programProposal.Id = Guid.NewGuid();
            programProposal.proposalId = proposal.Id;
            programProposal.officeProgramId = officeProgramId;
            db.ProgramProposals.Add(programProposal);
            db.SaveChanges();

            pio.amrefOfficeId = op.amrefOfficeId;
            pio.proposalId = proposal.Id;
            pio.proposalImplementingOfficeId = Guid.NewGuid();
            db.ProposalImplementingOffices.Add(pio);
            db.SaveChanges();


            return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposal.Id, officeProgramId = officeProgramId });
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
            var proposals = db.Proposals.Include(p => p.ProposalStatuses).Include(p => p.People).OrderBy(p => p.proposalShortTitle);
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
            var proposals = db.Proposals.Include(p => p.ProposalStatuses).Include(p => p.People).OrderBy(p => p.proposalShortTitle);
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
                ViewBag.proposalStatusId = new SelectList(db.ProposalStatus.OrderBy(p=>p.proposalStatusName), "proposalStatusId", "proposalStatusName");
                ViewBag.personId = new SelectList(db.People.OrderBy(p=>p.emailAddress), "Id", "FullName");
                ViewBag.fincancialYearId = new SelectList(db.FinancialYears.OrderBy(f => f.financialYearName), "Id", "financialYearName");
                return View();
           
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
                    proposal.Id = Guid.NewGuid();
                    db.Proposals.Add(proposal);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposal.Id);
                    TempData["SuccessMessage"] = "Success!! Proposal Added Successfully";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposal.Id });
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
                 ViewBag.proposalStatusId = new SelectList(db.ProposalStatus.OrderBy(p => p.proposalStatusName), "proposalStatusId", "proposalStatusName", proposal.proposalStatusId);
                 ViewBag.personId = new SelectList(db.People.OrderBy(p => p.emailAddress), "Id", "FullName", proposal.personId);
                 ViewBag.fincancialYearId = new SelectList(db.FinancialYears.OrderBy(f => f.financialYearName), "Id", "financialYearName", proposal.fincancialYearId);
              
                 return View(proposal);
             
        }

        //
        // POST: /ModProposal/Proposal/Edit/5

        [HttpPost]
      
        public ActionResult Edit(Proposal proposal)
        {
            if (ModelState.IsValid)
            {
                string exist = db.Proposals.Where(p => p.proposalShortTitle == proposal.proposalShortTitle && p.Id != proposal.Id).Select(p => p.proposalShortTitle).FirstOrDefault();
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
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposal.Id);
                    TempData["SuccessMessage"] = "Success!! Proposal Added Successfully";
                    return RedirectToAction("EditProposalDetail","Proposal",new {proposalId=proposal.Id });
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

            db.Proposals.Remove(proposal);
            db.SaveChanges();

            return RedirectToAction("Dashboard","Proposal");
           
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