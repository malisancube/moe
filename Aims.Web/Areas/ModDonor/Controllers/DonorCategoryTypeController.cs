namespace Aims.Areas.ModDonor.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;
    using ViewModel;

    public class DonorCategoryTypeController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly ActivityLog al = new ActivityLog();
        private readonly UserManager usermanager = new UserManager();
        //
        // GET: /ModDonor/DonorCategoryType/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            ViewBag.authorised = authorised;
            return View(db.DonorCategoryTypes.ToList().OrderBy(d => d.categoryName));
        }

        //
        // GET: /ModDonor/DonorCategoryType/Details/5

        public ViewResult Details(Guid id)
        {
            var donorcategorytype = db.DonorCategoryTypes.Find(id);
            return View(donorcategorytype);
        }

        //
        // GET: /ModDonor/DonorCategoryType/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                return View();
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // POST: /ModDonor/DonorCategoryType/Create

        [HttpPost]
        public ActionResult Create(DonorCategoryType donorcategorytype)
        {
            if (ModelState.IsValid)
            {
                var type =
                    db.DonorCategoryTypes.Where(d => d.categoryName == donorcategorytype.categoryName)
                        .Select(d => d.categoryName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(type))
                {
                    TempData["FailMessage"] = "Failed!! Donor Type with name [" + type + "] Exists";
                    return View("Create");
                }
                donorcategorytype.donorCategoryTypeId = Guid.NewGuid();
                db.DonorCategoryTypes.Add(donorcategorytype);
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    donorcategorytype.donorCategoryTypeId);
                TempData["SuccessMessage"] = "Success!! Donor Type Added Successfully";
                return RedirectToAction("Index");
            }

            return View(donorcategorytype);
        }

        public ActionResult Deactivate(Guid donorCategoryTypeId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                var donorcategorytype = db.DonorCategoryTypes.Find(donorCategoryTypeId);
                donorcategorytype.categoryStatus = false;
                db.Entry(donorcategorytype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            TempData["FailMessage"] = "You are not Deactivate";
            return View("Index");
        }

        public ActionResult Activate(Guid donorCategoryTypeId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                var donorcategorytype = db.DonorCategoryTypes.Find(donorCategoryTypeId);
                donorcategorytype.categoryStatus = true;
                db.Entry(donorcategorytype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            TempData["FailMessage"] = "You are not Activate";
            return View("Index");
        }

        //
        // GET: /ModDonor/DonorCategoryType/Edit/5

        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                var donorcategorytype = db.DonorCategoryTypes.Find(id);
                return View(donorcategorytype);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // POST: /ModDonor/DonorCategoryType/Edit/5

        [HttpPost]
        public ActionResult Edit(DonorCategoryType donorcategorytype)
        {
            if (ModelState.IsValid)
            {
                var type =
                    db.DonorCategoryTypes.Where(
                        d =>
                            d.categoryName == donorcategorytype.categoryName &&
                            d.donorCategoryTypeId != donorcategorytype.donorCategoryTypeId)
                        .Select(d => d.categoryName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(type))
                {
                    TempData["FailMessage"] = "Failed!! Donor Type with name [" + type + "] Exists";
                    return View("Edit");
                }
                db.Entry(donorcategorytype).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    donorcategorytype.donorCategoryTypeId);
                TempData["SuccessMessage"] = "Success!! Donor Type Updated Successfully";
                return RedirectToAction("Index");
            }
            return View(donorcategorytype);
        }

        //
        // GET: /ModDonor/DonorCategoryType/Delete/5

        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name);
            if (authorised)
            {
                var donorcategorytype = db.DonorCategoryTypes.Find(id);
                return View(donorcategorytype);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this module";
            return View();
        }

        //
        // POST: /ModDonor/DonorCategoryType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var donorcategorytype = db.DonorCategoryTypes.Find(id);
            db.DonorCategoryTypes.Remove(donorcategorytype);
            db.SaveChanges();
            al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                donorcategorytype.donorCategoryTypeId);
            TempData["SuccessMessage"] = "Success!! Donor Type Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}