using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using System.Reflection;
using Aims.ViewModel;



namespace Aims.Areas.ModBusinessPlan.Controllers
{ 
    public class BusinessPlanController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModBusinessPlan/BusinessPlan/

        public ViewResult Index(string sortOrder, string currentFilter, string searchString, int? page)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParm = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.DateSortParm = sortOrder == "Date" ? "date_desc" : "Date";

            if (searchString != null)
            {
                page = 1;
            }
            else
            {
                searchString = currentFilter;
            }
            ViewBag.CurrentFilter = searchString;

            var businessplans = db.BusinessPlans.Include(b => b.BusinessPlanStatuses);
            if (!String.IsNullOrEmpty(searchString))
            {
                businessplans = businessplans.Where(bp => bp.businessPlanName.ToUpper().Contains(searchString.ToUpper()) ||
                                                  bp.BusinessPlanStatuses.statusName.ToUpper().Contains(searchString.ToUpper()));
            }
            switch (sortOrder)
            {
                case "name_desc":
                    businessplans = businessplans.OrderByDescending(bp=>bp.businessPlanName);
                    break;
                case "Date":
                    businessplans = businessplans.OrderBy(bp=>bp.startDate);
                    break;
                case "date_desc":
                    businessplans = businessplans.OrderByDescending(bp=>bp.startDate);
                    break;
                default:  // Name ascending 
                    businessplans = businessplans.OrderBy(bp => bp.businessPlanName);
                    break;
            }
            //int pageSize = 3;
           // int pageNumber = (page ?? 1);
            return View(businessplans.ToList());
        }
       
        public JsonResult GetBusinessPlanStatus()
        {
            var statuslist = db.BusinessPlanStatus.Where(bs => bs.statusActive == true).ToList();
            var statusdata = statuslist.Select(bs => new SelectListItem { Text = bs.statusName, Value = bs.businessPlanstatusId.ToString() });
            return Json(statusdata, JsonRequestBehavior.AllowGet);
        }


        

        public ActionResult Dashboard()
        {


            return View();
        }

        public ActionResult GlobalPerformance()
        {


            return View();
        }

        public ActionResult CountryBusinessPlan()
        {

            return View();
        }

        public ActionResult ProgramBusinessPlan()
        {

            return View();
        }

        public ActionResult ProgramPerformance()
        {


            return View();
        }


        public ActionResult CountryPerformance() 
        {

            return View();
        }

        //
        // GET: /ModBusinessPlan/BusinessPlan/Details/5

        public ViewResult Details(Guid id)
        {
            BusinessPlan businessplan = db.BusinessPlans.Find(id);
            return View(businessplan);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlan/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.businessPlanStatusId = new SelectList(db.BusinessPlanStatus.Where(b => b.statusActive == true).OrderBy(b=>b.statusName), "businessPlanstatusId", "statusName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add a business plan";
                return View();
            }
            
        } 

        //
        // POST: /ModBusinessPlan/BusinessPlan/Create

        [HttpPost]
        public ActionResult Create(BusinessPlan businessplan)
        {
            if (ModelState.IsValid)
            {
                string bpName = db.BusinessPlans.Where(b => b.businessPlanName == businessplan.businessPlanName).Select(b => b.businessPlanName).FirstOrDefault();

                if (!String.IsNullOrEmpty(bpName))
                {

                    TempData["FailMessage"] = "Failed!! Business Plan with Name [" + bpName + "] Exists.";
                    return View("Create");
                }
                
                    
                    else
                    {
                        businessplan.businessPlanId = Guid.NewGuid();
                        db.BusinessPlans.Add(businessplan);
                        db.SaveChanges();
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplan.businessPlanId);
                        TempData["SuccessMessage"] = "Success!! Business Plan Added Successfully";
                        return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplan.businessPlanId });
                    }
            }

            ViewBag.businessPlanStatusId = new SelectList(db.BusinessPlanStatus, "businessPlanstatusId", "statusName", businessplan.businessPlanStatusId);
            return View(businessplan);
        }
        
        //
        // GET: /ModBusinessPlan/BusinessPlan/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                BusinessPlan businessplan = db.BusinessPlans.Find(id);
                ViewBag.businessPlanStatusId = new SelectList(db.BusinessPlanStatus.Where(b => b.statusActive == true).OrderBy(b => b.statusName), "businessPlanstatusId", "statusName", businessplan.businessPlanStatusId);
                return View(businessplan);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit a business plan";
                return View();
            }
            
        }

        //
        // POST: /ModBusinessPlan/BusinessPlan/Edit/5

        [HttpPost]
        public ActionResult Edit(BusinessPlan businessplan)
        {
            if (ModelState.IsValid)
            {
                string bpName = db.BusinessPlans.Where(b => b.businessPlanName == businessplan.businessPlanName && b.businessPlanId!=b.businessPlanId).Select(b => b.businessPlanName).FirstOrDefault();

                if (!String.IsNullOrEmpty(bpName))
                {

                    TempData["FailMessage"] = "Failed!! Business Plan with Name [" + bpName + "] Exists.";
                    return View("Edit");
                }
                else
                {
                    db.Entry(businessplan).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplan.businessPlanId);
                    TempData["SuccessMessage"] = "Business Plan Updated Successfully";
                    return RedirectToAction("Edit", "BusinessPlanDetail", new { businessPlanId = businessplan.businessPlanId });
                }
               
            }
            ViewBag.businessPlanStatusId = new SelectList(db.BusinessPlanStatus, "businessPlanstatusId", "statusName", businessplan.businessPlanStatusId);
            return View(businessplan);
        }

        //
        // GET: /ModBusinessPlan/BusinessPlan/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                BusinessPlan businessplan = db.BusinessPlans.Find(id);
                //ViewBag.businessPlanStatusId = new SelectList(db.BusinessPlanStatus.Where(b => b.statusActive == true).OrderBy(b => b.statusName), "businessPlanstatusId", "statusName", businessplan.businessPlanStatusId);
                return View(businessplan);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete a business plan";
                return View();
            }
        }

        //
        // POST: /ModBusinessPlan/BusinessPlan/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            BusinessPlan businessplan = db.BusinessPlans.Find(id);
            db.BusinessPlans.Remove(businessplan);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), businessplan.businessPlanId);
            TempData["SuccessMessage"] = "Business Plan Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}