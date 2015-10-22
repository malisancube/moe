namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;

    public class SponsorAddressController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/SponsorAddress/

        public ViewResult Index()
        {
            var sponsoraddresses = db.SponsorAddresses.Include(s => s.ContactTypes).Include(s => s.Sponsors);
            return View(sponsoraddresses.ToList());
        }

        //
        // GET: /Training/SponsorAddress/Details/5

        public ViewResult Details(Guid id)
        {
            var sponsoraddress = db.SponsorAddresses.Find(id);
            return View(sponsoraddress);
        }

        //
        // GET: /Training/SponsorAddress/Create

        public ActionResult Create()
        {
            ViewBag.sponsorAddressTypeId = new SelectList(db.SponsorAddressTypes, "sponsorAddressTypeId",
                "addressTypeName");
            return View();
        }

        //
        // POST: /Training/SponsorAddress/Create

        [HttpPost]
        public ActionResult Create(SponsorAddress sponsoraddress)
        {
            if (ModelState.IsValid)
            {
                sponsoraddress.sponsorAddressId = Guid.NewGuid();
                db.SponsorAddresses.Add(sponsoraddress);
                db.SaveChanges();
                return RedirectToAction("Edit", "SponsorDetail", new {sponsoraddress.sponsorId});
            }


            return View(sponsoraddress);
        }

        //
        // GET: /Training/SponsorAddress/Edit/5

        public ActionResult Edit(Guid id)
        {
            var sponsoraddress = db.SponsorAddresses.Find(id);

            return View(sponsoraddress);
        }

        //
        // POST: /Training/SponsorAddress/Edit/5

        [HttpPost]
        public ActionResult Edit(SponsorAddress sponsoraddress)
        {
            if (ModelState.IsValid)
            {
                db.Entry(sponsoraddress).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "SponsorDetail", new {sponsoraddress.sponsorId});
            }

            return View(sponsoraddress);
        }

        //
        // GET: /Training/SponsorAddress/Delete/5

        public ActionResult Delete(Guid id)
        {
            var sponsoraddress = db.SponsorAddresses.Find(id);
            return View(sponsoraddress);
        }

        //
        // POST: /Training/SponsorAddress/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var sponsoraddress = db.SponsorAddresses.Find(id);
            db.SponsorAddresses.Remove(sponsoraddress);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}