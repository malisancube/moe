using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProject.Models;
using Aims.Models;
using System.IO;
using Aims.ViewModel;
using System.Reflection;

namespace Aims.Areas.ModProject.Controllers
{
    public class ProjectDocumentController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager=new UserManager();

        //
        // GET: /ModProject/ProjectDocument/

        public ActionResult Index(Guid projectId)
        {
            bool authorised;
            bool authoriseCreate = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Create",null);
            bool authoriseEdit = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Edit",null);
            bool authoriseDelete = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), "Delete",null);
            if (authoriseCreate)
            {
                authorised = true;
                ViewBag.authorised = authorised;
            }
            if (authoriseEdit)
            {
                authorised = true;
                ViewBag.authorised = authorised;
            }
            if (authoriseDelete)
            {
                authorised = true;
                ViewBag.authorised = authorised;
            }
            
            var projectdocuments = db.ProjectDocuments.Include(p=>p.Categories).Where(p=>p.projectId==projectId).OrderBy(p=>p.categoryId);
            ViewBag.projectId = projectId;
            ViewBag.projectName = db.Projects.Find(projectId).projectLongTitle;
            return View(projectdocuments.ToList());
        }

        //
        // GET: /ModProject/ProjectDocument/Details/5

        public ActionResult Details(Guid id )
        {
            ProjectDocument projectdocument = db.ProjectDocuments.Find(id);
            if (projectdocument == null)
            {
                return HttpNotFound();
            }
            return View(projectdocument);
        }

        //
        // GET: /ModProject/ProjectDocument/Create

        public ActionResult Create(Guid projectId)
        {
            var project = db.Projects.Find(projectId);
            ViewBag.projectId = projectId;
            ViewBag.projectName = project.projectLongTitle;
            ViewBag.categoryId = new SelectList(db.Categories, "categoryId", "categoryName");
            return View();
        }

        //
        // POST: /ModProject/ProjectDocument/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProjectDocument projectdocument, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                projectdocument.Id = Guid.NewGuid();
                if (file != null && file.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(file.FileName);
                    var path = Path.Combine(Server.MapPath("~/App_Data/uploads/projects/"), projectdocument.Id.ToString());
                    file.SaveAs(path);
                    projectdocument.fileName = fileName;

                }
                db.ProjectDocuments.Add(projectdocument);
                db.SaveChanges();
                return RedirectToAction("Index", "ProjectDocument", new { projectId = projectdocument.projectId });
            }

            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle", projectdocument.projectId);
            return View(projectdocument);
        }
        public FileResult DownLoad(Guid id)
        {
          
            var path = "~/App_Data/uploads/projects/" + id.ToString();
            
                var fname = db.ProjectDocuments.Find(id).fileName;
            
           //     var path = "~/App_Data/uploads/projects/"+fname.ToString();

                
            FileInfo fileInfo = new FileInfo(path);
            if (String.IsNullOrEmpty(path))
            {
                path = "~/App_Data/uploads/projects/" + id.ToString();
                 fileInfo = new FileInfo(path);
            }
            string fileName = db.ProjectDocuments.Find(id).fileName;
            string contentType = GetMimeType(fileName);
           return File(path,contentType,fileName);
            
        }
        public static string GetMimeType(string fileName)
        {
            string mimeType = "application/unknown";
            string ext = Path.GetExtension(fileName).ToLower();
            Microsoft.Win32.RegistryKey regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(ext); // enter info for windows registry
            if (regKey != null && regKey.GetValue("Content Type") != null)
            {
                mimeType = regKey.GetValue("Content Type").ToString();
            }
             else if (ext == ".pdf") 
            {
                mimeType = "application/pdf";
            }
            else if (ext == ".doc"||ext==".docx") 
            {
                mimeType = "application/word";
            }
            else if (ext == ".xls" || ext == ".xlsx") 
            {
                mimeType = "application/excel";
            }
            else if (ext == ".ppt" || ext == ".pptx") 
            {
                mimeType = "application/powerpoint";
            }
            else if (ext == ".png") 
            {
                mimeType = "image/png";
            }
            else if (ext == ".jpg") 
            {
                mimeType = "image/jpg";
            }
            else if (ext == ".gif") 
            {
                mimeType = "image/gif";
            }
            else if (ext == ".tiff") 
            {
                mimeType = "image/tiff";
            }
            return mimeType;
        }
                
                //
        // GET: /ModProject/ProjectDocument/Edit/5

        public ActionResult Edit(Guid id )
        {
            ProjectDocument projectdocument = db.ProjectDocuments.Find(id);
            if (projectdocument == null)
            {
                return HttpNotFound();
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle", projectdocument.projectId);
            return View(projectdocument);
        }

        //
        // POST: /ModProject/ProjectDocument/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProjectDocument projectdocument)
        {
            if (ModelState.IsValid)
            {
                db.Entry(projectdocument).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.projectId = new SelectList(db.Projects, "Id", "projectShortTitle", projectdocument.projectId);
            return View(projectdocument);
        }

        //
        // GET: /ModProject/ProjectDocument/Delete/5

        public ActionResult Delete(Guid id )
        {
            ProjectDocument projectdocument = db.ProjectDocuments.Find(id);
            if (projectdocument == null)
            {
                return HttpNotFound();
            }
            bool authorised = usermanager.authorizeUser(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(),id);
            if (authorised)
            {
                return View(projectdocument);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete project documents";
                return View();
            }
        }

        //
        // POST: /ModProject/ProjectDocument/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            ProjectDocument projectdocument = db.ProjectDocuments.Find(id);
            var path = Request.MapPath("~/App_Data/uploads/projects/" + id.ToString());
            if (System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path);
                db.ProjectDocuments.Remove(projectdocument);
                db.SaveChanges();
            }
            return RedirectToAction("Index", "ProjectDocument", new { projectId=projectdocument.projectId});
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}