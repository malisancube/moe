namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;

    public class SponsorAttributeController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModTraining/SponsorAttribute/

        public ActionResult Index()
        {
            var sponsorattributes = db.SponsorAttributes.Include(s => s.SponsorAttributeTypes).Include(s => s.Sponsors);
            return View(sponsorattributes.ToList());
        }

        //
        // GET: /ModTraining/SponsorAttribute/Details/5

        public ActionResult Details(Guid id)
        {
            var sponsorattribute = db.SponsorAttributes.Find(id);
            if (sponsorattribute == null)
            {
                return HttpNotFound();
            }
            return View(sponsorattribute);
        }

        //
        // GET: /ModTraining/SponsorAttribute/Create

        public ActionResult Create()
        {
            ViewBag.sponsorAttributeTypeId = new SelectList(db.SponsorAttributeTypes, "sponsorAttributeTypeId",
                "attributeTyepeName");
            ViewBag.sponsorId = new SelectList(db.Sponsors, "sponsorId", "sponsorName");
            return View();
        }

        //
        // POST: /ModTraining/SponsorAttribute/Create

        [HttpPost]
        public ActionResult Create(SponsorAttribute sponsorattribute)
        {
            if (ModelState.IsValid)
            {
                sponsorattribute.sponsorAttributeId = Guid.NewGuid();
                db.SponsorAttributes.Add(sponsorattribute);
                db.SaveChanges();
                return RedirectToAction("Edit", "SponsorDetail", new {sponsorattribute.sponsorId});
            }

            ViewBag.sponsorAttributeTypeId = new SelectList(db.SponsorAttributeTypes, "sponsorAttributeTypeId",
                "attributeTyepeName", sponsorattribute.sponsorAttributeTypeId);
            ViewBag.sponsorId = new SelectList(db.Sponsors, "sponsorId", "sponsorName", sponsorattribute.sponsorId);
            return View(sponsorattribute);
        }

        //
        // GET: /ModTraining/SponsorAttribute/Edit/5

        public ActionResult Edit(Guid id)
        {
            var sponsorattribute = db.SponsorAttributes.Find(id);
            if (sponsorattribute == null)
            {
                return HttpNotFound();
            }
            ViewBag.sponsorAttributeTypeId = new SelectList(db.SponsorAttributeTypes, "sponsorAttributeTypeId",
                "attributeTyepeName", sponsorattribute.sponsorAttributeTypeId);
            ViewBag.sponsorId = new SelectList(db.Sponsors, "sponsorId", "sponsorName", sponsorattribute.sponsorId);
            return View(sponsorattribute);
        }

        //
        // POST: /ModTraining/SponsorAttribute/Edit/5

        [HttpPost]
        public ActionResult Edit(SponsorAttribute sponsorattribute)
        {
            if (ModelState.IsValid)
            {
                db.Entry(sponsorattribute).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "SponsorDetail", new {sponsorattribute.sponsorId});
            }
            ViewBag.sponsorAttributeTypeId = new SelectList(db.SponsorAttributeTypes, "sponsorAttributeTypeId",
                "attributeTyepeName", sponsorattribute.sponsorAttributeTypeId);
            ViewBag.sponsorId = new SelectList(db.Sponsors, "sponsorId", "sponsorName", sponsorattribute.sponsorId);
            return View(sponsorattribute);
        }

        //
        // GET: /ModTraining/SponsorAttribute/Delete/5

        public ActionResult Delete(Guid id)
        {
            var sponsorattribute = db.SponsorAttributes.Find(id);
            if (sponsorattribute == null)
            {
                return HttpNotFound();
            }
            return View(sponsorattribute);
        }

        //
        // POST: /ModTraining/SponsorAttribute/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var sponsorattribute = db.SponsorAttributes.Find(id);
            db.SponsorAttributes.Remove(sponsorattribute);
            db.SaveChanges();
            return RedirectToAction("Edit", "SponsorDetail", new {sponsorattribute.sponsorId});
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}