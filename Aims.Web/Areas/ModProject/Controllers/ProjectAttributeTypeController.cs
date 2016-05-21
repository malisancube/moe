using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProject.Models;
using Aims.Models;
using Aims.ViewModel;
using System.Reflection;

namespace Aims.Areas.ModProject.Controllers
{
    public class ProjectAttributeTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModProject/ProjectAttributeType/

        public ActionResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(db.ProjectAttributeTypes.ToList().OrderBy(p=>p.attributeName));
        }

        //
        // GET: /ModProject/ProjectAttributeType/Details/5

        public ActionResult Details(Guid id )
        {
            ProjectAttributeType projectattributetype = db.ProjectAttributeTypes.Find(id);
            if (projectattributetype == null)
            {
                return HttpNotFound();
            }
            return View(projectattributetype);
        }

        //
        // GET: /ModProject/ProjectAttributeType/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add project attribute type";
                return View();
            }
        }

        //
        // POST: /ModProject/ProjectAttributeType/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProjectAttributeType projectattributetype)
        {
            if (ModelState.IsValid)
            {
                string attr = db.ProjectAttributeTypes.Where(p => p.attributeName == projectattributetype.attributeName).Select(p => p.attributeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(attr))
                {
                    TempData["FailMessage"] = "Failed!! Project Attribute Type [" + attr + "] Exists.";
                    return View("Create");
                }
                else
                {
                    projectattributetype.projectAttributeTypeId = Guid.NewGuid();
                    db.ProjectAttributeTypes.Add(projectattributetype);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Project Attribute Type Added Successfully.";
                    return RedirectToAction("Index");
                }
            }

            return View(projectattributetype);
        }

        //
        // GET: /ModProject/ProjectAttributeType/Edit/5

        public ActionResult Edit(Guid id )
        {
            ProjectAttributeType projectattributetype = db.ProjectAttributeTypes.Find(id);
            if (projectattributetype == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                

                return View(projectattributetype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit project attribute type";
                return View();
            }
        }

        //
        // POST: /ModProject/ProjectAttributeType/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProjectAttributeType projectattributetype)
        {
            if (ModelState.IsValid)
            {
                string attr = db.ProjectAttributeTypes.Where(p => p.attributeName == projectattributetype.attributeName && p.projectAttributeTypeId!=projectattributetype.projectAttributeTypeId).Select(p => p.attributeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(attr))
                {
                    TempData["FailMessage"] = "Failed!! Project Attribute Type [" + attr + "] Exists.";
                    return View("Edit");
                }
                else
                {
                    db.Entry(projectattributetype).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Project Attribute Type Updated Successfully.";
                    return RedirectToAction("Index");
                }
            }
            return View(projectattributetype);
        }

        //
        // GET: /ModProject/ProjectAttributeType/Delete/5

        public ActionResult Delete(Guid id )
        {
            ProjectAttributeType projectattributetype = db.ProjectAttributeTypes.Find(id);
            if (projectattributetype == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised)
            {
                return View(projectattributetype);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete project attribute type";
                return View();
            }
        }

        //
        // POST: /ModProject/ProjectAttributeType/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            ProjectAttributeType projectattributetype = db.ProjectAttributeTypes.Find(id);
            db.ProjectAttributeTypes.Remove(projectattributetype);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Project Attribute Type Deleted Successfully.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}