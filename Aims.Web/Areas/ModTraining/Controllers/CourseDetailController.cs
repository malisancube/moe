namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using ViewModel;
    using ViewModels;

    public class CourseDetailController : Controller
    {
        //
        // GET: /Training/CourseDetail/
        private readonly AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private readonly UserManager usermanager = new UserManager();

        public ActionResult Index(Guid courseId)
        {
            var cd = new CourseDetail();
            cd.course = cd.getCourseById(courseId);
            cd.courseAttributes = cd.getCourseAttributesById(courseId);
            cd.courseUnitType = cd.getcourseUnitType();
            cd.courseUnits = cd.getCourseUnitsById(courseId);
            cd.courseIntakes = cd.getCourseIntakeById(courseId);
            cd.courseExams = cd.getCourseExamsById(courseId);
            cd.coursePartners = cd.getCoursePartnerById(courseId);
            cd.courseUnitIntakes = cd.getUnitIntakesById(courseId);
            ViewBag.courseUnitTypeId = new SelectList(db.CourseUnitTypes, "courseUnitTypeId", "courseUnitTypeName");
            ViewBag.courseAttributeTypeId = new SelectList(db.CourseAttributeTypes, "courseAttributeTypeId",
                "attributeName");
            ViewBag.examId = new SelectList(db.Exams, "examId", "examName");
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName");
            ViewBag.unitId = new SelectList(db.Units, "unitId", ",unitName");
            return View(cd);
        }

        //
        // GET: /Training/CourseDetail/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /Training/CourseDetail/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /Training/CourseDetail/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /Training/CourseDetail/Edit/5

        public ActionResult Edit(Guid courseId)
        {
            bool authorised = usermanager.authorizeCourseAdmin(HttpContext.User.Identity.Name, "Edit", courseId);
            if (authorised)
            {
                var cd = new CourseDetail();
                cd.course = cd.getCourseById(courseId);
                cd.courseAttributes = cd.getCourseAttributesById(courseId);
                cd.courseUnits = cd.getCourseUnitsById(courseId);
                cd.courseIntakes = cd.getCourseIntakeById(courseId);
                cd.exams = cd.getExams();
                cd.courseAttributeTypes = cd.getCourseAttributeType();
                cd.partners = cd.getPartners();
                cd.courseUnitType = cd.getcourseUnitType();
                cd.courseExams = cd.getCourseExamsById(courseId);
                cd.coursePartners = cd.getCoursePartnerById(courseId);
                cd.courseUnitIntakes = cd.getUnitIntakesById(courseId);
                ViewBag.courseUnitTypeId = new SelectList(db.CourseUnitTypes, "courseUnitTypeId", "courseUnitTypeName");
                ViewBag.courseAttributeTypeId = new SelectList(db.CourseAttributeTypes, "courseAttributeTypeId",
                    "attributeName");
                ViewBag.examId = new SelectList(db.Exams, "examId", "examName");
                ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName");
                ViewBag.unitId = new SelectList(db.Units, "unitId", "unitName");
                ViewBag.courseUnitId =
                    new SelectList(db.CourseUnits.Where(c => c.courseId == courseId).Select(c => c.Units), "unitId",
                        "unitName");
                ViewBag.courseIntakeId =
                    new SelectList(db.CourseIntakes.Where(cu => cu.closed == false && cu.courseId == courseId),
                        "courseIntakeId", "courseIntakeName");
                return View(cd);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";

            return View();
        }


        //
        // POST: /Training/CourseDetail/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /Training/CourseDetail/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /Training/CourseDetail/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}