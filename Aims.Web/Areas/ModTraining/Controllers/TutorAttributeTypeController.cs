namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;

    public class TutorAttributeTypeController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();

        //
        // GET: /Training/TutorAttributeType/

        public ViewResult Index()
        {
            return View(db.TutorAttributeTypes.ToList());
        }

        //
        // GET: /Training/TutorAttributeType/Details/5

        public ViewResult Details(Guid id)
        {
            var tutorattributetype = db.TutorAttributeTypes.Find(id);
            return View(tutorattributetype);
        }

        //
        // GET: /Training/TutorAttributeType/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /Training/TutorAttributeType/Create

        [HttpPost]
        public ActionResult Create(TutorAttributeType tutorattributetype)
        {
            if (ModelState.IsValid)
            {
                tutorattributetype.tutorAttributeTypeId = Guid.NewGuid();
                db.TutorAttributeTypes.Add(tutorattributetype);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(tutorattributetype);
        }

        //
        // GET: /Training/TutorAttributeType/Edit/5

        public ActionResult Edit(Guid id)
        {
            var tutorattributetype = db.TutorAttributeTypes.Find(id);
            return View(tutorattributetype);
        }

        //
        // POST: /Training/TutorAttributeType/Edit/5

        [HttpPost]
        public ActionResult Edit(TutorAttributeType tutorattributetype)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tutorattributetype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tutorattributetype);
        }

        //
        // GET: /Training/TutorAttributeType/Delete/5

        public ActionResult Delete(Guid id)
        {
            var tutorattributetype = db.TutorAttributeTypes.Find(id);
            return View(tutorattributetype);
        }

        //
        // POST: /Training/TutorAttributeType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var tutorattributetype = db.TutorAttributeTypes.Find(id);
            db.TutorAttributeTypes.Remove(tutorattributetype);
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