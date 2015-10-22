namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;

    public class PartnerAttributeController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModTraining/PartnerAttribute/

        public ActionResult Index()
        {
            var partnerattributes = db.PartnerAttributes.Include(p => p.Partners).Include(p => p.PartnerAttributeTypes);
            return View(partnerattributes.ToList());
        }

        //
        // GET: /ModTraining/PartnerAttribute/Details/5

        public ActionResult Details(Guid id)
        {
            var partnerattribute = db.PartnerAttributes.Find(id);
            if (partnerattribute == null)
            {
                return HttpNotFound();
            }
            return View(partnerattribute);
        }

        //
        // GET: /ModTraining/PartnerAttribute/Create

        public ActionResult Create()
        {
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName");
            ViewBag.partnerAttributeTypeId = new SelectList(db.PartnerAttributeTypes, "partnerAttributeTypeId",
                "attributeName");
            return View();
        }

        //
        // POST: /ModTraining/PartnerAttribute/Create

        [HttpPost]
        public ActionResult Create(PartnerAttribute partnerattribute)
        {
            if (ModelState.IsValid)
            {
                partnerattribute.partnerAttributeId = Guid.NewGuid();
                db.PartnerAttributes.Add(partnerattribute);
                db.SaveChanges();
                return RedirectToAction("Edit", "PartnerDetail", new {partnerattribute.partnerId});
            }

            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", partnerattribute.partnerId);
            ViewBag.partnerAttributeTypeId = new SelectList(db.PartnerAttributeTypes, "partnerAttributeTypeId",
                "attributeName", partnerattribute.partnerAttributeTypeId);
            return View(partnerattribute);
        }

        //
        // GET: /ModTraining/PartnerAttribute/Edit/5

        public ActionResult Edit(Guid id)
        {
            var partnerattribute = db.PartnerAttributes.Find(id);
            if (partnerattribute == null)
            {
                return HttpNotFound();
            }
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", partnerattribute.partnerId);
            ViewBag.partnerAttributeTypeId = new SelectList(db.PartnerAttributeTypes, "partnerAttributeTypeId",
                "attributeName", partnerattribute.partnerAttributeTypeId);
            return View(partnerattribute);
        }

        //
        // POST: /ModTraining/PartnerAttribute/Edit/5

        [HttpPost]
        public ActionResult Edit(PartnerAttribute partnerattribute)
        {
            if (ModelState.IsValid)
            {
                db.Entry(partnerattribute).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "PartnerDetail", new {partnerattribute.partnerId});
            }
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", partnerattribute.partnerId);
            ViewBag.partnerAttributeTypeId = new SelectList(db.PartnerAttributeTypes, "partnerAttributeTypeId",
                "attributeName", partnerattribute.partnerAttributeTypeId);
            return View(partnerattribute);
        }

        //
        // GET: /ModTraining/PartnerAttribute/Delete/5

        public ActionResult Delete(Guid id)
        {
            var partnerattribute = db.PartnerAttributes.Find(id);
            if (partnerattribute == null)
            {
                return HttpNotFound();
            }
            return View(partnerattribute);
        }

        //
        // POST: /ModTraining/PartnerAttribute/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var partnerattribute = db.PartnerAttributes.Find(id);
            db.PartnerAttributes.Remove(partnerattribute);
            db.SaveChanges();
            return RedirectToAction("Edit", "PartnerDetail", new {partnerattribute.partnerId});
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}