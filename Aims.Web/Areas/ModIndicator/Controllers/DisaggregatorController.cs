using System;
using System.Collections.Generic;
using System.Data;
using Systusing System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using Aims.ViewModel;
    using Models;mespace Aims.Areas.ModIndicator.Controllers
{ 
    public class DisaggregatorController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModIndicator/Disaggregator/

        public ViewResult Index()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            var disaggregators = db.Disaggregators;
            ViewBag.authorized = authorized;
            return View(disaggregators.ToList());
        }

        //
        // GET: /ModIndicator/Disaggregator/Details/5

        public ViewResult Details(Guid id)
        {
            Disaggregator disaggregator = db.Disaggregators.Find(id);
            return View(disaggregator);
        }

        //
        // GET: /ModIndicator/Disaggregator/Create

        public ActionResult Create()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this resource";
                return View();
            }
           
        } 

        //
        // POST: /ModIndicator/Disaggregator/Create

        [HttpPost]
        public ActionResult Create(Disaggregator disaggregator)
        {
            if (ModelState.IsValid)
            {
                string name = db.Disaggregators.Where(d => d.disaggregatorDescription == disaggregator.disaggregatorDescription).Select(d => d.disaggregatorDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Disaggregator with name[" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    disaggregator.disaggregatorId = Guid.NewGuid();
                    db.Disaggregators.Add(disaggregator);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Disaggregator Added Successfully";
                    return RedirectToAction("Index"); 
                }
                
            }

         //   ViewBag.aggregatorId = new SelectList(db.Aggregators, "aggregatorId", "aggregatorDescription", disaggregator.aggregatorId);
            return View(disaggregator);
        }
        
        //
        // GET: /ModIndicator/Disaggregator/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                Disaggregator disaggregator = db.Disaggregators.Find(id);
                
                return View(disaggregator);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this resource";
                return View();
            }
           
           
        }

        //
        // POST: /ModIndicator/Disaggregator/Edit/5

        [HttpPost]
        public ActionResult Edit(Disaggregator disaggregator)
        {
            if (ModelState.IsValid)
            {
                 string name = db.Disaggregators.Where(d => d.disaggregatorDescription == disaggregator.disaggregatorDescription && d.disaggregatorId!=disaggregator.disaggregatorId).Select(d => d.disaggregatorDescription).FirstOrDefault();
                 if (!String.IsNullOrEmpty(name))
                 {
                     TempData["FailMessage"] = "Failed!! Disaggregator with name[" + name + "] Exists";
                     return View("Create");
                 }
                 else
                 {
                     db.Entry(disaggregator).State = EntityState.Modified;
                     db.SaveChanges();
                     TempData["SuccessMessage"] = "Success!! Disaggregator Updated Successfully";
                     return RedirectToAction("Index");
                 }
            }
       //     ViewBag.aggregatorId = new SelectList(db.Aggregators, "aggregatorId", "aggregatorDescription", disaggregator.aggregatorId);
            return View(disaggregator);
        }

        //
        // GET: /ModIndicator/Disaggregator/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                Disaggregator disaggregator = db.Disaggregators.Find(id);

                return View(disaggregator);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this resource";
                return View();
            }
        }

        //
        // POST: /ModIndicator/Disaggregator/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            Disaggregator disaggregator = db.Disaggregators.Find(id);
            db.Disaggregators.Remove(disaggregator);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Disaggregator Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}