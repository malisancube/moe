using Aims.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using Aims.Web.Controllers;

namespace Aims.Areas.ModIndicator.Controllers
{
    public class HomeController : AimsController
    {
        //
        // GET: /Indicator/Home/

        public ActionResult Index()
        {
          
          
            return View();
        }

        //
        // GET: /Indicator/Home/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }





        //

        [HttpPost]
        public ActionResult FileUpload(HttpPostedFileBase excelFile, String projectName)
        {


            var folder = Server.MapPath("~/App_Data/uploads/" + projectName);
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            //Save the uploaded file to the disc.
            string savedFileName = folder;//"~/App_Data/uploads/myfile";// +excelFile.FileName;
            string filePath = Path.Combine(savedFileName, excelFile.FileName);
            excelFile.SaveAs(filePath);

            return RedirectToAction("Index", "Home");
        }
        //
        // GET: /Indicator/Home/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /Indicator/Home/Create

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
        // GET: /Indicator/Home/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /Indicator/Home/Edit/5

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
        // GET: /Indicator/Home/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /Indicator/Home/Delete/5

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
