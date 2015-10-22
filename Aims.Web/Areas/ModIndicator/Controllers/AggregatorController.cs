using System;
using System.Collections.Generic;
using System.Data;
using Systusing System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Aims.Models;
    using Aims.ViewModel;
    using Models;
{ 
    public class AggregatorController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModIndicator/Aggregator/

        public ViewResult Index()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
                List<Aggregator> a = new List<Aggregator>();
                a = db.Aggregators.ToList();
                foreach (var item in a)
                {
                    item.Disaggregators = (from ad in db.AggregatorDisaggregators where ad.aggregatorId.Equals(item.aggregatorId) select ad.Disaggregators).ToList();
                }
                ViewBag.authorized = authorized;
                return View(a);
            
            
        }

        //
        // GET: /ModIndicator/Aggregator/Details/5

        public ViewResult Details(Guid id)
        {
            Aggregator aggregator = db.Aggregators.Find(id);
            return View(aggregator);
        }

        //
        // GET: /ModIndicator/Aggregator/Create

        public ActionResult Create()
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                Aggregator a = new Aggregator();

                a.Disaggregators = db.Disaggregators.ToList();
                a.Disaggregators.Distinct();
                return View(a);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        } 

        //
        // POST: /ModIndicator/Aggregator/Create

        [HttpPost]
        public ActionResult Create(Aggregator aggregator, List<Guid> disaggregatorId)
        {
            string name = db.Aggregators.Where(a => a.aggregatorDescription == aggregator.aggregatorDescription).Select(a => a.aggregatorDescription).FirstOrDefault();
            if (!String.IsNullOrEmpty(name))
            {
                TempData["FailMessage"] = "Failed!! Aggregator with name[" + name + "] Exists";
                return View("Create");
            }
            else if (disaggregatorId == null)
            {
                Aggregator a = new Aggregator();

                a.Disaggregators = db.Disaggregators.ToList();
                a.Disaggregators.Distinct();
               
                TempData["FailMessage"] = "Failed!! You have not selected any disaggregators";
               
                return View(a);
            
            }
            else
            if (ModelState.IsValid)
            {
                aggregator.aggregatorId = Guid.NewGuid();
                if (disaggregatorId.Count > 0)
                {
                    foreach (var item in disaggregatorId)
                    { 
                        AggregatorDisaggregator ad=new AggregatorDisaggregator();
                        ad.aggregatorDisaggregatorId=Guid.NewGuid();
                        ad.aggregatorId=aggregator.aggregatorId;
                        ad.disaggregatorId=item;
                        db.AggregatorDisaggregators.Add(ad);
                        al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), ad.aggregatorDisaggregatorId);
                    }
                }
                db.Aggregators.Add(aggregator);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), aggregator.aggregatorId);
                TempData["SuccessMessage"] = "Success!! Aggregator Added Successfully";
                return RedirectToAction("Index");  
            }

            return View(aggregator);
        }
        public ActionResult Deactivate(Guid aggregatorId)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                Aggregator aggregator = db.Aggregators.Find(aggregatorId);
                aggregator.aggregatorStatus = false;
                db.Entry(aggregator).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to deactivate this resource";
                return RedirectToAction("Index");
            }
            
        }
        public ActionResult Activate(Guid aggregatorId)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                Aggregator aggregator = db.Aggregators.Find(aggregatorId);
                aggregator.aggregatorStatus = true;
                db.Entry(aggregator).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to activate this resource";
                return RedirectToAction("Index");
            }
        }
        
        //
        // GET: /ModIndicator/Aggregator/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                Aggregator aggregator = db.Aggregators.Find(id);
                aggregator.Disaggregators = (from d in db.Disaggregators select d).ToList();
                aggregator.Disaggregators.Distinct();
                return View(aggregator);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this resource";
                return RedirectToAction("Index");
            }
            
        }

        //
        // POST: /ModIndicator/Aggregator/Edit/5

        [HttpPost]
        public ActionResult Edit(Aggregator aggregator, List<Guid> disaggregatorId)
        {
            string name = db.Aggregators.Where(a => a.aggregatorDescription == aggregator.aggregatorDescription && a.aggregatorId!=aggregator.aggregatorId).Select(a => a.aggregatorDescription).FirstOrDefault();
            if (!String.IsNullOrEmpty(name))
            {
                TempData["FailMessage"] = "Failed!! Aggregator with name[" + name + "] Exists";
                return View("Create");
            } else
            if (ModelState.IsValid)
            {
                
                if (disaggregatorId.Count > 0)
                {
                    List<AggregatorDisaggregator> ag = db.AggregatorDisaggregators.Where(a => a.aggregatorId == aggregator.aggregatorId).ToList();
                 //  ag.
                    foreach (var item in disaggregatorId)
                    {
                        AggregatorDisaggregator ad= new AggregatorDisaggregator();

                        ad = db.AggregatorDisaggregators.Where(a => a.disaggregatorId.Equals(item) && a.aggregatorId.Equals(aggregator.aggregatorId)).FirstOrDefault();
                        if(ad==null)
                        {
                            ad = new AggregatorDisaggregator();
                            ad.disaggregatorId = item;
                            ad.aggregatorId = aggregator.aggregatorId;
                            ad.aggregatorDisaggregatorId = Guid.NewGuid();
                            db.AggregatorDisaggregators.Add(ad);
                            db.SaveChanges();
                        }
                    }
                }
                db.Entry(aggregator).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(aggregator);
        }

        //
        // GET: /ModIndicator/Aggregator/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorized = usermanager.authorizeIndicatorManager(HttpContext.User.Identity.Name.ToString());
            if (authorized == true)
            {
                Aggregator aggregator = db.Aggregators.Find(id);
                aggregator.Disaggregators = (from ad in db.AggregatorDisaggregators where ad.aggregatorId.Equals(id) select ad.Disaggregators).ToList();
                return View(aggregator);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this resource";
                return RedirectToAction("Index");
            }
            
        }

        //
        // POST: /ModIndicator/Aggregator/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            Aggregator aggregator = db.Aggregators.Find(id);

            List<AggregatorDisaggregator> ad = db.AggregatorDisaggregators.Where(a => a.aggregatorId.Equals(aggregator.aggregatorId)).ToList();
            if (ad.Count > 0)
            {
                foreach (var item in ad)
                {
                    db.AggregatorDisaggregators.Remove(item);
                    db.SaveChanges();
                }
            }
            db.Aggregators.Remove(aggregator);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}