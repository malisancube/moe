using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModTraining.Models;
using Aims.Models;
using System.Web.Routing;


namespace Aims.Areas.ModTraining.Controllers
{ 
    public class SponsorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/Sponsor/

        public ActionResult Index()
        {
           

            var sponsors = db.Sponsors.ToList();
            ViewBag.Sponsors= sponsors;
            return View(sponsors);
        }

        
       
        //
        // GET: /Training/Sponsor/Details/5

        public ViewResult Details(Guid id)
        {
            Sponsor sponsor = db.Sponsors.Find(id);
            return View(sponsor);
        }

        //
        // GET: /Training/Sponsor/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /Training/Sponsor/Create

      [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Create(Sponsor sponsor)
        {
            if (ModelState.IsValid)
            {
                sponsor.sponsorId = Guid.NewGuid();
                db.Sponsors.Add(sponsor);
                db.SaveChanges();

             
                return RedirectToAction("Edit", "SponsorDetail", new { sponsor.sponsorId});  
            }

            return View(sponsor);
        }
        [HttpGet]
        public int AddData(string sponsorName, string contactPerson)
        {
            var sponsors = db.Sponsors.ToList();
            if (sponsors.Any(s => s.sponsorName.ToLower().Equals(sponsorName.ToLower())))
            {
                Response.Write("Sponsor with the name '" + sponsorName + "' already exists");
                Response.StatusCode = 404;
                Response.End();
                return -1;
            }
            if(ModelState.IsValid){
            var sponsor = new Sponsor();
            sponsor.sponsorId = Guid.NewGuid();
            sponsor.sponsorName = sponsorName;
            sponsor.contactPerson = contactPerson;
            sponsors.Add(sponsor);
            db.SaveChanges();
            }
            return 1;

        }

        
        //
        // GET: /Training/Sponsor/Edit/5

        public ActionResult Edit(Guid sponsorId)
        {
            Sponsor sponsor = db.Sponsors.Find(sponsorId);
            return View(sponsor);
        }

        //
        // POST: /Training/Sponsor/Edit/5

        [HttpPost]
        public ActionResult Edit(Sponsor sponsor)
        {
            if (ModelState.IsValid)
            {
                db.Entry(sponsor).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "SponsorDetail", new { sponsorId=sponsor.sponsorId }); 
            }
            return View(sponsor);
        }
        public string UpdateData(Guid id, string value, int? rowId, int? columnPosition, int? columnId, string columnName)
        {
            var sponsors = db.Sponsors.ToList();
            if (columnPosition == 0 && sponsors.Any(s => s.sponsorName.ToLower().Equals(value.ToLower())))
                return "Sponsor With the name " + value + " already exists";
            var sponsor = sponsors.FirstOrDefault(s => s.sponsorId == id);
            if (sponsor == null)
            {
                return "Sponsor with id " + id + " does not exist";
            }
            switch (columnPosition)
            {
                case 0:
                    sponsor.sponsorName = value;
                    break;
                case 1:
                    sponsor.contactPerson = value;
                    break;
                default:
                    break;
            }
            db.Entry(sponsor).State = EntityState.Modified;
            db.SaveChanges();
            return value;
        }

        //
        // GET: /Training/Sponsor/Delete/5
 
        public ActionResult Delete(Guid sponsorId)
        {
            Sponsor sponsor = db.Sponsors.Find(sponsorId);
            return View(sponsor);
        }

        //
        // POST: /Training/Sponsor/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid sponsorId)
        {
            Sponsor sponsor = db.Sponsors.Find(sponsorId);
            db.Sponsors.Remove(sponsor);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
        public string DeleteData(Guid id)
        {
            try
            {
                Sponsor sponsor = db.Sponsors.Find(id);
                if (sponsor == null)
                    return "Course Attribute Cannot be found";
                db.Sponsors.Remove(sponsor);
                db.SaveChanges();
                return "Ok";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}