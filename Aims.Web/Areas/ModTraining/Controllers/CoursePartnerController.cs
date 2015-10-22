namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;

    public class CoursePartnerController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly ActivityLog al = new ActivityLog();
        //
        // GET: /Training/CoursePartner/

        public ViewResult Index()
        {
            var coursepartners = db.CoursePartners.Include(c => c.Courses).Include(c => c.Partners);
            return View(coursepartners.ToList());
        }

        //
        // GET: /Training/CoursePartner/Details/5

        public ViewResult Details(Guid id)
        {
            var coursepartner = db.CoursePartners.Find(id);
            return View(coursepartner);
        }

        //
        // GET: /Training/CoursePartner/Create

        public ActionResult Create()
        {
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName");
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName");
            return View();
        }

        //
        // POST: /Training/CoursePartner/Create

        [HttpPost]
        public ActionResult Create(CoursePartner coursepartner)
        {
            if (ModelState.IsValid)
            {
                var name =
                    db.CoursePartners.Where(
                        cp => cp.partnerId == coursepartner.partnerId && cp.courseId == coursepartner.courseId)
                        .Select(cp => cp.Partners.partnerName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Partner with name [" + name + "] for this course exists";
                    return RedirectToAction("Edit", "CourseDetail", new {coursepartner.courseId});
                }
                coursepartner.coursePartnerId = Guid.NewGuid();
                db.CoursePartners.Add(coursepartner);
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    coursepartner.coursePartnerId);
                TempData["SuccessMessage"] = "Success!! Course Partner Added Successfully";
                return RedirectToAction("Edit", "CourseDetail", new {coursepartner.courseId});
            }

            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", coursepartner.courseId);
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", coursepartner.partnerId);
            return View(coursepartner);
        }

        //
        // GET: /Training/CoursePartner/Edit/5

        public ActionResult Edit(Guid id)
        {
            var coursepartner = db.CoursePartners.Find(id);
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", coursepartner.courseId);
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", coursepartner.partnerId);
            return View(coursepartner);
        }

        //
        // POST: /Training/CoursePartner/Edit/5

        [HttpPost]
        public ActionResult Edit(CoursePartner coursepartner)
        {
            if (ModelState.IsValid)
            {
                db.Entry(coursepartner).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    coursepartner.coursePartnerId);
                return RedirectToAction("Edit", "CourseDetail", new {coursepartner.courseId});
            }
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", coursepartner.courseId);
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", coursepartner.partnerId);
            return View(coursepartner);
        }

        //
        // GET: /Training/CoursePartner/Delete/5

        public ActionResult Delete(Guid id)
        {
            var coursepartner = db.CoursePartners.Find(id);
            return View(coursepartner);
        }

        //
        // POST: /Training/CoursePartner/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var coursepartner = db.CoursePartners.Find(id);
            db.CoursePartners.Remove(coursepartner);
            db.SaveChanges();
            al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                coursepartner.coursePartnerId);
            TempData["SuccessMessage"] = "Success!! Course Partner Deleted Successfully";
            return RedirectToAction("Edit", "CourseDetail", new {coursepartner.courseId});
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}