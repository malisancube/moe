using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProposal.Models;
using Aims.Models;
using Aims.Areas.ModBusinessPlan.Models;
using System.Reflection;

namespace Aims.Areas.ModProposal.Controllers
{ 
    public class ProposalStrategicDirectionController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProposal/ProposalStrategicDirection/

        public ViewResult Index()
        {

            var proposalstrategicdirections = db.ProposalStrategicDirections.Include(p=>p.Proposals).Include(p=>p.StrategicDirections);
            
          

            return View(proposalstrategicdirections.ToList());

        }

        //
        // GET: /ModProposal/ProposalStrategicDirection/Details/5

        public ViewResult Details(Guid id)
        {
            ProposalStrategicDirection proposalstrategicdirection = db.ProposalStrategicDirections.Find(id);
            return View(proposalstrategicdirection);
        }

        //
        // GET: /ModProposal/ProposalStrategicDirection/Create

        public ActionResult Create()
        {
            
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle");
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName");
            return View();
        } 

        //
        // POST: /ModProposal/ProposalStrategicDirection/Create

        [HttpPost]
        public ActionResult Create(ProposalStrategicDirection proposalstrategicdirection, string sdName)
        {
            string name1 = db.StrategicDirections.Where(sd => sd.strategicDirectionName == sdName && sd.strategicDirectionStatus == true).Select(sd => sd.strategicDirectionName).FirstOrDefault();
            string name2 = db.StrategicDirections.Where(sd => sd.StrategicDirectionNumber == sdName && sd.strategicDirectionStatus == true).Select(sd => sd.strategicDirectionName).FirstOrDefault();
            string name3 = db.StrategicDirections.Where(sd => sd.strategicDirectionName == sdName && sd.strategicDirectionStatus == false).Select(sd => sd.strategicDirectionName).FirstOrDefault();
            string name4 = db.StrategicDirections.Where(sd => sd.StrategicDirectionNumber == sdName && sd.strategicDirectionStatus == false).Select(sd => sd.strategicDirectionName).FirstOrDefault();
            var emp = db.StrategicDirections.Find(proposalstrategicdirection.strategicDirectionId);

            if ((!String.IsNullOrEmpty(name1) || !String.IsNullOrEmpty(name2)) && emp == null)
            {
                proposalstrategicdirection.strategicDirectionId = db.StrategicDirections.Where(sd => sd.strategicDirectionName == name1 || sd.StrategicDirectionNumber == name2).Select(sd => sd.strategicDirectionId).FirstOrDefault();
                string sdAvailable = db.ProposalStrategicDirections.Where(sd => sd.strategicDirectionId == proposalstrategicdirection.strategicDirectionId && sd.proposalId == proposalstrategicdirection.proposalId).Select(sd => sd.StrategicDirections.strategicDirectionName).FirstOrDefault();
                if (!String.IsNullOrEmpty(sdAvailable))
                {
                    TempData["FailMessage"] = "Failed!! proposal Strategic Direction with name [" + sdAvailable + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
                }
                else
                {
                    proposalstrategicdirection.proposalStrategicDirectionId = Guid.NewGuid();
                    db.ProposalStrategicDirections.Add(proposalstrategicdirection);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalstrategicdirection.proposalStrategicDirectionId);
                    TempData["SuccessMessage"] = "Success!!  proposal Strategic Direction Added Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
                }
            }
            if ((!String.IsNullOrEmpty(name3) || !String.IsNullOrEmpty(name4)) && emp == null)
            {
                TempData["WarningMessage"] = "The Strategic Direction code[" + name4 + "] and name [" + name3 + "] is Unavailable";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && String.IsNullOrEmpty(name3) && String.IsNullOrEmpty(name4) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! The Strategic Direction [" + sdName + "] is not available in the database";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
            }
            if (emp != null)
            {

                string proposalSD = db.ProposalStrategicDirections.Where(psd => psd.strategicDirectionId == proposalstrategicdirection.strategicDirectionId && psd.proposalId == proposalstrategicdirection.proposalId).Select(psd => psd.StrategicDirections.strategicDirectionName).FirstOrDefault();
                string activeSD = db.StrategicDirections.Where(sd => sd.strategicDirectionId == proposalstrategicdirection.strategicDirectionId && sd.strategicDirectionStatus == false).Select(sd => sd.strategicDirectionName).FirstOrDefault();

                if (!String.IsNullOrEmpty(proposalSD))
                {
                    TempData["FailMessage"] = "Failed!! proposal Strategic Direction with name [" + proposalSD + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
                }
                if (!String.IsNullOrEmpty(activeSD))
                {
                    TempData["WarningMessage"] = "The Strategic Direction [" + activeSD + "] is Unavailable";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
                }

                else
                {
                    proposalstrategicdirection.proposalStrategicDirectionId = Guid.NewGuid();
                    db.ProposalStrategicDirections.Add(proposalstrategicdirection);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalstrategicdirection.proposalStrategicDirectionId);
                    TempData["SuccessMessage"] = "Success!!  proposal Strategic Direction Added Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
                }

            }
              

            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalstrategicdirection.proposalId);
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName", proposalstrategicdirection.strategicDirectionId);
            return View(proposalstrategicdirection);
        }

        


      
        public ActionResult LoadStrategicDirections(string term)
        {
            var strategicDiretions = (from sd in db.StrategicDirections where sd.strategicDirectionName.ToLower().Contains(term.ToLower())||sd.StrategicDirectionNumber.ToLower().Contains(term.ToLower())&&sd.strategicDirectionStatus==true select sd.strategicDirectionName).Distinct().Take(10);
            string content = string.Join<string>("\n", strategicDiretions);
            return Content(content);
        }
        
        //
        // GET: /ModProposal/ProposalStrategicDirection/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProposalStrategicDirection proposalstrategicdirection = db.ProposalStrategicDirections.Find(id);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalstrategicdirection.proposalId);
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName", proposalstrategicdirection.strategicDirectionId);
            return View(proposalstrategicdirection);
        }

        //
        // POST: /ModProposal/ProposalStrategicDirection/Edit/5

        [HttpPost]
        public ActionResult Edit(ProposalStrategicDirection proposalstrategicdirection, string sdName)
        {
            string name1 = db.StrategicDirections.Where(sd => sd.strategicDirectionName == sdName && sd.strategicDirectionStatus == true).Select(sd => sd.strategicDirectionName).FirstOrDefault();
            string name2 = db.StrategicDirections.Where(sd => sd.StrategicDirectionNumber == sdName && sd.strategicDirectionStatus == true).Select(sd => sd.strategicDirectionName).FirstOrDefault();
            string name3 = db.StrategicDirections.Where(sd => sd.strategicDirectionName == sdName && sd.strategicDirectionStatus == false).Select(sd => sd.strategicDirectionName).FirstOrDefault();
            string name4 = db.StrategicDirections.Where(sd => sd.StrategicDirectionNumber == sdName && sd.strategicDirectionStatus == false).Select(sd => sd.strategicDirectionName).FirstOrDefault();
            var emp = db.StrategicDirections.Find(proposalstrategicdirection.strategicDirectionId);

            if ((!String.IsNullOrEmpty(name1) || !String.IsNullOrEmpty(name2)) && emp == null)
            {
                proposalstrategicdirection.strategicDirectionId = db.StrategicDirections.Where(sd => sd.strategicDirectionName == name1 || sd.StrategicDirectionNumber == name2).Select(sd => sd.strategicDirectionId).FirstOrDefault();
                string proposalSD = db.ProposalStrategicDirections.Where(psd => psd.strategicDirectionId == proposalstrategicdirection.strategicDirectionId && psd.proposalStrategicDirectionId != proposalstrategicdirection.proposalStrategicDirectionId && psd.proposalId == proposalstrategicdirection.proposalId).Select(psd => psd.StrategicDirections.strategicDirectionName).FirstOrDefault();
                string noChanges = db.ProposalStrategicDirections.Where(psd => psd.strategicDirectionId == proposalstrategicdirection.strategicDirectionId && psd.proposalStrategicDirectionId == proposalstrategicdirection.proposalStrategicDirectionId && psd.proposalId == proposalstrategicdirection.proposalId).Select(psd => psd.StrategicDirections.strategicDirectionName).FirstOrDefault();
                if (!String.IsNullOrEmpty(proposalSD))
                {
                    TempData["FailMessage"] = "Failed!! proposal Strategic Direction with name [" + proposalSD + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to Strategic Direction [" + noChanges + "]";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
                }
                else
                {
                    db.Entry(proposalstrategicdirection).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalstrategicdirection.proposalStrategicDirectionId);
                    TempData["SuccessMessage"] = "Success!!  proposal Strategic Direction Updated Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
                }
            }
            if ((!String.IsNullOrEmpty(name3) || !String.IsNullOrEmpty(name4)) && emp == null)
            {
                TempData["WarningMessage"] = "The Strategic Direction code[" + name4 + "] and name [" + name3 + "] is Unavailable";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && String.IsNullOrEmpty(name3) && String.IsNullOrEmpty(name4) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! The Strategic Direction [" + sdName + "] is not available in the database";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
            }
            if (emp != null)
            {

                string proposalSD = db.ProposalStrategicDirections.Where(psd => psd.strategicDirectionId == proposalstrategicdirection.strategicDirectionId && psd.proposalStrategicDirectionId != proposalstrategicdirection.proposalStrategicDirectionId && psd.proposalId == proposalstrategicdirection.proposalId).Select(psd => psd.StrategicDirections.strategicDirectionName).FirstOrDefault();
                string noChanges = db.ProposalStrategicDirections.Where(psd => psd.strategicDirectionId == proposalstrategicdirection.strategicDirectionId && psd.proposalStrategicDirectionId == proposalstrategicdirection.proposalStrategicDirectionId && psd.proposalId == proposalstrategicdirection.proposalId).Select(psd => psd.StrategicDirections.strategicDirectionName).FirstOrDefault();
                string activeSD = db.StrategicDirections.Where(sd => sd.strategicDirectionId == proposalstrategicdirection.strategicDirectionId && sd.strategicDirectionStatus == false).Select(sd => sd.strategicDirectionName).FirstOrDefault();

                if (!String.IsNullOrEmpty(proposalSD))
                {
                    TempData["FailMessage"] = "Failed!! proposal Strategic Direction with name [" + proposalSD + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
                }
                if (!String.IsNullOrEmpty(activeSD))
                {
                    TempData["WarningMessage"] = "The Strategic Direction [" + activeSD + "] is Unavailable";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
                }
                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to Strategic Direction [" + noChanges + "]";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
                }
                else
                {

                    db.Entry(proposalstrategicdirection).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalstrategicdirection.proposalStrategicDirectionId);
                    TempData["SuccessMessage"] = "Success!!  proposal Strategic Direction Updated Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
                }

            }
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalstrategicdirection.proposalId);
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections, "strategicDirectionId", "strategicDirectionName", proposalstrategicdirection.strategicDirectionId);
            return View(proposalstrategicdirection);
        }

        //
        // GET: /ModProposal/ProposalStrategicDirection/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProposalStrategicDirection proposalstrategicdirection = db.ProposalStrategicDirections.Find(id);
            return View(proposalstrategicdirection);
        }

        //
        // POST: /ModProposal/ProposalStrategicDirection/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProposalStrategicDirection proposalstrategicdirection = db.ProposalStrategicDirections.Find(id);
            db.ProposalStrategicDirections.Remove(proposalstrategicdirection);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalstrategicdirection.proposalStrategicDirectionId);
            TempData["SuccessMessage"] = "Success!!  Proposal Strategic Direction Deleted Successfully";
            return RedirectToAction("Edit", "ProposalDetail", new { proposalId = proposalstrategicdirection.proposalId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}