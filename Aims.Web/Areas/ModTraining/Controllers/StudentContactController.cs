namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;

    public class StudentContactController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/StudentContact/

        public ViewResult Index()
        {
            var studentcontacts = db.StudentContacts.Include(s => s.Students).Include(s => s.ContactTypes);
            return View(studentcontacts.ToList());
        }

        //
        // GET: /Training/StudentContact/Details/5

        public ViewResult Details(Guid id)
        {
            var studentcontact = db.StudentContacts.Find(id);
            return View(studentcontact);
        }

        //
        // GET: /Training/StudentContact/Create

        public ActionResult Create()
        {
            ViewBag.studentId = new SelectList(db.Students, "studentId", "lastName");
            ViewBag.contactTypeId = new SelectList(db.ContactTypes, "contactTypeId", "contactTypeName");

            return View();
        }

        //
        // POST: /Training/StudentContact/Create

        [HttpPost]
        public ActionResult Create(StudentContact studentcontact)
        {
            if (ModelState.IsValid)
            {
                studentcontact.studentContactId = Guid.NewGuid();
                db.StudentContacts.Add(studentcontact);
                db.SaveChanges();
                return RedirectToAction("Edit", "StudentDetail", new {studentcontact.studentId});
            }

            ViewBag.studentId = new SelectList(db.Students, "studentId", "lastName", studentcontact.studentId);
            ViewBag.contactTypeId = new SelectList(db.ContactTypes, "contactTypeId", "contactTypeName",
                studentcontact.contactTypeId);
            return View(studentcontact);
        }

        //
        // GET: /Training/StudentContact/Edit/5

        public ActionResult Edit(Guid id)
        {
            var studentcontact = db.StudentContacts.Find(id);
            ViewBag.studentId = new SelectList(db.Students, "studentId", "lastName", studentcontact.studentId);
            ViewBag.contactTypeId = new SelectList(db.ContactTypes, "contactTypeId", "contactTypeName",
                studentcontact.contactTypeId);
            return View(studentcontact);
        }

        //
        // POST: /Training/StudentContact/Edit/5

        [HttpPost]
        public ActionResult Edit(StudentContact studentcontact)
        {
            if (ModelState.IsValid)
            {
                db.Entry(studentcontact).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.studentId = new SelectList(db.Students, "studentId", "lastName", studentcontact.studentId);
            ViewBag.contactTypeId = new SelectList(db.ContactTypes, "contactTypeId", "contactTypeName",
                studentcontact.contactTypeId);
            return View(studentcontact);
        }

        //
        // GET: /Training/StudentContact/Delete/5

        public ActionResult Delete(Guid id)
        {
            var studentcontact = db.StudentContacts.Find(id);
            return View(studentcontact);
        }

        //
        // POST: /Training/StudentContact/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var studentcontact = db.StudentContacts.Find(id);
            db.StudentContacts.Remove(studentcontact);
            db.SaveChanges();
            return RedirectToAction("Edit", "StudentDetail", new {studentcontact.studentId});
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}