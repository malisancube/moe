using System;
using System.Collections.Generic;
using System.Data;
using Sysusing System;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Aims.Models;
    using Aims.ViewModel;
    using Models;ace Aims.Areas.ModProposal.Controllers
{ 
    public class ProposalStatusController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModProposal/ProposalStatus/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(db.ProposalStatus.ToList().OrderBy(p=>p.proposalStatusName));
        }

        //
        // GET: /ModProposal/ProposalStatus/Details/5

        public ViewResult Details(Guid id)
        {
            ProposalStatus proposalstatus = db.ProposalStatus.Find(id);
            return View(proposalstatus);
        }

        //
        // GET: /ModProposal/ProposalStatus/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add proposal status";
                return View();
            }
        } 

        //
        // POST: /ModProposal/ProposalStatus/Create

        [HttpPost]
        public ActionResult Create(ProposalStatus proposalstatus)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProposalStatus.Where(ps => ps.proposalStatusName == proposalstatus.proposalStatusName).Select(ps => ps.proposalStatusName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Proposal Status with name [" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    proposalstatus.proposalStatusId = Guid.NewGuid();
                    db.ProposalStatus.Add(proposalstatus);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!!  Proposal Status Added Successfully";
                    return RedirectToAction("Index");
                }
                  
            }

            return View(proposalstatus);
        }
        
        //
        // GET: /ModProposal/ProposalStatus/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised)
             {
                 ProposalStatus proposalstatus = db.ProposalStatus.Find(id);
                 return View(proposalstatus);
             }
             else
             {
                 TempData["UnAuthorised"] = "You are not Authorised to edit proposal status";
                 return View();
             }
        }

        //
        // POST: /ModProposal/ProposalStatus/Edit/5

        [HttpPost]
        public ActionResult Edit(ProposalStatus proposalstatus)
        {
            if (ModelState.IsValid)
            {
                string name = db.ProposalStatus.Where(ps => ps.proposalStatusName == proposalstatus.proposalStatusName && ps.proposalStatusId!=proposalstatus.proposalStatusId).Select(ps => ps.proposalStatusName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Proposal Status with name [" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    db.Entry(proposalstatus).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!!  Proposal Status Updated Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            return View(proposalstatus);
        }
        public ActionResult Deactivate(Guid proposalStatusId)
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised)
             {
                 ProposalStatus proposalstatus = db.ProposalStatus.Find(proposalStatusId);
                 proposalstatus.statusActive = false;
                 db.Entry(proposalstatus).State = EntityState.Modified;
                 db.SaveChanges();
                 return RedirectToAction("Index");
             }
             else
             {
                 TempData["FailMessage"] = "You are not Authorised to deactivate proposal status";
                 return View("Index");
             }
        }
        public ActionResult Activate(Guid proposalStatusId)
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                ProposalStatus proposalstatus = db.ProposalStatus.Find(proposalStatusId);
                proposalstatus.statusActive = true;
                db.Entry(proposalstatus).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to activate proposal status";
                return View("Index");
            }
        }
        //
        // GET: /ModProposal/ProposalStatus/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(),id);
            if (authorised)
            {
                ProposalStatus proposalstatus = db.ProposalStatus.Find(id);
                return View(proposalstatus);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete proposal status";
                return View();
            }
        }

        //
        // POST: /ModProposal/ProposalStatus/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProposalStatus proposalstatus = db.ProposalStatus.Find(id);
            db.ProposalStatus.Remove(proposalstatus);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!!  Proposal Status Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}