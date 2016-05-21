using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Models;
using Aims.Areas.ModTraining.Models;
using Aims.Areas.ModTraining.ViewModels;

namespace Aims.Areas.ModTraining.Controllers
{
    public class TutorDetailController : AimsController
    {
        //
        // GET: /Training/TutorDetail/

        private AimsDataContext db = new AimsDataContext();
        public ActionResult Index(Guid tutorId)
        {

            TutorDetail td = new TutorDetail();
            td.tutor = td.getTutorById(tutorId);
            td.tutorAttributes = td.getTutorAttributeById(tutorId);
            td.subjectTutors = td.getSubjectTutorById(tutorId);
            return View(td);
        }

        //
        // GET: /Training/TutorDetail/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /Training/TutorDetail/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /Training/TutorDetail/Create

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
        // GET: /Training/TutorDetail/Edit/5
 
        public ActionResult Edit(Guid tutorId)
        {
            TutorDetail td = new TutorDetail();
            td.tutor = td.getTutorById(tutorId);
            td.tutorAttributes = td.getTutorAttributeById(tutorId);
            td.subjectTutors = td.getSubjectTutorById(tutorId);
            return View(td);
        }

        //
        // POST: /Training/TutorDetail/Edit/5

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
        // GET: /Training/TutorDetail/Delete/5
 
        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /Training/TutorDetail/Delete/5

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
