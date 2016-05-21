using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Web.Controllers;

namespace Aims.Areas.ModAmrefOffice.Controllers
{
    public class OfficeProgramController : AimsController
    {
        // GET: ModAmrefOffice/OfficeProgram
        public ActionResult Index()
        {
            return View();
        }

        // GET: ModAmrefOffice/OfficeProgram/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ModAmrefOffice/OfficeProgram/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ModAmrefOffice/OfficeProgram/Create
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

        // GET: ModAmrefOffice/OfficeProgram/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ModAmrefOffice/OfficeProgram/Edit/5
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

        // GET: ModAmrefOffice/OfficeProgram/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ModAmrefOffice/OfficeProgram/Delete/5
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
