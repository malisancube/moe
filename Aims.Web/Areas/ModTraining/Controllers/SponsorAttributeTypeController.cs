namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;

    public class SponsorAttributeTypeController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModTraining/SponsorAttributeType/

        public ActionResult Index()
        {
            return View(db.SponsorAttributeTypes.ToList());
        }

        //
        // GET: /ModTraining/SponsorAttributeType/Details/5

        public ActionResult Details(Guid id)
        {
            var sponsorattributetype = db.SponsorAttributeTypes.Find(id);
            if (sponsorattributetype == null)
            {
                return HttpNotFound();
            }
            return View(sponsorattributetype);
        }

        //
        // GET: /ModTraining/SponsorAttributeType/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModTraining/SponsorAttributeType/Create

        [HttpPost]
        public ActionResult Create(SponsorAttributeType sponsorattributetype)
        {
            if (ModelState.IsValid)
            {
                var name =
                    db.SponsorAttributeTypes.Where(s => s.attributeTyepeName == sponsorattributetype.attributeTyepeName)
                        .Select(s => s.attributeTyepeName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Sponsor Attribute Type [" + name + "] exists";
                    return View("Create");
                }
                sponsorattributetype.sponsorAttributeTypeId = Guid.NewGuid();
                db.SponsorAttributeTypes.Add(sponsorattributetype);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(sponsorattributetype);
        }

        //
        // GET: /ModTraining/SponsorAttributeType/Edit/5

        public ActionResult Edit(Guid id)
        {
            var sponsorattributetype = db.SponsorAttributeTypes.Find(id);
            if (sponsorattributetype == null)
            {
                return HttpNotFound();
            }
            return View(sponsorattributetype);
        }

        //
        // POST: /ModTraining/SponsorAttributeType/Edit/5

        [HttpPost]
        public ActionResult Edit(SponsorAttributeType sponsorattributetype)
        {
            if (ModelState.IsValid)
            {
                var name =
                    db.SponsorAttributeTypes.Where(
                        s =>
                            s.attributeTyepeName == sponsorattributetype.attributeTyepeName &&
                            s.sponsorAttributeTypeId != sponsorattributetype.sponsorAttributeTypeId)
                        .Select(s => s.attributeTyepeName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Sponsor Attribute Type [" + name + "] exists";
                    return View("Create");
                }
                db.Entry(sponsorattributetype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(sponsorattributetype);
        }

        //
        // GET: /ModTraining/SponsorAttributeType/Delete/5

        public ActionResult Delete(Guid id)
        {
            var sponsorattributetype = db.SponsorAttributeTypes.Find(id);
            if (sponsorattributetype == null)
            {
                return HttpNotFound();
            }
            return View(sponsorattributetype);
        }

        //
        // POST: /ModTraining/SponsorAttributeType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var sponsorattributetype = db.SponsorAttributeTypes.Find(id);
            db.SponsorAttributeTypes.Remove(sponsorattributetype);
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