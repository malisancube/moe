namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;
    using ViewModel;

    public class CourseTypeController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly ActivityLog al = new ActivityLog();
        private readonly UserManager usermanager = new UserManager();
        //
        // GET: /Training/CourseType/

        public ViewResult Index()
        {
            return View(db.CourseTypes.ToList());
        }

        //
        // GET: /Training/CourseType/Details/5

        public ViewResult Details(Guid id)
        {
            var coursetype = db.CourseTypes.Find(id);
            return View(coursetype);
        }

        //
        // GET: /Training/CourseType/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised)
            {
                return View();
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this item";
            return View();
        }

        //
        // POST: /Training/CourseType/Create

        [HttpPost]
        public ActionResult Create(CourseType coursetype)
        {
            if (ModelState.IsValid)
            {
                var name =
                    db.CourseTypes.Where(c => c.courseTypeName == coursetype.courseTypeName)
                        .Select(c => c.courseTypeName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Type [" + name + "] Exists";
                    return View("Create");
                }
                coursetype.courseTypeId = Guid.NewGuid();
                db.CourseTypes.Add(coursetype);
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    coursetype.courseTypeId);
                return RedirectToAction("Index");
            }

            return View(coursetype);
        }

        //
        // GET: /Training/CourseType/Edit/5

        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised)
            {
                var coursetype = db.CourseTypes.Find(id);
                return View(coursetype);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this item";
            return View();
        }

        //
        // POST: /Training/CourseType/Edit/5

        [HttpPost]
        public ActionResult Edit(CourseType coursetype)
        {
            if (ModelState.IsValid)
            {
                var name =
                    db.CourseTypes.Where(
                        c => c.courseTypeName == coursetype.courseTypeName && c.courseTypeId != coursetype.courseTypeId)
                        .Select(c => c.courseTypeName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Type [" + name + "] Exists";
                    return View("Create");
                }
                db.Entry(coursetype).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    coursetype.courseTypeId);
                return RedirectToAction("Index");
            }
            return View(coursetype);
        }

        //
        // GET: /Training/CourseType/Delete/5

        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised)
            {
                var coursetype = db.CourseTypes.Find(id);
                return View(coursetype);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this item";
            return View();
        }

        //
        // POST: /Training/CourseType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var coursetype = db.CourseTypes.Find(id);
            db.CourseTypes.Remove(coursetype);
            db.SaveChanges();
            al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                coursetype.courseTypeId);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}