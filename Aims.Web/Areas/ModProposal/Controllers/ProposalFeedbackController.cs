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
using System.Threading;
namespace Aims.Areas.ModProposal.Controllers
{ 
    public class ProposalFeedbackController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ModProposal/ProposalFeedback/

        public ViewResult Index()
        {
            var proposalfeedbacks = db.ProposalFeedbacks.Include(p => p.Proposals);
            return View(proposalfeedbacks.ToList());
        }

        //
        // GET: /ModProposal/ProposalFeedback/Details/5

        public ViewResult Details(Guid id)
        {
            ProposalFeedback proposalfeedback = db.ProposalFeedbacks.Find(id);
            return View(proposalfeedback);
        }

        //
        // GET: /ModProposal/ProposalFeedback/Create

        public ActionResult Create()
        {
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle");
            return View();
        } 

        //
        // POST: /ModProposal/ProposalFeedback/Create

        [HttpPost]
        public ActionResult Create(ProposalFeedback proposalfeedback)
        {
            if (ModelState.IsValid)
            {
                Thread.Sleep(1000);
                string name = db.ProposalFeedbacks.Where(pf => pf.proposalFeedbackName == proposalfeedback.proposalFeedbackName && pf.proposalId==proposalfeedback.proposalId).Select(pf => pf.proposalFeedbackName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Proposal Feedback with name [" + name + "] Exists";
                   
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalfeedback.proposalId });
                }
                else
                {
                    proposalfeedback.proposalFeedbackId = Guid.NewGuid();
                    db.ProposalFeedbacks.Add(proposalfeedback);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalfeedback.proposalFeedbackId);
                    TempData["SuccessMessage"] = "Success!!  Proposal Feedback Added Successfully";
                
                    return RedirectToAction("Edit", "ProposalDetail", new { proposalId = proposalfeedback.proposalId });
                }
                  
            }

            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalfeedback.proposalId);
            return View(proposalfeedback);
        }
        
        //
        // GET: /ModProposal/ProposalFeedback/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProposalFeedback proposalfeedback = db.ProposalFeedbacks.Find(id);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalfeedback.proposalId);
            return View(proposalfeedback);
        }

        //
        // POST: /ModProposal/ProposalFeedback/Edit/5

        [HttpPost]
        public ActionResult Edit(ProposalFeedback proposalfeedback)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProposalFeedbacks.Where(pf => pf.proposalFeedbackName == proposalfeedback.proposalFeedbackName && pf.proposalFeedbackId != proposalfeedback.proposalFeedbackId && pf.proposalId == proposalfeedback.proposalId).Select(pf => pf.proposalFeedbackName).FirstOrDefault();
                string noChanges = db.ProposalFeedbacks.Where(pf => pf.proposalFeedbackName == proposalfeedback.proposalFeedbackName && pf.proposalFeedbackId == proposalfeedback.proposalFeedbackId && pf.proposalId == proposalfeedback.proposalId).Select(pf => pf.proposalFeedbackName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Proposal Feedback with name [" + name + "] Exists";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalfeedback.proposalId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made To Proposal Feedback [" + noChanges + "]";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalfeedback.proposalId });
                }
                else
                {
                    db.Entry(proposalfeedback).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalfeedback.proposalFeedbackId);
                    TempData["SuccessMessage"] = "Success!!  Proposal Feedback Updated Successfully";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalfeedback.proposalId }); 
                }
                
            }
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalfeedback.proposalId);
            return View(proposalfeedback);
        }

        //
        // GET: /ModProposal/ProposalFeedback/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProposalFeedback proposalfeedback = db.ProposalFeedbacks.Find(id);
            return View(proposalfeedback);
        }

        //
        // POST: /ModProposal/ProposalFeedback/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProposalFeedback proposalfeedback = db.ProposalFeedbacks.Find(id);
            db.ProposalFeedbacks.Remove(proposalfeedback);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalfeedback.proposalFeedbackId);
            TempData["SuccessMessage"] = "Success!!  Proposal Feedback Deleted Successfully";
            return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalfeedback.proposalId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}