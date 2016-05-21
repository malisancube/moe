using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModTraining.Models;
using Aims.Models;
using Aims.ViewModel;
using System.Reflection;

namespace Aims.Areas.ModTraining.Controllers
{ 
    public class CourseTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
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
            CourseType coursetype = db.CourseTypes.Find(id);
            return View(coursetype);
        }

        //
        // GET: /Training/CourseType/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised == true)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this item";
                return View();
            }
            
        } 

        //
        // POST: /Training/CourseType/Create

        [HttpPost]
        public ActionResult Create(CourseType coursetype)
        {
            if (ModelState.IsValid)
            {
                string name = db.CourseTypes.Where(c => c.courseTypeName == coursetype.courseTypeName).Select(c => c.courseTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Type [" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    coursetype.courseTypeId = Guid.NewGuid();
                    db.CourseTypes.Add(coursetype);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), coursetype.courseTypeId);
                    return RedirectToAction("Index");  
                }
                
            }

            return View(coursetype);
        }
        
        //
        // GET: /Training/CourseType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised == true)
            {
                CourseType coursetype = db.CourseTypes.Find(id);
                return View(coursetype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this item";
                return View();
            }
            
        }

        //
        // POST: /Training/CourseType/Edit/5

        [HttpPost]
        public ActionResult Edit(CourseType coursetype)
        {
            if (ModelState.IsValid)
            {
                string name = db.CourseTypes.Where(c => c.courseTypeName == coursetype.courseTypeName && c.courseTypeId!=coursetype.courseTypeId).Select(c => c.courseTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Type [" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    db.Entry(coursetype).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), coursetype.courseTypeId);
                    return RedirectToAction("Index");
                }
                
            }
            return View(coursetype);
        }

        //
        // GET: /Training/CourseType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised == true)
            {
                CourseType coursetype = db.CourseTypes.Find(id);
                return View(coursetype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this item";
                return View();
            }
        }

        //
        // POST: /Training/CourseType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            CourseType coursetype = db.CourseTypes.Find(id);
            db.CourseTypes.Remove(coursetype);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), coursetype.courseTypeId);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}