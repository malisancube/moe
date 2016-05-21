using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModTraining.Models;
using Aims.Models;
using System.Reflection;

namespace Aims.Areas.ModTraining.Controllers
{ 
    public class CoursePartnerController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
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
            CoursePartner coursepartner = db.CoursePartners.Find(id);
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
                string name = db.CoursePartners.Where(cp => cp.partnerId == coursepartner.partnerId && cp.courseId == coursepartner.courseId).Select(cp => cp.Partners.partnerName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Partner with name [" + name + "] for this course exists";
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = coursepartner.courseId }); 
                }
                else
                {
                    coursepartner.coursePartnerId = Guid.NewGuid();
                    db.CoursePartners.Add(coursepartner);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), coursepartner.coursePartnerId);
                    TempData["SuccessMessage"] = "Success!! Course Partner Added Successfully";
                    return RedirectToAction("Edit", "CourseDetail", new { courseId = coursepartner.courseId });  
                }
                
            }

            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", coursepartner.courseId);
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", coursepartner.partnerId);
            return View(coursepartner);
        }
        
        //
        // GET: /Training/CoursePartner/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            CoursePartner coursepartner = db.CoursePartners.Find(id);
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
                al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), coursepartner.coursePartnerId);
                return RedirectToAction("Edit", "CourseDetail", new { courseId = coursepartner.courseId });
            }
            ViewBag.courseId = new SelectList(db.Courses, "courseId", "courseName", coursepartner.courseId);
            ViewBag.partnerId = new SelectList(db.Partners, "partnerId", "partnerName", coursepartner.partnerId);
            return View(coursepartner);
        }

        //
        // GET: /Training/CoursePartner/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            CoursePartner coursepartner = db.CoursePartners.Find(id);
            return View(coursepartner);
        }

        //
        // POST: /Training/CoursePartner/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            CoursePartner coursepartner = db.CoursePartners.Find(id);
            db.CoursePartners.Remove(coursepartner);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), coursepartner.coursePartnerId);
            TempData["SuccessMessage"] = "Success!! Course Partner Deleted Successfully";
            return RedirectToAction("Edit", "CourseDetail", new { courseId = coursepartner.courseId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}