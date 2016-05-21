using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProject.Models;
using Aims.Models;

namespace Aims.Areas.ModProject.Controllers
{
    public class ProjectAttributeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ModProject/ProjectAttribute/

        public ActionResult Index()
        {
            var projectattributes = db.ProjectAttributes.Include(p => p.Projects).Include(p => p.ProjectAttributeTypes);
            return View(projectattributes.ToList());
        }

        //
        // GET: /ModProject/ProjectAttribute/Details/5

        public ActionResult Details(Guid id)
        {
            ProjectAttribute projectattribute = db.ProjectAttributes.Find(id);
            if (projectattribute == null)
            {
                return HttpNotFound();
            }
            return View(projectattribute);
        }

        //
        // GET: /ModProject/ProjectAttribute/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle");
            ViewBag.projectAttributeTypeId = new SelectList(db.ProjectAttributeTypes, "projectAttributeTypeId", "attributeName");
            return View();
        }

        //
        // POST: /ModProject/ProjectAttribute/Create

        [HttpPost]
        public ActionResult Create(ProjectAttribute projectattribute)
        {

            if (ModelState.IsValid)
            {
                string attr = db.ProjectAttributes.Where(p => p.projectAttributeTypeId == projectattribute.projectAttributeTypeId && p.projectId == projectattribute.projectId).Select(p => p.ProjectAttributeTypes.attributeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(attr))
                {
                    TempData["FailMessage"] = "Failed!! This project Attribute [" + attr + "] already has a  value recorded in this project.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectattribute.projectId });
                }
                else
                {
                    projectattribute.Id = Guid.NewGuid();
                    db.ProjectAttributes.Add(projectattribute);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Project Attribute Added Successfully.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectattribute.projectId });
                }
            }

            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle", projectattribute.projectId);
            ViewBag.projectAttributeTypeId = new SelectList(db.ProjectAttributeTypes, "projectAttributeTypeId", "attributeName", projectattribute.projectAttributeTypeId);
            return View(projectattribute);
        }

        //
        // GET: /ModProject/ProjectAttribute/Edit/5

        public ActionResult Edit(Guid id)
        {
            ProjectAttribute projectattribute = db.ProjectAttributes.Find(id);
            if (projectattribute == null)
            {
                return HttpNotFound();
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle", projectattribute.projectId);
            ViewBag.projectAttributeTypeId = new SelectList(db.ProjectAttributeTypes, "projectAttributeTypeId", "attributeName", projectattribute.projectAttributeTypeId);
            return View(projectattribute);
        }

        //
        // POST: /ModProject/ProjectAttribute/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectAttribute projectattribute)
        {
            if (ModelState.IsValid)
            {
                db.Entry(projectattribute).State = EntityState.Modified;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Success!! Project Attribute Updated Successfully.";
                return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectattribute.projectId });
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle", projectattribute.projectId);
            ViewBag.projectAttributeTypeId = new SelectList(db.ProjectAttributeTypes, "projectAttributeTypeId", "attributeName", projectattribute.projectAttributeTypeId);
            return View(projectattribute);
        }

        //
        // GET: /ModProject/ProjectAttribute/Delete/5

        public ActionResult Delete(Guid id)
        {
            ProjectAttribute projectattribute = db.ProjectAttributes.Find(id);
            if (projectattribute == null)
            {
                return HttpNotFound();
            }
            return View(projectattribute);
        }

        //
        // POST: /ModProject/ProjectAttribute/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            ProjectAttribute projectattribute = db.ProjectAttributes.Find(id);
            db.ProjectAttributes.Remove(projectattribute);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Project Attribute Deleted Successfully.";
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectattribute.projectId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}