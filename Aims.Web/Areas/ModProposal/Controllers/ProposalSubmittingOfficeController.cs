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
    public class ProposalSubmittingOfficeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProposal/ProposalSubmittingOffice/

        public ViewResult Index()
        {
            var proposalsubmittingoffices = db.ProposalSubmittingOffices.Include(p => p.Proposals).Include(p => p.AmrefOffices);
            return View(proposalsubmittingoffices.ToList());
        }

        //
        // GET: /ModProposal/ProposalSubmittingOffice/Details/5

        public ViewResult Details(Guid id)
        {
            ProposalSubmittingOffice proposalsubmittingoffice = db.ProposalSubmittingOffices.Find(id);
            return View(proposalsubmittingoffice);
        }
        public JsonResult GetOffices()
        {
            var officelist = (from ol in db.AmrefOffices where ol.amrefOfficeStatus == true select ol).ToList();
            var officedata = officelist.Select(od => new SelectListItem { Text = od.amrefOfficeName, Value = od.Id.ToString() });
            return Json(officedata, JsonRequestBehavior.AllowGet);
        }
        //
        // GET: /ModProposal/ProposalSubmittingOffice/Create

        public ActionResult Create()
        {
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle");
            ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices, "Id", "amrefOfficeName");
            return View();
        } 

        //
        // POST: /ModProposal/ProposalSubmittingOffice/Create

        [HttpPost]
        public ActionResult Create(Guid proposalId, string officeName)
        {
            ProposalSubmittingOffice proposalsubmittingoffice = new ProposalSubmittingOffice();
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
        
        //
        // GET: /ModProposal/ProposalSubmittingOffice/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProposalSubmittingOffice proposalsubmittingoffice = db.ProposalSubmittingOffices.Find(id);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalsubmittingoffice.proposalId);
            ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices, "Id", "amrefOfficeName", proposalsubmittingoffice.amrefOfficeId);
            return View(proposalsubmittingoffice);
        }

        //
        // POST: /ModProposal/ProposalSubmittingOffice/Edit/5

        [HttpPost]
        public ActionResult Edit(ProposalSubmittingOffice proposalsubmittingoffice, string officeName)
        {
            string name1 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == true).Select(a => a.amrefOfficeName).FirstOrDefault();
            string name2 = db.AmrefOffices.Where(a => a.amrefOfficeName == officeName && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();
            var emp = db.AmrefOffices.Find(proposalsubmittingoffice.amrefOfficeId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                proposalsubmittingoffice.amrefOfficeId = db.AmrefOffices.Where(a => a.amrefOfficeName == name1).Select(a => a.Id).FirstOrDefault();
                string proposalOffice = db.ProposalSubmittingOffices.Where(pa => pa.amrefOfficeId == proposalsubmittingoffice.amrefOfficeId && pa.proposalSubmittingOfficeId != proposalsubmittingoffice.proposalSubmittingOfficeId && pa.proposalId == proposalsubmittingoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string noChanges = db.ProposalSubmittingOffices.Where(pa => pa.amrefOfficeId == proposalsubmittingoffice.amrefOfficeId && pa.proposalSubmittingOfficeId == proposalsubmittingoffice.proposalSubmittingOfficeId && pa.proposalId == proposalsubmittingoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(proposalOffice))
                {
                    TempData["FailMessage"] = "Failed!! proposal Implementing Office with name [" + proposalOffice + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsubmittingoffice.proposalId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to proposal Implementing Office [" + noChanges + "]";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsubmittingoffice.proposalId });
                }
                else
                {
                    db.Entry(proposalsubmittingoffice).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsubmittingoffice.proposalSubmittingOfficeId);
                    TempData["SuccessMessage"] = "Success!!  proposal Implementing Office Updated Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsubmittingoffice.proposalId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {

                TempData["WarningMessage"] = "Amref Office with name [" + name2 + "] is Unavailable";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsubmittingoffice.proposalId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! Amref Office [" + officeName + "] is not available in the database";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsubmittingoffice.proposalId });
            }
            if (emp != null)
            {

                string proposalOffice = db.ProposalSubmittingOffices.Where(pa => pa.amrefOfficeId == proposalsubmittingoffice.amrefOfficeId && pa.proposalSubmittingOfficeId != proposalsubmittingoffice.proposalSubmittingOfficeId && pa.proposalId == proposalsubmittingoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string noChanges = db.ProposalSubmittingOffices.Where(pa => pa.amrefOfficeId == proposalsubmittingoffice.amrefOfficeId && pa.proposalSubmittingOfficeId == proposalsubmittingoffice.proposalSubmittingOfficeId && pa.proposalId == proposalsubmittingoffice.proposalId).Select(pa => pa.AmrefOffices.amrefOfficeName).FirstOrDefault();
                string activeOffice = db.AmrefOffices.Where(a => a.Id == proposalsubmittingoffice.amrefOfficeId && a.amrefOfficeStatus == false).Select(a => a.amrefOfficeName).FirstOrDefault();

                if (!String.IsNullOrEmpty(proposalOffice))
                {
                    TempData["FailMessage"] = "Failed!! proposal Implementing Office with name [" + proposalOffice + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsubmittingoffice.proposalId });
                }
                if (!String.IsNullOrEmpty(activeOffice))
                {
                    TempData["WarningMessage"] = "Amref Office with name [" + activeOffice + "] is Unavailable";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsubmittingoffice.proposalId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to proposal Implementing Office [" + noChanges + "]";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsubmittingoffice.proposalId });
                }
                else
                {

                    db.Entry(proposalsubmittingoffice).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsubmittingoffice.proposalSubmittingOfficeId);
                    TempData["SuccessMessage"] = "Success!!  proposal Implementing Office Updated Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalsubmittingoffice.proposalId });
                }

            }
            return View(proposalsubmittingoffice);
        }

        //
        // GET: /ModProposal/ProposalSubmittingOffice/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProposalSubmittingOffice proposalsubmittingoffice = db.ProposalSubmittingOffices.Find(id);
            return View(proposalsubmittingoffice);
        }

        //
        // POST: /ModProposal/ProposalSubmittingOffice/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id, Guid proposalId)
        {            
            ProposalSubmittingOffice proposalsubmittingoffice = db.ProposalSubmittingOffices.Find(id);
            db.ProposalSubmittingOffices.Remove(proposalsubmittingoffice);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsubmittingoffice.proposalSubmittingOfficeId);
            TempData["SuccessMessage"] = "Success!!  Proposal Submitting Office Deleted Successfully";
            return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}