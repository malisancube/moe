using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;

namespace Aims.Areas.ModRAWB.Controllers
{
    public class HomeController : AimsController
    {
        //
        // GET: /ModRAWB/Home/

        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /ModRAWB/Home/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModRAWB/Home/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /ModRAWB/Home/Create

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
        // GET: /ModRAWB/Home/Edit/5
 
        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModRAWB/Home/Edit/5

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
        // GET: /ModRAWB/Home/Delete/5
 
        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModRAWB/Home/Delete/5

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
