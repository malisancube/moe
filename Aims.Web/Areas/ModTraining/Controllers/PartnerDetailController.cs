namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;
    using ViewModels;

    public class PartnerDetailController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        //
        // GET: /Training/PartnerDetail/

        public ActionResult Index(Guid partnerId)
        {
            var pd = new PartnerDetail();
            pd.partner = pd.getPartnerById(partnerId);
            pd.partnerAttributes = pd.getPartnerAttributeById(partnerId);
            pd.partnerContacts = pd.getPartnerContactById(partnerId);
            pd.partnerApportionments = pd.getPartnerApportionmentById(partnerId);
            pd.coursePartnerApportionment = pd.getCourseIntakePartnerApportionmentById(partnerId);
            return View(pd);
        }

        //
        // GET: /Training/PartnerDetail/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /Training/PartnerDetail/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /Training/PartnerDetail/Create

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
        // GET: /Training/PartnerDetail/Edit/5

        public ActionResult Edit(Guid partnerId)
        {
            var pd = new PartnerDetail();
            pd.partner = pd.getPartnerById(partnerId);
            pd.partnerAttributes = pd.getPartnerAttributeById(partnerId);
            pd.partnerContacts = pd.getPartnerContactById(partnerId);
            pd.partnerAttributeType = pd.getPartnerAttributeType();
            pd.partnerApportionments = pd.getPartnerApportionmentById(partnerId);
            pd.coursePartnerApportionment = pd.getCourseIntakePartnerApportionmentById(partnerId);
            ViewBag.contactTypeId = new SelectList(db.ContactTypes.OrderBy(c => c.contactTypeName), "contactTypeId",
                "contactTypeName");
            ViewBag.partnerAttributeTypeId = new SelectList(db.PartnerAttributeTypes.OrderBy(p => p.attributeName),
                "partnerAttributeTypeId", "attributeName");
            var partnerCourseList =
                db.CoursePartners.Where(c => c.partnerId == partnerId).Select(c => c.Courses).ToList();
            var courseIntakeList = new List<CourseIntake>();
            foreach (var intake in partnerCourseList)
            {
                var ci = db.CourseIntakes.Where(c => c.courseId == intake.courseId && c.closed == false).ToList();
                courseIntakeList.AddRange(ci);
            }
            ViewBag.courseIntakeId = new SelectList(courseIntakeList, "courseIntakeId", "courseIntakeName");
            return View(pd);
        }

        //
        // POST: /Training/PartnerDetail/Edit/5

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
        // GET: /Training/PartnerDetail/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /Training/PartnerDetail/Delete/5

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