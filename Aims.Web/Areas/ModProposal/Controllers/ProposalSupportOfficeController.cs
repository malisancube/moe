using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProposal.Models;
using Aims.Models;
using System.Reflection;

namespace Aims.Areas.ModProposal.Controllers
{ 
    public class ProposalSupportOfficeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProposal/ProposalSupportOffice/

        public ViewResult Index()
        {
            var proposalsupportoffices = db.ProposalSupportOffices.Include(p => p.Proposals).Include(p => p.AmrefOffices);
            return View(proposalsupportoffices.ToList());
        }

        //
        // GET: /ModProposal/ProposalSupportOffice/Details/5

        public ViewResult Details(Guid id)
        {
            ProposalSupportOffice proposalsupportoffice = db.ProposalSupportOffices.Find(id);
            return View(proposalsupportoffice);
        }

        //
        // GET: /ModProposal/ProposalSupportOffice/Create

        public ActionResult Create()
        {
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle");
            ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices, "Id", "amrefOfficeName");
            return View();
        } 

        //
        // POST: /ModProposal/ProposalSupportOffice/Create

        [HttpPost]
        public ActionResult Create(ProposalSupportOffice proposalsupportoffice, string officeName)
        {
            Guid proposalId = proposalsupportoffice.proposalId;
            
            string name1 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == true).Select(a => a.amrefOfficeName).FirstOrDefault();
            string name2 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();
            var emp = db.AmrefOffices.Find(proposalsupportoffice.amrefOfficeId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                proposalsupportoffice.amrefOfficeId = db.AmrefOffices.Where(a => a.amrefOfficeName == name1).Select(a => a.Id).FirstOrDefault();
                string office = db.ProposalSupportOffices.Where(p => p.amrefOfficeId == proposalsupportoffice.amrefOfficeId && p.proposalId == proposalsupportoffice.proposalId).Select(p => p.AmrefOffices.amrefOfficeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(office))
                {
                    TempData["FailMessage"] = "Failed!! proposal Implementing Office with name [" + office + "] Exists";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalId });
                }
                else
                {
                    proposalsupportoffice.proposalSupportOfficeId = Guid.NewGuid();

                    db.ProposalSupportOffices.Add(proposalsupportoffice);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsupportoffice.proposalSupportOfficeId);
                    TempData["SuccessMessage"] = "Success!!  proposal Implementing Office Added Successfully";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {

                TempData["WarningMessage"] = "Amref Office with name [" + name2 + "] is Unavailable";
                return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalsupportoffice.proposalId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! Amref Office [" + officeName + "] is not available in the database";
                return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalId });
            }
            if (emp != null)
            {

                string proposalOffice = db.ProposalSupportOffices.Where(pa => pa.amrefOfficeId == proposalsupportoffice.amrefOfficeId && pa.proposalId == proposalsupportoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string activeOffice = db.AmrefOffices.Where(a => a.Id == proposalsupportoffice.amrefOfficeId && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();

                if (!String.IsNullOrEmpty(proposalOffice))
                {
                    TempData["FailMessage"] = "Failed!! proposal Implementing Office with name [" + proposalOffice + "] Exists";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId =proposalId });
                }
                if (!String.IsNullOrEmpty(activeOffice))
                {
                    TempData["WarningMessage"] = "Amref Office with name [" + activeOffice + "] is Unavailable";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId =proposalId });
                }
                else
                {
                    proposalsupportoffice.proposalSupportOfficeId = Guid.NewGuid();

                    db.ProposalSupportOffices.Add(proposalsupportoffice);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsupportoffice.proposalSupportOfficeId);
                    TempData["SuccessMessage"] = "Success!!  proposal Implementing Office Added Successfully";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalId });
                }

            }


            return View(proposalsupportoffice);
        }

        //
        // GET: /Modproposal/proposalsupportoffice/Edit/5

        public ActionResult Edit(Guid id)
        {
            ProposalSupportOffice proposalsupportoffice = db.ProposalSupportOffices.Find(id);
            
            return View(proposalsupportoffice);
        }

        //
        // POST: /ModProposal/ProposalSupportOffice/Edit/5

        [HttpPost]
        public ActionResult Edit(ProposalSupportOffice proposalsupportoffice, string officeName)
        {
            string name1 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == true).Select(a => a.amrefOfficeName).FirstOrDefault();
            string name2 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();
            var emp = db.AmrefOffices.Find(proposalsupportoffice.amrefOfficeId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                proposalsupportoffice.amrefOfficeId = db.AmrefOffices.Where(a => a.amrefOfficeName == name1).Select(a => a.Id).FirstOrDefault();
                string proposalOffice = db.ProposalSupportOffices.Where(pa => pa.amrefOfficeId == proposalsupportoffice.amrefOfficeId && pa.proposalSupportOfficeId != proposalsupportoffice.proposalSupportOfficeId && pa.proposalId == proposalsupportoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string noChanges = db.ProposalSupportOffices.Where(pa => pa.amrefOfficeId == proposalsupportoffice.amrefOfficeId && pa.proposalSupportOfficeId == proposalsupportoffice.proposalSupportOfficeId && pa.proposalId == proposalsupportoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(proposalOffice))
                {
                    TempData["FailMessage"] = "Failed!! proposal Implementing Office with name [" + proposalOffice + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsupportoffice.proposalId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to proposal Implementing Office [" + noChanges + "]";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsupportoffice.proposalId });
                }
                else
                {
                    db.Entry(proposalsupportoffice).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsupportoffice.proposalSupportOfficeId);
                    TempData["SuccessMessage"] = "Success!!  proposal Implementing Office Updated Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsupportoffice.proposalId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {

                TempData["WarningMessage"] = "Amref Office with name [" + name2 + "] is Unavailable";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsupportoffice.proposalId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! Amref Office [" + officeName + "] is not available in the database";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsupportoffice.proposalId });
            }
            if (emp != null)
            {

                string proposalOffice = db.ProposalSupportOffices.Where(pa => pa.amrefOfficeId == proposalsupportoffice.amrefOfficeId && pa.proposalSupportOfficeId != proposalsupportoffice.proposalSupportOfficeId && pa.proposalId == proposalsupportoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string noChanges = db.ProposalSupportOffices.Where(pa => pa.amrefOfficeId == proposalsupportoffice.amrefOfficeId && pa.proposalSupportOfficeId == proposalsupportoffice.proposalSupportOfficeId && pa.proposalId == proposalsupportoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string activeOffice = db.AmrefOffices.Where(a => a.Id == proposalsupportoffice.amrefOfficeId && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();

                if (!String.IsNullOrEmpty(proposalOffice))
                {
                    TempData["FailMessage"] = "Failed!! proposal Implementing Office with name [" + proposalOffice + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsupportoffice.proposalId });
                }
                if (!String.IsNullOrEmpty(activeOffice))
                {
                    TempData["WarningMessage"] = "Amref Office with name [" + activeOffice + "] is Unavailable";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsupportoffice.proposalId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to proposal Implementing Office [" + noChanges + "]";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsupportoffice.proposalId });
                }
                else
                {

                    db.Entry(proposalsupportoffice).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsupportoffice.proposalSupportOfficeId);
                    TempData["SuccessMessage"] = "Success!!  proposal Implementing Office Updated Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsupportoffice.proposalId });
                }

            }
            return View(proposalsupportoffice);
        }

        //
        // GET: /ModProposal/ProposalSupportOffice/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProposalSupportOffice proposalsupportoffice = db.ProposalSupportOffices.Find(id);
            return View(proposalsupportoffice);
        }

        //
        // POST: /ModProposal/ProposalSupportOffice/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProposalSupportOffice proposalsupportoffice = db.ProposalSupportOffices.Find(id);
            db.ProposalSupportOffices.Remove(proposalsupportoffice);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsupportoffice.proposalSupportOfficeId);
            TempData["SuccessMessage"] = "Success!!  Proposal Support Office Deleted Successfully";
            return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalsupportoffice.proposalId }); 
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}