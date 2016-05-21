using Core;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProject.Models;
using Aims.Models;
using Aims.ViewModel;
using System.Reflection;
using Aims.Areas.ModProject.ViewModels;
using System.Text;
using System.Threading.Tasks;
using Rotativa;
using Aims.Areas.ModProject.ViewModels;
using Aims.Areas.ModProject.Models;
namespace Aims.Web.Areas.ModProject.Controllers
{
    public class ProjectAdminController : AimsController
    {
        // GET: ModProject/ProjectAdmin
        public ActionResult Index()
        {
            return View();
        }

        // GET: ModProject/ProjectAdmin/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ModProject/ProjectAdmin/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ModProject/ProjectAdmin/Create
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

        // GET: ModProject/ProjectAdmin/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ModProject/ProjectAdmin/Edit/5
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

        // GET: ModProject/ProjectAdmin/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ModProject/ProjectAdmin/Delete/5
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
