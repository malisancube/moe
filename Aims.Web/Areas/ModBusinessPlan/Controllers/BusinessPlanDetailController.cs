using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModBusinessPlan.ViewModels;
using Aims.ViewModel;



namespace Aims.Areas.ModBusinessPlan.Controllers
{
    public class BusinessPlanDetailController : AimsController
    {
        AimsDataContext db = new AimsDataContext();
        UserManager usermanager = new UserManager();
        //
        // GET: /ModBusinessPlan/BusinessPlanDetail/

        public ActionResult Index(Guid businessPlanId)
        {
            BusinessPlanDetail bdetails = new BusinessPlanDetail();
            bdetails.strategicDirectionList = bdetails.getBusinessStrategicDirectionById(businessPlanId);
            bdetails.healthSystemBlockList = bdetails.getBusinessPlanHealthSystemBlockById(businessPlanId);
            bdetails.objectiveList = bdetails.getBusinessPlanObjectiveById(businessPlanId);
            bdetails.focusAreaList = bdetails.getBusinessFocusAreaById(businessPlanId);
            bdetails.businessPlan = bdetails.getBusinessPlanById(businessPlanId);
            bdetails.focusAreaSD = bdetails.getFocusAreaBySD(businessPlanId);
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(bdetails);
        }
       
        public JsonResult LoadStrategicDirections(string term)
        {
            var sdlist = (from sd in db.StrategicDirections where sd.strategicDirectionName.ToLower().Contains(term.ToLower()) || sd.StrategicDirectionNumber.Contains(term) && sd.strategicDirectionStatus == true select new { sdName = sd.strategicDirectionName, sdValue = sd.strategicDirectionId }).Distinct().ToList();
            return Json(sdlist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadHealthSystemBlocks(string term)
        {
            var hsblist = (from hsb in db.HealthSystemBlocks where hsb.healthSystemBlockName.ToLower().Contains(term.ToLower()) && hsb.healthSystemBlockStatus == true select new { hsbName = hsb.healthSystemBlockName });
            return Json(hsblist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadFocusAreas(string term)
        {
            var falist = (from fa in db.FocusAreas where fa.focusAreaName.ToLower().Contains(term.ToLower()) && fa.focusAreaStatus == true select new { faName = fa.focusAreaName });
            return Json(falist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadObjectives(string term)
        {
            var objlist = (from ob in db.Objectives where ob.objectiveName.ToLower().Contains(term.ToLower()) && ob.objectiveStatus == true select new { obName = ob.objectiveName }).Distinct().ToList();
            return Json(objlist, JsonRequestBehavior.AllowGet);
        }
        //

        //
        // GET: /ModBusinessPlan/BusinessPlanDetail/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModBusinessPlan/BusinessPlanDetail/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /ModBusinessPlan/BusinessPlanDetail/Create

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
        // GET: /ModBusinessPlan/BusinessPlanDetail/Edit/5

        public ActionResult Edit(Guid businessPlanId)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                BusinessPlanDetail bdetails = new BusinessPlanDetail();
                bdetails.strategicDirectionList = bdetails.getBusinessStrategicDirectionById(businessPlanId);
                bdetails.healthSystemBlockList = bdetails.getBusinessPlanHealthSystemBlockById(businessPlanId);
                bdetails.objectiveList = bdetails.getBusinessPlanObjectiveById(businessPlanId);
                bdetails.focusAreaList = bdetails.getBusinessFocusAreaById(businessPlanId);
                bdetails.businessPlan = bdetails.getBusinessPlanById(businessPlanId);
                bdetails.focusAreaSD = bdetails.getFocusAreaBySD(businessPlanId);
                return View(bdetails);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit a business plan profile";
                return View();
            }
            
            
            
        }

        //
        // POST: /ModBusinessPlan/BusinessPlanDetail/Edit/5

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
        // GET: /ModBusinessPlan/BusinessPlanDetail/Delete/5
 
        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModBusinessPlan/BusinessPlanDetail/Delete/5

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
