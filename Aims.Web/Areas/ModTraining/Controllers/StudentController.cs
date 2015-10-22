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

    public class StudentController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly ActivityLog al = new ActivityLog();
        private readonly UserManager usermanager = new UserManager();
        //
        // GET: /Training/Student/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            ViewBag.authorised = authorised;
            var students = db.Students.ToList();
            return View(students);
        }


        //
        // GET: /Training/Student/Details/5

        public ViewResult Details(Guid id)
        {
            var student = db.Students.Find(id);

            return View(student);
        }

        //
        // GET: /Training/Student/Create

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
        // POST: /Training/Student/Create

        [HttpPost]
        public ActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                var name =
                    db.Students.Where(s => s.nationalId == student.nationalId)
                        .Select(s => s.nationalId)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Student with national id/passport [" + name + "] exists";
                    return View("Create");
                }
                // var n = (from i in student.Genders select i.genderName).ToString();
                student.studentId = Guid.NewGuid();
                //  student.selectedGender = n;
                db.Students.Add(student);
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    student.studentId);
                TempData["SuccessMessage"] = "Success!!  Student Added Successfully";
                return RedirectToAction("Edit", "StudentDetail", new {student.studentId});
            }

            return View(student);
        }

        //
        // GET: /Training/Student/Edit/5

        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised)
            {
                var student = db.Students.Find(id);
                return View(student);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this item";
            return View();
        }

        //
        // POST: /Training/Student/Edit/5

        [HttpPost]
        public ActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                var name =
                    db.Students.Where(s => s.nationalId == student.nationalId && s.studentId != student.studentId)
                        .Select(s => s.nationalId)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Student with national id/passport [" + name + "] exists";
                    return View("Create");
                }
                db.Entry(student).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    student.studentId);
                TempData["SuccessMessage"] = "Success!!  Student Updated Successfully";
                return RedirectToAction("Index");
            }
            return View(student);
        }

        //
        // GET: /Training/Student/Delete/5

        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised)
            {
                var student = db.Students.Find(id);
                return View(student);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this item";
            return View();
        }

        //
        // POST: /Training/Student/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var student = db.Students.Find(id);
            db.Students.Remove(student);
            db.SaveChanges();
            al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                student.studentId);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}