using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModIndicator.ViewModel;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using Aims.ViewModel;
using Rotativa;

namespace Aims.Areas.ModIndicator.Controllers
{
    public class IndicatorDetailController : AimsController
    {
        //
        // GET: /ModIndicator/IndicatorDetail/
        AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();

        public ActionResult Index(Guid indicatorId)
        {

            IndicatorDetail indicatorDetail = new IndicatorDetail();
            indicatorDetail.indicator = indicatorDetail.getIndicatorById(indicatorId);
            indicatorDetail.IndicatorAggregators = indicatorDetail.getIndicatorAggregatorsById(indicatorId);
            indicatorDetail.IndicatorAliases = indicatorDetail.getIndicatorAliasById(indicatorId);
            indicatorDetail.IndicatorReferences = indicatorDetail.getReferencesById(indicatorId);
            indicatorDetail.HealthSystemBlockIndicators = indicatorDetail.getHealthSystemBlocksById(indicatorId);
            indicatorDetail.StrategicDirectionIndicators = indicatorDetail.getStrategicDirectionsById(indicatorId);

            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorized = authorized;
            return View(indicatorDetail);
        }

        public ActionResult pdfIndex(Guid indicatorId)
        {

            IndicatorDetail indicatorDetail = new IndicatorDetail();
            indicatorDetail.indicator = indicatorDetail.getIndicatorById(indicatorId);
            indicatorDetail.IndicatorAggregators = indicatorDetail.getIndicatorAggregatorsById(indicatorId);
            indicatorDetail.IndicatorAliases = indicatorDetail.getIndicatorAliasById(indicatorId);
            indicatorDetail.IndicatorReferences = indicatorDetail.getReferencesById(indicatorId);
            indicatorDetail.HealthSystemBlockIndicators = indicatorDetail.getHealthSystemBlocksById(indicatorId);
            indicatorDetail.StrategicDirectionIndicators = indicatorDetail.getStrategicDirectionsById(indicatorId);

            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorized = authorized;
            return new ViewAsPdf(indicatorDetail);
        }
       
       
        public JsonResult GetAgencies()
        {
            var agencylist = db.Agencies.ToList();
            var agencydata = agencylist.Select(a => new SelectListItem { Text = a.agencyName, Value = a.agencyId.ToString() });
            return Json(agencydata, JsonRequestBehavior.AllowGet);
        }

        public JsonResult LoadAggregators(string term)
        {
            var aggregatorList = (from aggr in db.Aggregators where aggr.aggregatorDescription.ToLower().Contains(term.ToLower()) && aggr.aggregatorStatus==true select new { aggregatorName = aggr.aggregatorDescription,aggregatorId=aggr.Id });
            return Json(aggregatorList, JsonRequestBehavior.AllowGet);
        }
        
       
        //
        // GET: /ModIndicator/IndicatorDetail/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModIndicator/IndicatorDetail/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModIndicator/IndicatorDetail/Create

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
        // GET: /ModIndicator/IndicatorDetail/Edit/5

        public ActionResult Edit(Guid indicatorId)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                IndicatorDetail indicatorDetail = new IndicatorDetail();
                indicatorDetail.indicator = indicatorDetail.getIndicatorById(indicatorId);
                indicatorDetail.IndicatorAggregators = indicatorDetail.getIndicatorAggregatorsById(indicatorId);
                indicatorDetail.IndicatorAliases = indicatorDetail.getIndicatorAliasById(indicatorId);
                indicatorDetail.IndicatorReferences = indicatorDetail.getReferencesById(indicatorId);
                indicatorDetail.HealthSystemBlockIndicators = indicatorDetail.getHealthSystemBlocksById(indicatorId);
                indicatorDetail.StrategicDirectionIndicators = indicatorDetail.getStrategicDirectionsById(indicatorId);
                indicatorDetail.Aggregators = indicatorDetail.getAggregators();
                ViewBag.agencyId = new SelectList(db.Agencies, "agencyId", "agencyName");
                return View(indicatorDetail);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this resource";
                return View();
            }
           
        }

        //
        // POST: /ModIndicator/IndicatorDetail/Edit/5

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
        // GET: /ModIndicator/IndicatorDetail/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }



        //
        // POST: /ModIndicator/IndicatorDetail/Delete/5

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
