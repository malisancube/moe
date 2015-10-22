namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;

    public class PartnerContactController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModTraining/PartnerContact/

        public ActionResult Index()
        {
            var partnercontacts = db.PartnerContacts.Include(p => p.Partners).Include(p => p.ContactTypes);
            return View(partnercontacts.ToList());
        }

        //
        // GET: /ModTraining/PartnerContact/Details/5

        public ActionResult Details(Guid id)
        {
            var partnercontact = db.PartnerContacts.Find(id);
            if (partnercontact == null)
            {
                return HttpNotFound();
            }
            return View(partnercontact);
        }

        //
        // GET: /ModTraining/PartnerContact/Create

        public ActionResult Create()
        {
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName");
            ViewBag.contactTypeId = new SelectList(db.ContactTypes, "contactTypeId", "contactTypeName");
            return View();
        }

        //
        // POST: /ModTraining/PartnerContact/Create

        [HttpPost]
        public ActionResult Create(PartnerContact partnercontact)
        {
            if (ModelState.IsValid)
            {
                partnercontact.partnerContactId = Guid.NewGuid();
                db.PartnerContacts.Add(partnercontact);
                db.SaveChanges();
                return RedirectToAction("Edit", "PartnerDetail", new {partnercontact.partnerId});
            }

            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", partnercontact.partnerId);
            ViewBag.contactTypeId = new SelectList(db.ContactTypes, "contactTypeId", "contactTypeName",
                partnercontact.contactTypeId);
            return View(partnercontact);
        }

        //
        // GET: /ModTraining/PartnerContact/Edit/5

        public ActionResult Edit(Guid id)
        {
            var partnercontact = db.PartnerContacts.Find(id);
            if (partnercontact == null)
            {
                return HttpNotFound();
            }
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", partnercontact.partnerId);
            ViewBag.contactTypeId = new SelectList(db.ContactTypes, "contactTypeId", "contactTypeName",
                partnercontact.contactTypeId);
            return View(partnercontact);
        }

        //
        // POST: /ModTraining/PartnerContact/Edit/5

        [HttpPost]
        public ActionResult Edit(PartnerContact partnercontact)
        {
            if (ModelState.IsValid)
            {
                db.Entry(partnercontact).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "PartnerDetail", new {partnercontact.partnerId});
            }
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", partnercontact.partnerId);
            ViewBag.contactTypeId = new SelectList(db.ContactTypes, "contactTypeId", "contactTypeName",
                partnercontact.contactTypeId);
            return View(partnercontact);
        }

        //
        // GET: /ModTraining/PartnerContact/Delete/5

        public ActionResult Delete(Guid id)
        {
            var partnercontact = db.PartnerContacts.Find(id);
            if (partnercontact == null)
            {
                return HttpNotFound();
            }
            return View(partnercontact);
        }

        //
        // POST: /ModTraining/PartnerContact/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var partnercontact = db.PartnerContacts.Find(id);
            db.PartnerContacts.Remove(partnercontact);
            db.SaveChanges();
            return RedirectToAction("Edit", "PartnerDetail", new {partnercontact.partnerId});
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}