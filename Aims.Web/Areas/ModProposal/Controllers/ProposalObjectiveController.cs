using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProposal.Models;
using Aims.Models;
using System.Web.UI.WebControls;
using System.Reflection;

namespace Aims.Areas.ModProposal.Controllers
{ 
    public class ProposalObjectiveController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProposal/ProposalObjective/

        public ViewResult Index()
        {
            var proposalobjectives = db.ProposalObjectives.Include(p=>p.Proposals);


               
            return View(proposalobjectives.ToList());
        }
        public void AddData(Guid proposalId, string objective, bool active)
        {
            var existingObjective = (from po in db.ProposalObjectives where po.objective == objective && po.proposalId.Equals(proposalId) select po.objective).ToString();
            if (existingObjective == null)
            {
                ProposalObjective po = new ProposalObjective();
                po.proposalObjectiveId = Guid.NewGuid();
                po.proposalId = proposalId;
                po.objective = objective;
                po.active = active;

                db.ProposalObjectives.Add(po);
                db.SaveChanges();
            }
        }

        //
        // GET: /ModProposal/ProposalObjective/Details/5

        public ViewResult Details(Guid id)
        {
            ProposalObjective proposalobjective = db.ProposalObjectives.Find(id);
            return View(proposalobjective);
        }

        //
        // GET: /ModProposal/ProposalObjective/Create

        public ActionResult Create()
        {
           
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle");
            return View();
        } 

        //
        // POST: /ModProposal/ProposalObjective/Create

        [HttpPost]
        public ActionResult Create(ProposalObjective proposalobjective)
        {
           
            if (ModelState.IsValid)
            {
                string name = db.ProposalObjectives.Where(po => po.objective == proposalobjective.objective && po.proposalId==proposalobjective.proposalId).Select(po => po.objective).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage1"] = "Failed!! Proposal Objective with name [" + name + "] Exists";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalobjective.proposalId });

                }
                else
                {
                    proposalobjective.proposalObjectiveId = Guid.NewGuid();
                    db.ProposalObjectives.Add(proposalobjective);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalobjective.proposalObjectiveId);
                    TempData["SuccessMessage1"] = "Success!! Proposal Objective created successfully";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalobjective.proposalId });
                    
                    
                    
                }
                  
            }
            return View(proposalobjective);
          
        }
       
        //
        // GET: /ModProposal/ProposalObjective/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProposalObjective proposalobjective = db.ProposalObjectives.Find(id);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalobjective.proposalId);
            return View(proposalobjective);
        }

        //
        // POST: /ModProposal/ProposalObjective/Edit/5

        [HttpPost]
        public ActionResult Edit(ProposalObjective proposalobjective)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProposalObjectives.Where(po => po.objective == proposalobjective.objective && po.proposalObjectiveId!=proposalobjective.proposalObjectiveId && po.proposalId==proposalobjective.proposalId).Select(po => po.objective).FirstOrDefault();
                string noChanges = db.ProposalObjectives.Where(po => po.objective == proposalobjective.objective && po.proposalObjectiveId==proposalobjective.proposalObjectiveId && po.proposalId==proposalobjective.proposalId).Select(po => po.objective).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage1"] = "Failed!! Proposal Objective with name [" + name + "] Exists";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalobjective.proposalId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage1"] = "No Changes Made To Proposal Objective [" + noChanges + "]";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalobjective.proposalId });
                }
                else
                {
                    db.Entry(proposalobjective).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalobjective.proposalObjectiveId);
                    TempData["SuccessMessage1"] = "Success!!  Proposal Objective Updated Successfully";
                    return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalobjective.proposalId }); 
                }
                 
            }
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalobjective.proposalId);
            return View(proposalobjective);
        }

        //
        // GET: /ModProposal/ProposalObjective/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProposalObjective proposalobjective = db.ProposalObjectives.Find(id);
            return View(proposalobjective);
        }

        //
        // POST: /ModProposal/ProposalObjective/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProposalObjective proposalobjective = db.ProposalObjectives.Find(id);
            db.ProposalObjectives.Remove(proposalobjective);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalobjective.proposalObjectiveId);
            TempData["SuccessMessage1"] = "Success!!  Proposal Objective Deleted Successfully";
            return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalobjective.proposalId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}