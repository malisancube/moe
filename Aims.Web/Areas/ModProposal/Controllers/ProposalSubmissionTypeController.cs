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

namespace Aims.Areas.ModProposal.Controllers
{ 
    public class ProposalSubmissionTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModProposal/ProposalSubmissionType/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(db.ProposalSubmissionTypes.ToList().OrderBy(p=>p.submissionTypeName));
        }

        //
        // GET: /ModProposal/ProposalSubmissionType/Details/5

        public ViewResult Details(Guid id)
        {
            ProposalSubmissionType proposalsubmissiontype = db.ProposalSubmissionTypes.Find(id);
            return View(proposalsubmissiontype);
        }

        //
        // GET: /ModProposal/ProposalSubmissionType/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add proposal submission type";
                return View();
            }
        } 

        //
        // POST: /ModProposal/ProposalSubmissionType/Create

        [HttpPost]
        public ActionResult Create(ProposalSubmissionType proposalsubmissiontype)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProposalSubmissionTypes.Where(ps => ps.submissionTypeName == proposalsubmissiontype.submissionTypeName).Select(ps => ps.submissionTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Proposal Submission Type with name [" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    proposalsubmissiontype.proposalSubmissionTypeId = Guid.NewGuid();
                    db.ProposalSubmissionTypes.Add(proposalsubmissiontype);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!!  Proposal Submission Type Added Successfully";
                    return RedirectToAction("Index"); 
                }
                
            }

            return View(proposalsubmissiontype);
        }
        
        //
        // GET: /ModProposal/ProposalSubmissionType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                ProposalSubmissionType proposalsubmissiontype = db.ProposalSubmissionTypes.Find(id);
                return View(proposalsubmissiontype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit proposal submission type";
                return View();
            }
        }

        //
        // POST: /ModProposal/ProposalSubmissionType/Edit/5

        [HttpPost]
        public ActionResult Edit(ProposalSubmissionType proposalsubmissiontype)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProposalSubmissionTypes.Where(ps => ps.submissionTypeName == proposalsubmissiontype.submissionTypeName && ps.proposalSubmissionTypeId!=proposalsubmissiontype.proposalSubmissionTypeId).Select(ps => ps.submissionTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Proposal Submission Type with name [" + name + "] Exists";
                    return View("Edit");
                }
                else
                {
                    db.Entry(proposalsubmissiontype).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!!  Proposal Submission Type Updated Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            return View(proposalsubmissiontype);
        }

        //
        // GET: /ModProposal/ProposalSubmissionType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised)
             {
                 ProposalSubmissionType proposalsubmissiontype = db.ProposalSubmissionTypes.Find(id);
                 return View(proposalsubmissiontype);
             }
             else
             {
                 TempData["UnAuthorised"] = "You are not Authorised to delete proposal submission type";
                 return View();
             }
        }

        //
        // POST: /ModProposal/ProposalSubmissionType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProposalSubmissionType proposalsubmissiontype = db.ProposalSubmissionTypes.Find(id);
            db.ProposalSubmissionTypes.Remove(proposalsubmissiontype);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!!  Proposal Submission Type Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}