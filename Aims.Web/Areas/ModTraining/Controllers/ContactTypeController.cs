namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;
    using ViewModel;

    public class ContactTypeController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly ActivityLog al = new ActivityLog();
        private readonly UserManager usermanager = new UserManager();
        //
        // GET: /ModFundraise/ContactType/

        public ViewResult Index()
        {
            return View(db.ContactTypes.OrderBy(c => c.contactTypeName).ToList());
        }

        //
        // GET: /ModFundraise/ContactType/Details/5

        public ViewResult Details(Guid id)
        {
            var contacttype = db.ContactTypes.Find(id);
            return View(contacttype);
        }

        //
        // GET: /ModFundraise/ContactType/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised)
            {
                return View();
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this item";
            return View();
        }

        //
        // POST: /ModFundraise/ContactType/Create

        [HttpPost]
        public ActionResult Create(ContactType contacttype)
        {
            if (ModelState.IsValid)
            {
                var name =
                    db.ContactTypes.Where(c => c.contactTypeName == contacttype.contactTypeName)
                        .Select(c => c.contactTypeName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Contact Type with name [" + name + "] Exists";
                    return View("Create");
                }
                contacttype.contactTypeId = Guid.NewGuid();
                db.ContactTypes.Add(contacttype);
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    contacttype.contactTypeId);
                TempData["SuccessMessage"] = "Success!! Contact Type Added Successfully";
                return RedirectToAction("Index");
            }

            return View(contacttype);
        }

        //
        // GET: /ModFundraise/ContactType/Edit/5

        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised)
            {
                var contacttype = db.ContactTypes.Find(id);
                return View(contacttype);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this item";
            return View();
        }

        //
        // POST: /ModFundraise/ContactType/Edit/5

        [HttpPost]
        public ActionResult Edit(ContactType contacttype)
        {
            if (ModelState.IsValid)
            {
                var name =
                    db.ContactTypes.Where(
                        c =>
                            c.contactTypeName == contacttype.contactTypeName &&
                            c.contactTypeId != contacttype.contactTypeId)
                        .Select(c => c.contactTypeName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Contact Type with name [" + name + "] Exists";
                    return View("Edit");
                }
                db.Entry(contacttype).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                    contacttype.contactTypeId);
                TempData["SuccessMessage"] = "Success!! Contact Type Updated Successfully";
                return RedirectToAction("Index");
            }
            return View(contacttype);
        }

        //
        // GET: /ModFundraise/ContactType/Delete/5

        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeTrainingAdmin(HttpContext.User.Identity.ToString());
            if (authorised)
            {
                var contacttype = db.ContactTypes.Find(id);
                return View(contacttype);
            }
            TempData["UnAuthorised"] = "You are not Authorised to access this item";
            return View();
        }

        //
        // POST: /ModFundraise/ContactType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var contacttype = db.ContactTypes.Find(id);
            db.ContactTypes.Remove(contacttype);
            db.SaveChanges();
            al.saveActivityLog(GetType().Name, HttpContext.User.Identity.Name, MethodBase.GetCurrentMethod().Name,
                contacttype.contactTypeId);
            TempData["SuccessMessage"] = "Success!! Contact Type Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}