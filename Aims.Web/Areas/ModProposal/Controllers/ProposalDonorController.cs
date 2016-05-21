using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProposal.Models;
using Aims.Models;
using Aims.Areas.ModDonor.Models;
using System.Reflection;


namespace Aims.Areas.ModProposal.Controllers
{ 
    public class ProposalDonorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProposal/ProposalDonor/

        public ViewResult Index()
        {
            
        

         var  proposaldonors= db.ProposalDonors.Include(p => p.Proposals).Include(p => p.Donors).ToList();


         return View(proposaldonors);
        }

        //
        // GET: /ModProposal/ProposalDonor/Details/5

        public ViewResult Details(Guid id)
        {
            ProposalDonor proposaldonor = db.ProposalDonors.Find(id);
            return View(proposaldonor);
        }
        public JsonResult GetDonors()
        {
            var donorlist = db.Donors.ToList();
            var donordata = donorlist.Select(dd => new SelectListItem { Text = dd.donorName.ToString(), Value = dd.donorId.ToString() });
            return Json(donordata, JsonRequestBehavior.AllowGet);
        }
        //
        // GET: /ModProposal/ProposalDonor/Create

        public ActionResult Create()
        {
           
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle");
            ViewBag.donorId = new SelectList(db.Donors, "donorId", "donorName");
            return View();
        } 

        //
        // POST: /ModProposal/ProposalDonor/Create

