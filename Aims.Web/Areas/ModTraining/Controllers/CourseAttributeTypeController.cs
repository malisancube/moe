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
    public class CourseAttributeTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /Training/CourseAttributeType/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            ViewBag.authorised = authorised;
            return View(db.CourseAttributeTypes.ToList());

        }

        //
        // GET: /Training/CourseAttributeType/Details/5

        public ViewResult Details(Guid id)
        {
            CourseAttributeType courseattributetype = db.CourseAttributeTypes.Find(id);
            return View(courseattributetype);
        }

        //
        // GET: /Training/CourseAttributeType/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised == true)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        } 

        //
        // POST: /Training/CourseAttributeType/Create

        [HttpPost]
        public ActionResult Create(CourseAttributeType courseattributetype)
        {
            if (ModelState.IsValid)
            {
                string name = db.CourseAttributeTypes.Where(c => c.attributeName == courseattributetype.attributeName).Select(c => c.attributeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Attribute Type [" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    courseattributetype.courseAttributeTypeId = Guid.NewGuid();
                    db.CourseAttributeTypes.Add(courseattributetype);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), courseattributetype.courseAttributeTypeId);
                    return RedirectToAction("Index");
                }
                  
            }

            return View(courseattributetype);
        }
        
        //
        // GET: /Training/CourseAttributeType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised == true)
            {
                CourseAttributeType courseattributetype = db.CourseAttributeTypes.Find(id);
                return View(courseattributetype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /Training/CourseAttributeType/Edit/5

        [HttpPost]
        public ActionResult Edit(CourseAttributeType courseattributetype)
        {
            if (ModelState.IsValid)
            {
                string name = db.CourseAttributeTypes.Where(c => c.attributeName == courseattributetype.attributeName && c.courseAttributeTypeId!=courseattributetype.courseAttributeTypeId).Select(c => c.attributeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Course Attribute Type [" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    db.Entry(courseattributetype).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), courseattributetype.courseAttributeTypeId);
                    return RedirectToAction("Index");
                }
                
            }
            return View(courseattributetype);
        }

        //
        // GET: /Training/CourseAttributeType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised == true)
            {
                CourseAttributeType courseattributetype = db.CourseAttributeTypes.Find(id);
                return View(courseattributetype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /Training/CourseAttributeType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            CourseAttributeType courseattributetype = db.CourseAttributeTypes.Find(id);
            db.CourseAttributeTypes.Remove(courseattributetype);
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