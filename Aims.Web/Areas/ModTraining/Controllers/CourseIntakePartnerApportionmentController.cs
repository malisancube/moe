using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModTraining.Models;
using Aims.Models;

namespace Aims.Areas.ModTraining.Controllers
{
    public class CourseIntakePartnerApportionmentController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();

        //
        // GET: /ModTraining/CourseIntakePartnerApportionment/

        public ActionResult Index()
        {
            var courseintakepartnerapportionments = db.CourseIntakePartnerApportionments.Include(c => c.Partners).Include(c=>c.CourseIntakes);
            return View(courseintakepartnerapportionments.ToList());
        }

        //
        // GET: /ModTraining/CourseIntakePartnerApportionment/Details/5

        public ActionResult Details(Guid id)
        {
            CourseIntakePartnerApportionment courseintakepartnerapportionment = db.CourseIntakePartnerApportionments.Find(id);
            if (courseintakepartnerapportionment == null)
            {
                return HttpNotFound();
            }
            return View(courseintakepartnerapportionment);
        }

        //
        // GET: /ModTraining/CourseIntakePartnerApportionment/Create

        public ActionResult Create()
        {
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName");
            return View();
        }

        //
        // POST: /ModTraining/CourseIntakePartnerApportionment/Create

        [HttpPost]
        public ActionResult Create(CourseIntakePartnerApportionment courseintakepartnerapportionment)
        {
            if (ModelState.IsValid)
            {
                var app = db.CourseIntakePartnerApportionments.Where(c => c.partnerId == courseintakepartnerapportionment.partnerId && c.courseIntakeId == courseintakepartnerapportionment.courseIntakeId).ToList();
                //if (app != null)
                //{
                //    TempData["FailMessage"] = "You have already specified apportionment for this intake";
                //    return RedirectToAction("Edit", "PartnerDetail", new { partnerId = courseintakepartnerapportionment.partnerId });
                //}
                //else
                //{
                    courseintakepartnerapportionment.courseIntakePartnerApportionmentId = Guid.NewGuid();
                    db.CourseIntakePartnerApportionments.Add(courseintakepartnerapportionment);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Course Partner Apportionment Added";
                    return RedirectToAction("Edit", "PartnerDetail", new { partnerId = courseintakepartnerapportionment.partnerId });
               // }
                
            }

            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", courseintakepartnerapportionment.partnerId);
            return View(courseintakepartnerapportionment);
        }

        //
        // GET: /ModTraining/CourseIntakePartnerApportionment/Edit/5

        public ActionResult Edit(Guid id )
        {
            CourseIntakePartnerApportionment courseintakepartnerapportionment = db.CourseIntakePartnerApportionments.Find(id);
            if (courseintakepartnerapportionment == null)
            {
                return HttpNotFound();
            }
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", courseintakepartnerapportionment.partnerId);
            return View(courseintakepartnerapportionment);
        }

        //
        // POST: /ModTraining/CourseIntakePartnerApportionment/Edit/5

        [HttpPost]
        public ActionResult Edit(CourseIntakePartnerApportionment courseintakepartnerapportionment)
        {
            if (ModelState.IsValid)
            {
                db.Entry(courseintakepartnerapportionment).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "PartnerDetail", new { partnerId = courseintakepartnerapportionment.partnerId });
            }
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", courseintakepartnerapportionment.partnerId);
            return View(courseintakepartnerapportionment);
        }

        //
        // GET: /ModTraining/CourseIntakePartnerApportionment/Delete/5

        public ActionResult Delete(Guid id)
        {
            CourseIntakePartnerApportionment courseintakepartnerapportionment = db.CourseIntakePartnerApportionments.Find(id);
            if (courseintakepartnerapportionment == null)
            {
                return HttpNotFound();
            }
            return View(courseintakepartnerapportionment);
        }

        //
        // POST: /ModTraining/CourseIntakePartnerApportionment/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            CourseIntakePartnerApportionment courseintakepartnerapportionment = db.CourseIntakePartnerApportionments.Find(id);
            db.CourseIntakePartnerApportionments.Remove(courseintakepartnerapportionment);
            db.SaveChanges();
            return RedirectToAction("Edit", "PartnerDetail", new { partnerId = courseintakepartnerapportionment.partnerId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}