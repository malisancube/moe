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
    public class StudentAttributeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /Training/StudentAttribute/

        public ViewResult Index()
        {
            var studentattributes = db.StudentAttributes.Include(s => s.Students).Include(s => s.StudentAttributeTypes);
            return View(studentattributes.ToList());
        }

        //
        // GET: /Training/StudentAttribute/Details/5

        public ViewResult Details(Guid id)
        {
            StudentAttribute studentattribute = db.StudentAttributes.Find(id);
            return View(studentattribute);
        }

        //
        // GET: /Training/StudentAttribute/Create

        public ActionResult Create()
        {
            ViewBag.studentId = new SelectList(db.Students, "studentId", "FullName");
            ViewBag.studentAttributeTypeId = new SelectList(db.StudentAttributeTypes, "studentAttributeTypeId", "attributeName");
            return View();
        } 

        //
        // POST: /Training/StudentAttribute/Create

        [HttpPost]
        public ActionResult Create(StudentAttribute studentattribute)
        {
            if (ModelState.IsValid)
            {
                studentattribute.studentAttributeId = Guid.NewGuid();
                db.StudentAttributes.Add(studentattribute);
                db.SaveChanges();
                return RedirectToAction("Index");  
            }

            ViewBag.studentId = new SelectList(db.Students, "studentId", "lastName", studentattribute.studentId);
            ViewBag.studentAttributeTypeId = new SelectList(db.StudentAttributeTypes, "studentAttributeTypeId", "attributeName", studentattribute.studentAttributeTypeId);
            return View(studentattribute);
        }
        public JsonResult GetAttributeList()
        {
            var attributeTypeList = db.StudentAttributeTypes.ToList();
            var attributeData = attributeTypeList.Select(s => new SelectListItem { Text = s.attributeName.ToString(), Value = s.studentAttributeTypeId.ToString() });
            return Json(attributeData, JsonRequestBehavior.AllowGet);
        }
        public string DeleteData(Guid id)
        {
            try
            {
                StudentAttribute sa = db.StudentAttributes.Find(id);
                if (sa == null)
                    return "Student Attribute cannot be found";
                db.StudentAttributes.Remove(sa);
                db.SaveChanges();
                return "Successfully deleted student attribute";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        
        //
        // GET: /Training/StudentAttribute/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            StudentAttribute studentattribute = db.StudentAttributes.Find(id);
            ViewBag.studentId = new SelectList(db.Students, "studentId", "lastName", studentattribute.studentId);
            ViewBag.studentAttributeTypeId = new SelectList(db.StudentAttributeTypes, "studentAttributeTypeId", "attributeName", studentattribute.studentAttributeTypeId);
            return View(studentattribute);
        }

        //
        // POST: /Training/StudentAttribute/Edit/5

        [HttpPost]
        public ActionResult Edit(StudentAttribute studentattribute)
        {
            if (ModelState.IsValid)
            {
                db.Entry(studentattribute).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.studentId = new SelectList(db.Students, "studentId", "lastName", studentattribute.studentId);
            ViewBag.studentAttributeTypeId = new SelectList(db.StudentAttributeTypes, "studentAttributeTypeId", "attributeName", studentattribute.studentAttributeTypeId);
            return View(studentattribute);
        }

        //
        // GET: /Training/StudentAttribute/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            StudentAttribute studentattribute = db.StudentAttributes.Find(id);
            return View(studentattribute);
        }

        //
        // POST: /Training/StudentAttribute/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            StudentAttribute studentattribute = db.StudentAttributes.Find(id);
            db.StudentAttributes.Remove(studentattribute);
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