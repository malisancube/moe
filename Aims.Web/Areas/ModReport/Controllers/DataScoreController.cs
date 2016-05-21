using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;

namespace Aims.Areas.ModReport.Controllers
{
    public class DataScoreController : AimsController
    {
        //
        // GET: /ModReport/DataScore/

        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /ModReport/DataScore/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModReport/DataScore/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModReport/DataScore/Create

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
        // GET: /ModReport/DataScore/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/DataScore/Edit/5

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
        // GET: /ModReport/DataScore/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/DataScore/Delete/5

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
