using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModTraining.ViewModels;
using Aims.Models;

namespace Aims.Areas.ModTraining.Controllers
{
    public class SponsorDetailController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        //
        // GET: /Training/SponsorDetail/

        public ActionResult Index(Guid sponsorId)
        {
            SponsorDetail sd = new SponsorDetail();
            sd.sponsor = sd.getSponsorById(sponsorId);
            sd.sponsorAttributes = sd.getAttributeById(sponsorId);
            sd.sponsorAddress = sd.getAddressById(sponsorId);
            sd.sponsoredStudents = sd.getSponsoredStudents(sponsorId);
            return View(sd);
        }

        //
        // GET: /Training/SponsorDetail/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /Training/SponsorDetail/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /Training/SponsorDetail/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
        
        //
        // GET: /Training/SponsorDetail/Edit/5
 
        public ActionResult Edit(Guid sponsorId)
        {
            SponsorDetail sd = new SponsorDetail();
            sd.sponsor = sd.getSponsorById(sponsorId);
            sd.sponsorAttributes = sd.getAttributeById(sponsorId);
            sd.sponsorAddress = sd.getAddressById(sponsorId);
            sd.sponsoredStudents = sd.getSponsoredStudents(sponsorId);
            ViewBag.contactTypeId = new SelectList(db.ContactTypes.OrderBy(c => c.contactTypeName), "contactTypeId", "contactTypeName");
            ViewBag.sponsorAttributeTypeId = new SelectList(db.SponsorAttributeTypes.OrderBy(s => s.attributeTyepeName), "sponsorAttributeTypeId", "attributeTyepeName");
            return View(sd);
        }

        //
        // POST: /Training/SponsorDetail/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here
 
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /Training/SponsorDetail/Delete/5
 
        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /Training/SponsorDetail/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here
 
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
