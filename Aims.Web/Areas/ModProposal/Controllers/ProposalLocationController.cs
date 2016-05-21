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
    public class ProposalLocationController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProposal/ProposalLocation/

        public ViewResult Index()
        {
            var proposallocations = db.ProposalLocations.Include(p => p.locations).Include(p => p.Proposals);
            return View(proposallocations.ToList());
        }

        //
        // GET: /ModProposal/ProposalLocation/Details/5

        public ViewResult Details(Guid id)
        {
            ProposalLocation proposallocation = db.ProposalLocations.Find(id);
            return View(proposallocation);
        }

        //
        // GET: /ModProposal/ProposalLocation/Create

        public ActionResult Create()
        {
            ViewBag.locationId = new SelectList(db.Locations, "locationId", "locationName");
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle");
            return View();
        } 

        //
        // POST: /ModProposal/ProposalLocation/Create

        [HttpPost]
        public ActionResult Create(ProposalLocation proposallocation, string locName)
        {
            string name1 = db.Locations.Where(l => l.locationName == locName && l.locationStatus == true).Select(l => l.locationName).FirstOrDefault();
            string name2 = db.Locations.Where(l => l.locationName == locName && l.locationStatus == false).Select(l => l.locationName).FirstOrDefault();
            var emp = db.Locations.Find(proposallocation.locationId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                proposallocation.locationId = db.Locations.Where(l => l.locationName == name1).Select(l => l.locationId).FirstOrDefault();
                string locAvailable = db.ProposalLocations.Where(pl => pl.locationId == proposallocation.locationId && pl.proposalId == proposallocation.proposalId).Select(pl => pl.locations.locationName).FirstOrDefault();
                if (!String.IsNullOrEmpty(locAvailable))
                {
                    TempData["FailMessage"] = "Failed!! proposal Location with name [" + locAvailable + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
                }
                else
                {
                    proposallocation.proposalLocationId = Guid.NewGuid();
                    db.ProposalLocations.Add(proposallocation);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposallocation.proposalLocationId);
                    TempData["SuccessMessage"] = "Success!!  proposal Location Added Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["WarningMessage"] = "The Location Name [" + name2 + "] is Unavailable";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
            }
            if (String.IsNullOrEmpty(name1) && String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["FailMessage"] = "The Location Name [" + locName + "] is not available in the database";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
            }
            if (emp != null)
            {

                string proposalLocName = db.ProposalLocations.Where(pl => pl.locationId == proposallocation.locationId && pl.proposalId == proposallocation.proposalId).Select(pl => pl.locations.locationName).FirstOrDefault();
                //string noChanges = db.proposalLocations.Where(pl => pl.LocationName == proposallocation.LocationName && pl.proposalLocationId == proposallocation.proposalLocationId && pl.proposalId == proposallocation.proposalId).Select(pl => pl.LocationName).FirstOrDefault();
                string activeLoc = db.Locations.Where(l => l.locationId == proposallocation.locationId && l.locationStatus == false).Select(l => l.locationName).FirstOrDefault();

                if (!String.IsNullOrEmpty(proposalLocName))
                {
                    TempData["FailMessage"] = "Failed!! proposal Location with name [" + proposalLocName + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
                }
                if (!String.IsNullOrEmpty(activeLoc))
                {
                    TempData["WarningMessage"] = "The Location Name [" + activeLoc + "] is Unavailable";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
                }

                else
                {
                    proposallocation.proposalLocationId = Guid.NewGuid();
                    db.ProposalLocations.Add(proposallocation);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposallocation.proposalLocationId);
                    TempData["SuccessMessage"] = "Success!!  proposal Location Added Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
                }

            }
            return View(proposallocation);
        }
        
        //
        // GET: /ModProposal/ProposalLocation/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProposalLocation proposallocation = db.ProposalLocations.Find(id);
            ViewBag.locationId = new SelectList(db.Locations, "locationId", "locationName", proposallocation.locationId);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposallocation.proposalId);
            return View(proposallocation);
        }
        public JsonResult GetLocations()
        {
            var loclist = db.Locations.ToList();
            var locdata = loclist.Select(ld => new SelectListItem { Text = ld.locationName, Value = ld.locationId.ToString() });
            return Json(locdata, JsonRequestBehavior.AllowGet);
        }
        //
        // POST: /ModProposal/ProposalLocation/Edit/5

        [HttpPost]
        public ActionResult Edit(ProposalLocation proposallocation, string locName)
        {
            string name1 = db.Locations.Where(l => l.locationName == locName && l.locationStatus == true).Select(l => l.locationName).FirstOrDefault();
            string name2 = db.Locations.Where(l => l.locationName == locName && l.locationStatus == false).Select(l => l.locationName).FirstOrDefault();
            var emp = db.Locations.Find(proposallocation.locationId);

            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                proposallocation.locationId = db.Locations.Where(l => l.locationName == name1).Select(l => l.locationId).FirstOrDefault();
                string locAvailable = db.ProposalLocations.Where(pl => pl.locationId == proposallocation.locationId && pl.proposalLocationId == proposallocation.proposalLocationId && pl.proposalId == proposallocation.proposalId).Select(pl => pl.locations.locationName).FirstOrDefault();
                string proposalLocName = db.ProposalLocations.Where(pl => pl.locationId == proposallocation.locationId && pl.proposalId == proposallocation.proposalId && pl.proposalLocationId != proposallocation.proposalLocationId).Select(pl => pl.locations.locationName).FirstOrDefault();
                if (!String.IsNullOrEmpty(locAvailable))
                {
                    TempData["WarningMessage"] = "No Changes Made to Proposal Location [" + locAvailable + "]";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
                }
                if (!String.IsNullOrEmpty(proposalLocName))
                {
                    TempData["FailMessage"] = "Failed!! proposal Location with name [" + proposalLocName + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
                }
                else
                {
                    db.Entry(proposallocation).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposallocation.proposalLocationId);
                    TempData["SuccessMessage"] = "Success!!  proposal Location Updated Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
                }
            }
            if (!String.IsNullOrEmpty(name2) && emp == null)
            {
                TempData["WarningMessage"] = "The Location Name [" + name2 + "] is Unavailable";
                return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
            }
            if (emp != null)
            {

                string proposalLocName = db.ProposalLocations.Where(pl => pl.locationId == proposallocation.locationId && pl.proposalId == proposallocation.proposalId && pl.proposalLocationId != proposallocation.proposalLocationId).Select(pl => pl.locations.locationName).FirstOrDefault();
                string noChanges = db.ProposalLocations.Where(pl => pl.locationId == proposallocation.locationId && pl.proposalLocationId == proposallocation.proposalLocationId && pl.proposalId == proposallocation.proposalId).Select(pl => pl.locations.locationName).FirstOrDefault();
                string activeLoc = db.Locations.Where(l => l.locationId == proposallocation.locationId && l.locationStatus == false).Select(l => l.locationName).FirstOrDefault();

                if (!String.IsNullOrEmpty(proposalLocName))
                {
                    TempData["FailMessage"] = "Failed!! proposal Location with name [" + proposalLocName + "] Exists";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
                }
                if (!String.IsNullOrEmpty(activeLoc))
                {
                    TempData["WarningMessage"] = "The Location Name [" + activeLoc + "] is Unavailable";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
                }

                if (!String.IsNullOrEmpty(noChanges))
                {
                    TempData["WarningMessage"] = "No Changes Made to proposal Location [" + noChanges + "]";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
                }

                else
                {

                    db.Entry(proposallocation).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposallocation.proposalLocationId);
                    TempData["SuccessMessage"] = "Success!!  proposal Location Updated Successfully";
                    return RedirectToAction("Edit", "proposalDetail", new { proposalId = proposallocation.proposalId });
                }

            }
            ViewBag.locationId = new SelectList(db.Locations, "locationId", "locationName", proposallocation.locationId);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposallocation.proposalId);
            return View(proposallocation);
        }

        //
        // GET: /ModProposal/ProposalLocation/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProposalLocation proposallocation = db.ProposalLocations.Find(id);
            return View(proposallocation);
        }

        //
        // POST: /ModProposal/ProposalLocation/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProposalLocation proposallocation = db.ProposalLocations.Find(id);
            db.ProposalLocations.Remove(proposallocation);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposallocation.proposalLocationId);
            TempData["SuccessMessage"] = "Success!!  Proposal Location Deleted Successfully";
            return RedirectToAction("Edit", "ProposalDetail", new { proposalId = proposallocation.proposalId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}