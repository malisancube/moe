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
    public class ProposalImplementingOfficeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProposal/ProposalImplementingOffice/

        public ViewResult Index()
        {
            var proposalimplementingoffices = db.ProposalImplementingOffices.Include(p=>p.Proposal).Include(p=>p.AmrefOffices);

         
            
            
            
            return View(proposalimplementingoffices.ToList());
        }

        //
        // GET: /ModProposal/ProposalImplementingOffice/Details/5

        public ViewResult Details(Guid id)
        {
            ProposalImplementingOffice proposalimplementingoffice = db.ProposalImplementingOffices.Find(id);
            return View(proposalimplementingoffice);
        }

        //
        // GET: /ModProposal/ProposalImplementingOffice/Create

        public ActionResult Create()
        {

           
 
            ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices, "Id", "amrefOfficeName");
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle");
            return View();
        } 

        //
        // POST: /ModProposal/ProposalImplementingOffice/Create

        [HttpPost]
        public ActionResult Create(ProposalImplementingOffice proposalimplementingoffice, string officeName)
        {
            string name1 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == true).Select(a => a.amrefOfficeName).FirstOrDefault();
            string name2 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();
            var emp = db.AmrefOffices.Find(proposalimplementingoffice.amrefOfficeId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                proposalimplementingoffice.amrefOfficeId = db.AmrefOffices.Where(a => a.amrefOfficeName == name1).Select(a => a.Id).FirstOrDefault();
                string office = db.ProposalImplementingOffices.Where(p => p.amrefOfficeId == proposalimplementingoffice.amrefOfficeId && p.proposalId == proposalimplementingoffice.proposalId).Select(p => p.AmrefOffices.amrefOfficeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(office))
                {
                    TempData["FailMessage"] = "Failed!! proposal Implementing Office with name [" + office + "] Exists";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalimplementingoffice.proposalId });
                }
                else
                {
                    proposalimplementingoffice.proposalImplementingOfficeId = Guid.NewGuid();

                    db.ProposalImplementingOffices.Add(proposalimplementingoffice);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalimplementingoffice.proposalImplementingOfficeId);
                    TempData["SuccessMessage"] = "Success!!  proposal Implementing Office Added Successfully";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalimplementingoffice.proposalId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {

                TempData["WarningMessage"] = "Amref Office with name [" + name2 + "] is Unavailable";
                return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalimplementingoffice.proposalId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! Amref Office [" + officeName + "] is not available in the database";
                return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalimplementingoffice.proposalId });
            }
            if (emp != null)
            {

                string proposalOffice = db.ProposalImplementingOffices.Where(pa => pa.amrefOfficeId == proposalimplementingoffice.amrefOfficeId && pa.proposalId == proposalimplementingoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string activeOffice = db.AmrefOffices.Where(a => a.Id == proposalimplementingoffice.amrefOfficeId && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();

                if (!String.IsNullOrEmpty(proposalOffice))
                {
                    TempData["FailMessage"] = "Failed!! proposal Implementing Office with name [" + proposalOffice + "] Exists";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalimplementingoffice.proposalId });
                }
                if (!String.IsNullOrEmpty(activeOffice))
                {
                    TempData["WarningMessage"] = "Amref Office with name [" + activeOffice + "] is Unavailable";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalimplementingoffice.proposalId });
                }
                else
                {
                    proposalimplementingoffice.proposalImplementingOfficeId = Guid.NewGuid();

                    db.ProposalImplementingOffices.Add(proposalimplementingoffice);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalimplementingoffice.proposalImplementingOfficeId);
                    TempData["SuccessMessage"] = "Success!!  proposal Implementing Office Added Successfully";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalimplementingoffice.proposalId });
                }

            }
            return View(proposalimplementingoffice);
        }
        
        //
        // GET: /ModProposal/ProposalImplementingOffice/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProposalImplementingOffice proposalimplementingoffice = db.ProposalImplementingOffices.Find(id);
            ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices, "Id", "amrefOfficeName", proposalimplementingoffice.amrefOfficeId);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalimplementingoffice.proposalId);
            
            return View(proposalimplementingoffice);
        }

        //
        // POST: /ModProposal/ProposalImplementingOffice/Edit/5

        [HttpPost]
        public ActionResult Edit(ProposalImplementingOffice proposalimplementingoffice, string officeName)
        {
            string name1 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == true).Select(a => a.amrefOfficeName).FirstOrDefault();
            string name2 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();
            var emp = db.AmrefOffices.Find(proposalimplementingoffice.amrefOfficeId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                proposalimplementingoffice.amrefOfficeId = db.AmrefOffices.Where(a => a.amrefOfficeName == name1).Select(a => a.Id).FirstOrDefault();
                string proposalOffice = db.ProposalImplementingOffices.Where(pa => pa.amrefOfficeId == proposalimplementingoffice.amrefOfficeId && pa.proposalImplementingOfficeId != proposalimplementingoffice.proposalImplementingOfficeId && pa.proposalId == proposalimplementingoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string noChanges = db.ProposalImplementingOffices.Where(pa => pa.amrefOfficeId == proposalimplementingoffice.amrefOfficeId && pa.proposalImplementingOfficeId == proposalimplementingoffice.proposalImplementingOfficeId && pa.proposalId == proposalimplementingoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(proposalOffice))
                {
                    TempData["FailMessage"] = "Failed!! proposal Implementing Office with name [" + proposalOffice + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalimplementingoffice.proposalId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to proposal Implementing Office [" + noChanges + "]";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalimplementingoffice.proposalId });
                }
                else
                {
                    db.Entry(proposalimplementingoffice).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalimplementingoffice.proposalImplementingOfficeId);
                    TempData["SuccessMessage"] = "Success!!  proposal Implementing Office Updated Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalimplementingoffice.proposalId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {

                TempData["WarningMessage"] = "Amref Office with name [" + name2 + "] is Unavailable";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalimplementingoffice.proposalId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! Amref Office [" + officeName + "] is not available in the database";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalimplementingoffice.proposalId });
            }
            if (emp != null)
            {

                string proposalOffice = db.ProposalImplementingOffices.Where(pa => pa.amrefOfficeId == proposalimplementingoffice.amrefOfficeId && pa.proposalImplementingOfficeId != proposalimplementingoffice.proposalImplementingOfficeId && pa.proposalId == proposalimplementingoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string noChanges = db.ProposalImplementingOffices.Where(pa => pa.amrefOfficeId == proposalimplementingoffice.amrefOfficeId && pa.proposalImplementingOfficeId == proposalimplementingoffice.proposalImplementingOfficeId && pa.proposalId == proposalimplementingoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string activeOffice = db.AmrefOffices.Where(a => a.Id == proposalimplementingoffice.amrefOfficeId && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();

                if (!String.IsNullOrEmpty(proposalOffice))
                {
                    TempData["FailMessage"] = "Failed!! proposal Implementing Office with name [" + proposalOffice + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalimplementingoffice.proposalId });
                }
                if (!String.IsNullOrEmpty(activeOffice))
                {
                    TempData["WarningMessage"] = "Amref Office with name [" + activeOffice + "] is Unavailable";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalimplementingoffice.proposalId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to proposal Implementing Office [" + noChanges + "]";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalimplementingoffice.proposalId });
                }
                else
                {

                    db.Entry(proposalimplementingoffice).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalimplementingoffice.proposalImplementingOfficeId);
                    TempData["SuccessMessage"] = "Success!!  proposal Implementing Office Updated Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalimplementingoffice.proposalId });
                }

            }
            return View(proposalimplementingoffice);
        }

        //
        // GET: /ModProposal/ProposalImplementingOffice/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProposalImplementingOffice proposalimplementingoffice = db.ProposalImplementingOffices.Find(id);
            return View(proposalimplementingoffice);
        }

        //
        // POST: /ModProposal/ProposalImplementingOffice/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id, Guid proposalId)
        {            
            ProposalImplementingOffice proposalimplementingoffice = db.ProposalImplementingOffices.Find(id);
            db.ProposalImplementingOffices.Remove(proposalimplementingoffice);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalimplementingoffice.proposalImplementingOfficeId);
            TempData["SuccessMessage"] = "Success!!  Proposal Implementing Office Deleted Successfully";
            return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalId }); 
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}