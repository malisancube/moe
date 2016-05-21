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
    public class StudentController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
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
            Student student = db.Students.Find(id);
            
            return View(student);
        }

        //
        // GET: /Training/Student/Create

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
        // POST: /Training/Student/Create

        [HttpPost]
        public ActionResult Create(Student student)
        {
            
            if (ModelState.IsValid)
            {
                string name = db.Students.Where(s => s.nationalId == student.nationalId).Select(s => s.nationalId).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Student with national id/passport [" + name + "] exists";
                    return View("Create");
                }
                else
                {
                    // var n = (from i in student.Genders select i.genderName).ToString();
                    student.studentId = Guid.NewGuid();
                    //  student.selectedGender = n;
                    db.Students.Add(student);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), student.studentId);
                    TempData["SuccessMessage"] = "Success!!  Student Added Successfully";
                    return RedirectToAction("Edit", "StudentDetail", new { studentId = student.studentId });  
                }
               



                   
            }

            return View(student);
        }
        
        //
        // GET: /Training/Student/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised == true)
            {
                Student student = db.Students.Find(id);
                return View(student);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this item";
                return View();
            }
            
        }

        //
        // POST: /Training/Student/Edit/5

        [HttpPost]
        public ActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                string name = db.Students.Where(s => s.nationalId == student.nationalId && s.studentId!=student.studentId).Select(s => s.nationalId).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Student with national id/passport [" + name + "] exists";
                    return View("Create");
                }
                else
                {
                    db.Entry(student).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), student.studentId);
                    TempData["SuccessMessage"] = "Success!!  Student Updated Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            return View(student);
        }

        //
        // GET: /Training/Student/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised == true)
            {
                Student student = db.Students.Find(id);
                return View(student);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this item";
                return View();
            }
        }

        //
        // POST: /Training/Student/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            Student student = db.Students.Find(id);
            db.Students.Remove(student);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), student.studentId);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
        
    }
}