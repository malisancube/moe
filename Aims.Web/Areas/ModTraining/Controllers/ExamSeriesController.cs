namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;

    public class ExamSeriesController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/ExamSeries/

        public ViewResult Index()
        {
            return View(db.ExamSeries.ToList());
        }

        //
        // GET: /Training/ExamSeries/Details/5

        public ViewResult Details(Guid id)
        {
            var examseries = db.ExamSeries.Find(id);
            return View(examseries);
        }

        //
        // GET: /Training/ExamSeries/Create

        public ActionResult Create()
        {
            ViewBag.examId = new SelectList(db.Exams, "examId", "examName");
            return View();
        }

        //
        // POST: /Training/ExamSeries/Create

        [HttpPost]
        public ActionResult Create(ExamSeries examseries)
        {
            if (ModelState.IsValid)
            {
                examseries.examSeriesId = Guid.NewGuid();
                db.ExamSeries.Add(examseries);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(examseries);
        }

        //
        // GET: /Training/ExamSeries/Edit/5

        public ActionResult Edit(Guid id)
        {
            var examseries = db.ExamSeries.Find(id);
            return View(examseries);
        }

        //
        // POST: /Training/ExamSeries/Edit/5

        [HttpPost]
        public ActionResult Edit(ExamSeries examseries)
        {
            if (ModelState.IsValid)
            {
                db.Entry(examseries).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(examseries);
        }

        //
        // GET: /Training/ExamSeries/Delete/5

        public ActionResult Delete(Guid id)
        {
            var examseries = db.ExamSeries.Find(id);
            return View(examseries);
        }

        //
        // POST: /Training/ExamSeries/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var examseries = db.ExamSeries.Find(id);
            db.ExamSeries.Remove(examseries);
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