        [HttpPost]
        public ActionResult Create(ProposalDonor proposaldonor, string donorName)
        {
            string name1 = db.Donors.Where(d => d.donorName == donorName && d.donorActive == true).Select(d => d.donorName).FirstOrDefault();
            string name2 = db.Donors.Where(d => d.donorName == donorName && d.donorActive == false).Select(d => d.donorName).FirstOrDefault();
            var emp = db.Donors.Find(proposaldonor.donorId);
            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                proposaldonor.donorId = db.Donors.Where(d => d.donorName == name1).Select(d => d.donorId).FirstOrDefault();
                string pd = db.ProposalDonors.Where(d => d.donorId == proposaldonor.donorId && d.proposalId == proposaldonor.proposalId).Select(d => d.Donors.donorName).FirstOrDefault();
                if (!String.IsNullOrEmpty(pd))
                {
                    TempData["FailMessage"] = "Failed!! proposal Donor with name [" + pd + "] Exists";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposaldonor.proposalId });
                }
                else
                {
                    proposaldonor.proposalDonorId = Guid.NewGuid();

                    db.ProposalDonors.Add(proposaldonor);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposaldonor.proposalDonorId);
                    TempData["SuccessMessage"] = "Success!!  proposal Donor Added Successfully";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposaldonor.proposalId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["WarningMessage"] = "Failed!! The donor is inactive";
                return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposaldonor.proposalId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! The donor entered is not existing in the database";
                return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposaldonor.proposalId });
            }
            if (emp != null)
            {
                //string donorName = db.Donors.Where(d => d.donorName == proposaldonor.DonorName).Select(d => d.donorName).FirstOrDefault();
                string proposalDonorName = db.ProposalDonors.Where(pd => pd.proposalId == proposaldonor.proposalId).Select(pd => pd.Donors.donorName).FirstOrDefault();
                string activeDonor = db.Donors.Where(d => d.donorId == proposaldonor.donorId && d.donorActive == false).Select(d => d.donorName).FirstOrDefault();

                if (!String.IsNullOrEmpty(proposalDonorName))
                {
                    TempData["FailMessage"] = "Failed!! proposal Donor with name [" + proposalDonorName + "] Exists";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposaldonor.proposalId });
                }
                if (!String.IsNullOrEmpty(activeDonor))
                {
                    TempData["WarningMessage"] = "Donor with name [" + activeDonor + "] is unavailable";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposaldonor.proposalId });
                }
                else
                {
                    proposaldonor.proposalDonorId = Guid.NewGuid();

                    db.ProposalDonors.Add(proposaldonor);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposaldonor.proposalDonorId);
                    TempData["SuccessMessage"] = "Success!!  proposal Donor Added Successfully";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposaldonor.proposalId });
                }

            }
            return View(proposaldonor);
        }
        
        //
        // GET: /ModProposal/ProposalDonor/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProposalDonor proposaldonor = db.ProposalDonors.Find(id);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposaldonor.proposalId);
            ViewBag.donorId = new SelectList(db.Donors, "donorId", "donorName", proposaldonor.donorId);
            return View(proposaldonor);
        }

        //
        // POST: /ModProposal/ProposalDonor/Edit/5

        [HttpPost]
        public ActionResult Edit(ProposalDonor proposaldonor, string donorName)
        {
            string name1 = db.Donors.Where(d => d.donorName == donorName && d.donorActive == true).Select(d => d.donorName).FirstOrDefault();
            string name2 = db.Donors.Where(d => d.donorName == donorName && d.donorActive == false).Select(d => d.donorName).FirstOrDefault();
            var emp = db.Donors.Find(proposaldonor.donorId);
            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                proposaldonor.donorId = db.Donors.Where(d => d.donorName == name1).Select(d => d.donorId).FirstOrDefault();
                string pd = db.ProposalDonors.Where(d => d.donorId == proposaldonor.donorId && d.proposalId == proposaldonor.proposalId).Select(d => d.Donors.donorName).FirstOrDefault();
                if (!String.IsNullOrEmpty(pd))
                {
                    TempData["FailMessage"] = "Failed!! proposal Donor with name [" + pd + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposaldonor.proposalId });
                }
                else
                {
                    proposaldonor.proposalDonorId = Guid.NewGuid();

                    db.ProposalDonors.Add(proposaldonor);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposaldonor.proposalDonorId);
                    TempData["SuccessMessage"] = "Success!!  proposal Donor Added Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposaldonor.proposalId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["WarningMessage"] = "Failed!! The donor is inactive";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposaldonor.proposalId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! The donor entered is not existing in the database";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposaldonor.proposalId });
            }
            if (emp != null)
            {
                //string donorName = db.Donors.Where(d => d.donorName == proposaldonor.DonorName).Select(d => d.donorName).FirstOrDefault();
                string proposalDonorName = db.ProposalDonors.Where(pd => pd.proposalId == proposaldonor.proposalId).Select(pd => pd.Donors.donorName).FirstOrDefault();
                string activeDonor = db.Donors.Where(d => d.donorId == proposaldonor.donorId && d.donorActive == false).Select(d => d.donorName).FirstOrDefault();

                if (!String.IsNullOrEmpty(proposalDonorName))
                {
                    TempData["FailMessage"] = "Failed!! proposal Donor with name [" + proposalDonorName + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposaldonor.proposalId });
                }
                if (!String.IsNullOrEmpty(activeDonor))
                {
                    TempData["WarningMessage"] = "Donor with name [" + activeDonor + "] is unavailable";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposaldonor.proposalId });
                }
                else
                {
                    proposaldonor.proposalDonorId = Guid.NewGuid();

                    db.ProposalDonors.Add(proposaldonor);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposaldonor.proposalDonorId);
                    TempData["SuccessMessage"] = "Success!!  proposal Donor Added Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposaldonor.proposalId });
                }

            }
            return View(proposaldonor);
        }

        //
        // GET: /ModProposal/ProposalDonor/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProposalDonor proposaldonor = db.ProposalDonors.Find(id);
            return View(proposaldonor);
        }

        //
        // POST: /ModProposal/ProposalDonor/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProposalDonor proposaldonor = db.ProposalDonors.Find(id);
            db.ProposalDonors.Remove(proposaldonor);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposaldonor.proposalDonorId);
            TempData["SuccessMessage"] = "Success!!  Proposal Donor Deleted Successfully";
            return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId=proposaldonor.proposalId});
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}