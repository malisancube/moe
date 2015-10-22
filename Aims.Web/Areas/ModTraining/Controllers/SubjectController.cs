namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;

    public class SubjectController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/Subject/

        public ViewResult Index()
        {
            return View(db.Subjects.ToList());
        }

        //
        // GET: /Training/Subject/Details/5

        public ViewResult Details(Guid id)
        {
            var subject = db.Subjects.Find(id);
            return View(subject);
        }

        //
        // GET: /Training/Subject/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /Training/Subject/Create

        [HttpPost]
        public ActionResult Create(Subject subject)
        {
            if (ModelState.IsValid)
            {
                subject.subjectId = Guid.NewGuid();
                db.Subjects.Add(subject);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(subject);
        }

        //
        // GET: /Training/Subject/Edit/5

        public ActionResult Edit(Guid id)
        {
            var subject = db.Subjects.Find(id);
            return View(subject);
        }

        //
        // POST: /Training/Subject/Edit/5

        [HttpPost]
        public ActionResult Edit(Subject subject)
        {
            if (ModelState.IsValid)
            {
                db.Entry(subject).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(subject);
        }

        //
        // GET: /Training/Subject/Delete/5

        public ActionResult Delete(Guid id)
        {
            var subject = db.Subjects.Find(id);
            return View(subject);
        }

        //
        // POST: /Training/Subject/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var subject = db.Subjects.Find(id);
            db.Subjects.Remove(subject);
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