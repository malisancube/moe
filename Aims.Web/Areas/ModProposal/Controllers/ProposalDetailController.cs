using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Areas.ModProposal.ViewModel;
using Aims.Models;
using Aims.Areas.ModProposal.Models;
using Aims.ViewModel;
using System.Reflection;
using Rotativa;

namespace Aims.Areas.ModProposal.Controllers
{
    public class ProposalDetailController : Controller
    {
        //
        // GET: /ModProposal/ProposalDetail/
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        UserManager usermanager = new UserManager();
        public ActionResult Index(Guid proposalId)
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
            return View(pd);
        }

        public ActionResult pdfIndex(Guid proposalId)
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
            return new ViewAsPdf(pd);
        }

        [HttpPost]
        public PartialViewResult ProposalObjective(ProposalObjective proposalobjective)
        {
            ProposalDetail pd = new ProposalDetail();
            if (ModelState.IsValid)
            {
                pd.objectiveList = pd.getObjectivesById(proposalobjective.proposalId);
                string name = db.ProposalObjectives.Where(po => po.objective == proposalobjective.objective && po.proposalId == proposalobjective.proposalId).Select(po => po.objective).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Proposal Objective with name [" + name + "] Exists";
                    return PartialView("ProposalObjective");

                }
                else
                {
                    proposalobjective.proposalObjectiveId = Guid.NewGuid();
                    db.ProposalObjectives.Add(proposalobjective);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!!  Proposal Objective Added Successfully";
                    return PartialView("ProposalObjective", pd);

                }
            }
            
            pd.objectiveList = pd.getObjectivesById(proposalobjective.proposalId);
            return PartialView("ProposalObjective");
        }
        //
        // GET: /ModProposal/ProposalDetail/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModProposal/ProposalDetail/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /ModProposal/ProposalDetail/Create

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
        // GET: /ModProposal/ProposalDetail/Edit/5
 
        public ActionResult Edit(Guid proposalId)
        {
            bool authorised = usermanager.authorizeProposalModule(HttpContext.User.Identity.Name.ToString(),"Edit", proposalId);
             if (authorised==true)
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
                 ViewBag.proposalSubmissionTypeId = new SelectList(db.ProposalSubmissionTypes, "proposalSubmissionTypeId", "submissionTypeName");
                 return View(pd);
             }
             else
             {
                 TempData["UnAuthorised"] = "You are not Authorised to edit proposal detail information";
                 return View();
             }
        }
       
        public JsonResult GetProposalSubmissionTypes()
        {
            var submissionTypeList = db.ProposalSubmissionTypes.Where(ps => ps.submissionTypeStatus == true).ToList();
            var submissiondata = submissionTypeList.Select(s => new SelectListItem { Text = s.submissionTypeName, Value = s.proposalSubmissionTypeId.ToString() });
            return Json(submissiondata, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadStrategicDirections(string term)
        {
            var sdlist = (from sd in db.StrategicDirections where sd.strategicDirectionName.ToLower().Contains(term.ToLower()) || sd.StrategicDirectionNumber.Contains(term) && sd.strategicDirectionStatus == true select new { sdName = sd.strategicDirectionName, strategicDirectionId = sd.strategicDirectionId }).Distinct().ToList();
            return Json(sdlist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadHealthSystemBlocks(string term)
        {
            var hsblist = (from hsb in db.HealthSystemBlocks where hsb.healthSystemBlockName.ToLower().Contains(term.ToLower()) && hsb.healthSystemBlockStatus == true select new { hsbName = hsb.healthSystemBlockName, healthSystemBlockId = hsb.healthSystemBlockId });
            return Json(hsblist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadCountries(string term)
        {
            var countrylist = (from country in db.Countries where country.countryName.ToLower().Contains(term.ToLower()) && country.countryActive == true select new { countryName = country.countryName, countryId = country.countryId }).ToList();
            return Json(countrylist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadDonors(string term)
        {
            var donorlist = (from d in db.Donors where d.donorName.ToLower().Contains(term.ToLower()) || d.donorAbbrev.ToLower().Contains(term.ToLower()) && d.donorActive == true select new { donorName = d.donorName, donorId = d.donorId }).ToList();
            return Json(donorlist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadOffices(string term)
        {
            var officelist = (from office in db.AmrefOffices where office.amrefOfficeName.ToLower().Contains(term.ToLower()) && office.amrefOfficeStatus == true select new { officeNamme = office.amrefOfficeName, amrefOfficeId = office.amrefOfficeId }).ToList();
            return Json(officelist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadLocations(string term)
        {
            var loclist = (from loc in db.Locations where loc.locationName.ToLower().Contains(term.ToLower()) && loc.locationStatus == true select new { LocationName = loc.locationName, locationId = loc.locationId }).ToList();
            return Json(loclist, JsonRequestBehavior.AllowGet);
        }
        //
        // POST: /ModProposal/ProposalDetail/Edit/5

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
        // GET: /ModProposal/ProposalDetail/Delete/5
 
        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModProposal/ProposalDetail/Delete/5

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
