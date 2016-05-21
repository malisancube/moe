using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using Aims.ViewModel;

namespace Aims.Areas.ModIndicator.Controllers
{ 
    public class IndicatorAggregatorController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModIndicator/IndicatorAggregator/

        public ViewResult Index()
        {
            var indicatoraggregators = db.IndicatorAggregators.Include(i => i.Aggregators).Include(i => i.Indicators);
            return View(indicatoraggregators.ToList());
        }

        //
        // GET: /ModIndicator/IndicatorAggregator/Details/5

        public ViewResult Details(Guid id)
        {
            IndicatorAggregator indicatoraggregator = db.IndicatorAggregators.Find(id);
            return View(indicatoraggregator);
        }

        //
        // GET: /ModIndicator/IndicatorAggregator/Create

        public ActionResult Create()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                TempData["Authorised"] = "Please access this module through Indicator Profile";
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not authorised to access this resource";
                return View();
            }
           
        } 

        //
        // POST: /ModIndicator/IndicatorAggregator/Create

        [HttpPost]
        public ActionResult Create(IndicatorAggregator indicatoraggregator, string aggregatorName, Guid officeId)
        {
            ViewBag.officeId = officeId;
            string name = db.Aggregators.Where(a => a.aggregatorDescription == aggregatorName && a.aggregatorStatus == true).Select(a => a.aggregatorDescription).FirstOrDefault();
            string name1 = db.Aggregators.Where(a => a.aggregatorDescription == aggregatorName && a.aggregatorStatus == false).Select(a => a.aggregatorDescription).FirstOrDefault();
            var emp = db.Aggregators.Find(indicatoraggregator.aggregatorId);

            if (!String.IsNullOrEmpty(name) && emp == null)
            {
                indicatoraggregator.aggregatorId = db.Aggregators.Where(a => a.aggregatorDescription == name).Select(a => a.Id).FirstOrDefault();
                string ic = db.IndicatorAggregators.Where(i => i.aggregatorId == indicatoraggregator.aggregatorId && i.indicatorId == indicatoraggregator.indicatorId).Select(i => i.Aggregators.aggregatorDescription).FirstOrDefault();
                if (!String.IsNullOrEmpty(ic))
                {
                    TempData["FailMessage"] = "Failed!! Indicator Aggregator with name[" + ic + "] Exists";
                    return RedirectToAction("EditIndicatorDetail", "Indicator", new { indicatorId = indicatoraggregator.indicatorId, officeId=officeId });
                }
                else
                {
                    indicatoraggregator.indicatorAggregatorId = Guid.NewGuid();
                    //indicatoraggregator.aggregatorId = indicatoraggregator.setAggregatorId();
                    db.IndicatorAggregators.Add(indicatoraggregator);
                    db.SaveChanges();

                    List<AggregatorDisaggregator> ad = new List<AggregatorDisaggregator>();
                    ad = db.AggregatorDisaggregators.Where(a => a.aggregatorId.Equals(indicatoraggregator.aggregatorId)).ToList();
                    if (ad.Count > 0)
                    {
                        foreach (var item in ad)
                        {
                            IndicatorDisaggregator id = new IndicatorDisaggregator();
                            id.indicatorDisaggregatorId = Guid.NewGuid();
                            id.disaggregatorId = item.disaggregatorId;
                            id.indicatorId = indicatoraggregator.indicatorId;
                            db.IndicatorDisaggregators.Add(id);
                            db.SaveChanges();

                        }
                    }
                    TempData["SuccessMessage"] = "Success!!  Indicator Aggregator Added Successfully";
                    return RedirectToAction("EditIndicatorDetail", "Indicator", new { indicatorId = indicatoraggregator.indicatorId, officeId=officeId });  
                }
            }
            if (!String.IsNullOrEmpty(name1) && emp == null)
            {
                TempData["FailMessage"] = "Failed!! Aggregator is in active";
                return RedirectToAction("EditIndicatorDetail", "Indicator", new { indicatorId = indicatoraggregator.indicatorId });
            }
            if (String.IsNullOrEmpty(name) && String.IsNullOrEmpty(name1) && emp == null)
            {
                TempData["WarningMessage"] = "Failed!! The Aggregator you entered is unavailable in the database.";
                return RedirectToAction("EditIndicatorDetail", "Indicator", new { indicatorId = indicatoraggregator.indicatorId });
            }
            if (emp != null)
            {
                var aggregatorId = indicatoraggregator.aggregatorId;
                string s1 = db.IndicatorAggregators.Where(a => a.aggregatorId == indicatoraggregator.aggregatorId && a.indicatorId == indicatoraggregator.indicatorId).Select(a => a.Aggregators.aggregatorDescription).FirstOrDefault();
                string s2 = db.Aggregators.Where(a => a.Id == indicatoraggregator.aggregatorId && a.aggregatorStatus == false).Select(a => a.aggregatorDescription).FirstOrDefault();

                if (aggregatorId == null)
                {
                    TempData["FailMessage"] = "Failed!! You have entered invalid aggregator";
                    return RedirectToAction("EditIndicatorDetail", "Indicator", new { indicatorId = indicatoraggregator.indicatorId, officeId=officeId });
                }
                if (!String.IsNullOrEmpty(s1))
                {
                    TempData["FailMessage"] = "Failed!! Indicator Aggregator with name[" + s1 + "] Exists";
                    return RedirectToAction("EditIndicatorDetail", "Indicator", new { indicatorId = indicatoraggregator.indicatorId, officeId=officeId });
                }
                if (!String.IsNullOrEmpty(s2))
                {
                    TempData["FailMessage"] = "Failed!! Aggregator with name[" + s2 + "] is inactive";
                    return RedirectToAction("EditIndicatorDetail", "Indicator", new { indicatorId = indicatoraggregator.indicatorId, officeId=officeId });
                }
                else
                {
                    indicatoraggregator.indicatorAggregatorId = Guid.NewGuid();
                    //indicatoraggregator.aggregatorId = indicatoraggregator.setAggregatorId();
                    db.IndicatorAggregators.Add(indicatoraggregator);
                    db.SaveChanges();

                    List<AggregatorDisaggregator> ad = new List<AggregatorDisaggregator>();
                    ad = db.AggregatorDisaggregators.Where(a => a.aggregatorId.Equals(indicatoraggregator.aggregatorId)).ToList();
                    if (ad.Count > 0)
                    {
                        foreach (var item in ad)
                        {
                            IndicatorDisaggregator id = new IndicatorDisaggregator();
                            id.indicatorDisaggregatorId = Guid.NewGuid();
                            id.disaggregatorId = item.disaggregatorId;
                            id.indicatorId = indicatoraggregator.indicatorId;
                            db.IndicatorDisaggregators.Add(id);
                            db.SaveChanges();

                        }
                    }
                    TempData["SuccessMessage"] = "Success!!  Indicator Aggregator Added Successfully";
                    return RedirectToAction("EditIndicatorDetail", "Indicator", new { indicatorId = indicatoraggregator.indicatorId ,officeId=officeId});  
                }
                
            }
            
            return View(indicatoraggregator);
        }
        
        //
        // GET: /ModIndicator/IndicatorAggregator/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                TempData["Authorised"] = "Please access this module through Indicator Profile";
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not authorised to access this resource";
                return View();
            }
        }

        //
        // POST: /ModIndicator/IndicatorAggregator/Edit/5

        [HttpPost]
        public ActionResult Edit(IndicatorAggregator indicatoraggregator)
        {
            if (ModelState.IsValid)
            {
              //  indicatoraggregator.aggregatorId = indicatoraggregator.setAggregatorId();
                db.Entry(indicatoraggregator).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("EditIndicatorDetail", "Indicator", new { indicatorId = indicatoraggregator.indicatorId });
            }
            ViewBag.aggregatorId = new SelectList(db.Aggregators, "aggregatorId", "aggregatorDescription", indicatoraggregator.aggregatorId);
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", indicatoraggregator.indicatorId);
            return View(indicatoraggregator);
        }

        //
        // GET: /ModIndicator/IndicatorAggregator/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                TempData["Authorised"] = "Please access this module through Indicator Profile";
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not authorised to access this resource";
                return View();
            }
        }

        //
        // POST: /ModIndicator/IndicatorAggregator/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            




            IndicatorAggregator indicatoraggregator = db.IndicatorAggregators.Find(id);



            List<AggregatorDisaggregator> ad = new List<AggregatorDisaggregator>();
            ad = db.AggregatorDisaggregators.Where(a => a.aggregatorId.Equals(indicatoraggregator.aggregatorId)).ToList();
            if (ad.Count > 0)
            {
                foreach (var item in ad)
                {
                    IndicatorDisaggregator indicatordisaggregator = db.IndicatorDisaggregators.Where(idisagg => idisagg.disaggregatorId.Equals(item.disaggregatorId)).FirstOrDefault();
                    db.IndicatorDisaggregators.Remove(indicatordisaggregator);
                    db.SaveChanges();

                }
            }
            
            
            
            db.IndicatorAggregators.Remove(indicatoraggregator);
            db.SaveChanges();
            return RedirectToAction("EditIndicatorDetail", "Indicator", new { indicatorId = indicatoraggregator.indicatorId });

        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}