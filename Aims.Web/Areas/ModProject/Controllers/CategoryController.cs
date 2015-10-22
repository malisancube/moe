using System;
using System.Collections.Generic;
using System.Linq;
using Syusing System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;
    using ViewModel;

namespace Aims.Areas.ModProject.Controllers
{
    public class CategoryController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModProject/Category/

        public ActionResult Index()
        {
            var categories = db.Categories.ToList().OrderBy(c=>c.categoryName);
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(categories);
        }

        //
        // GET: /ModProject/Category/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModProject/Category/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ModProject/Category/Create

        [HttpPost]
        public ActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                string name = db.Categories.Where(c => c.categoryName == category.categoryName).Select(c => c.categoryName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Category Name exists in the database";
                    return View("Create");
                }
                else
                {
                    category.categoryId = Guid.NewGuid();
                    db.Categories.Add(category);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Category Name added successfully";
                    return RedirectToAction("Index");
                }
               
               
            }
            return View();
        }

        //
        // GET: /ModProject/Category/Edit/5

        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {

                Category category = db.Categories.Find(id);
                return View(category);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /ModProject/Category/Edit/5

        [HttpPost]
        public ActionResult Edit(Category category)
        {
           // Category category = db.Categories.Find(id);
            if (ModelState.IsValid)
            {
                string name = db.Categories.Where(c => c.categoryName == category.categoryName && c.categoryId != category.categoryId).Select(c => c.categoryName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Category Name exists in the database";
                    return View("Edit");
                }
                else
                {
                    db.Entry(category).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Category Name updated successfully";
                    return RedirectToAction("Index");
                }
                          
            }
            return View(category);
        }

        //
        // GET: /ModProject/Category/Delete/5

        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {

                Category category = db.Categories.Find(id);
                return View(category);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ModProject/Category/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            Category category = db.Categories.Find(id);
            db.Categories.Remove(category);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Category Name deleted successfully";
            return RedirectToAction("Index");
        }
    }
}
