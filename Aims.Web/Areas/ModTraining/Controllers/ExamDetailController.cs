using Aims.Areas.ModTraining.ViewModels;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModTraining.Models;

namespace Aims.Areas.ModTraining.Controllers
{
    public class ExamDetailController : AimsController
    {
        //
        // GET: /ModTraining/ExamDetail/
        private AimsDataContext db = new AimsDataContext();

        public ActionResult Index(Guid examId)
        {
            ExamDetail ed = new ExamDetail();
            ed.courseExams = ed.getCourseExams(examId);
            ed.exam = ed.getExam(examId);
            ed.examSeries=ed.getExamSeries(examId) ;
            return View(ed);
        }

        //
        // GET: /ModTraining/ExamDetail/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModTraining/ExamDetail/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModTraining/ExamDetail/Create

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
        // GET: /ModTraining/ExamDetail/Edit/5

        public ActionResult Edit(Guid examId)
        {
            ExamDetail ed = new ExamDetail();
            ed.courseExams = ed.getCourseExams(examId);
            ed.exam = ed.getExam(examId);
            ed.examSeries = ed.getExamSeries(examId);
            return View(ed);
        }

        //
        // POST: /ModTraining/ExamDetail/Edit/5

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
        // GET: /ModTraining/ExamDetail/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModTraining/ExamDetail/Delete/5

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
