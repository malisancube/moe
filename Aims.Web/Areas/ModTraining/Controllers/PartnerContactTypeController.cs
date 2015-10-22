namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;

    public class PartnerContactTypeController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/PartnerContactType/

        public ViewResult Index()
        {
            return View(db.PartnerContactTypes.ToList());
        }

        //
        // GET: /Training/PartnerContactType/Details/5

        public ViewResult Details(Guid id)
        {
            var partnercontacttype = db.PartnerContactTypes.Find(id);
            return View(partnercontacttype);
        }

        //
        // GET: /Training/PartnerContactType/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /Training/PartnerContactType/Create

        [HttpPost]
        public ActionResult Create(PartnerContactType partnercontacttype)
        {
            if (ModelState.IsValid)
            {
                partnercontacttype.partnerContactTypeId = Guid.NewGuid();
                db.PartnerContactTypes.Add(partnercontacttype);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(partnercontacttype);
        }

        //
        // GET: /Training/PartnerContactType/Edit/5

        public ActionResult Edit(Guid id)
        {
            var partnercontacttype = db.PartnerContactTypes.Find(id);
            return View(partnercontacttype);
        }

        //
        // POST: /Training/PartnerContactType/Edit/5

        [HttpPost]
        public ActionResult Edit(PartnerContactType partnercontacttype)
        {
            if (ModelState.IsValid)
            {
                db.Entry(partnercontacttype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(partnercontacttype);
        }

        //
        // GET: /Training/PartnerContactType/Delete/5

        public ActionResult Delete(Guid id)
        {
            var partnercontacttype = db.PartnerContactTypes.Find(id);
            return View(partnercontacttype);
        }

        //
        // POST: /Training/PartnerContactType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var partnercontacttype = db.PartnerContactTypes.Find(id);
            db.PartnerContactTypes.Remove(partnercontacttype);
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