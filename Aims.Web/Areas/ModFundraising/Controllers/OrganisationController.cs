using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModFundraise.Models;
using Aims.Models;
using System.Reflection;
using Aims.Areas.ModFundraising.Models;

namespace Aims.Areas.ModFundraise.Controllers
{ 
    public class OrganisationController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ModFundraise/Organisation/

        public ViewResult Index()
        {
            return View(db.Organisations.ToList());
        }

        //
        // GET: /ModFundraise/Organisation/Details/5

        public ViewResult Details(Guid id)
        {
            Organisation organisation = db.Organisations.Find(id);
            return View(organisation);
        }

        //
        // GET: /ModFundraise/Organisation/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /ModFundraise/Organisation/Create

        [HttpPost]
        public ActionResult Create(Organisation organisation)
        {
            if (ModelState.IsValid)
            {
                string name = db.Organisations.Where(o => o.organisationName == organisation.organisationName).Select(o => o.organisationName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Organisation with name [" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    Guid organisationId = Guid.NewGuid();
                    organisation.organisationId = organisationId;
                    db.Organisations.Add(organisation);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), organisationId);
                    TempData["SuccessMessage"] = "Success!!  Organisation Added Successfully";
                    return RedirectToAction("Edit", "OrganisationDetail", new { organisationId = organisationId });  
                }
                
            }

            return View(organisation);
        }
        
        //
        // GET: /ModFundraise/Organisation/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            Organisation organisation = db.Organisations.Find(id);
            return View(organisation);
        }

        //
        // POST: /ModFundraise/Organisation/Edit/5

        [HttpPost]
        public ActionResult Edit(Organisation organisation)
        {
            if (ModelState.IsValid)
            {
                string name = db.Organisations.Where(o => o.organisationName == organisation.organisationName && o.organisationId!=organisation.organisationId).Select(o => o.organisationName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Organisation with name [" + name + "] Exists";
                    return View("Edit");
                }
                else
                {
                    db.Entry(organisation).State = EntityState.Modified;
                    db.SaveChanges();
               
                    TempData["SuccessMessage"] = "Success!!  Organisation Updated Successfully";
                    return RedirectToAction("Edit", "OrganisationDetail", new { organisationId = organisation.organisationId });
                }
               
            }
            return View(organisation);
        }

        //
        // GET: /ModFundraise/Organisation/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            Organisation organisation = db.Organisations.Find(id);
            return View(organisation);
        }

        //
        // POST: /ModFundraise/Organisation/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            Organisation organisation = db.Organisations.Find(id);
            db.Organisations.Remove(organisation);
            db.SaveChanges();
        
            TempData["SuccessMessage"] = "Success!!  Organisation Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}