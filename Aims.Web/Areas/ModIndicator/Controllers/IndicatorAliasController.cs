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
    public class IndicatorAliasController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModIndicator/IndicatorAlias/

        public ViewResult Index()
        {
            var indicatoralias = db.IndicatorAlias.Include(i => i.Indicators);
            return View(indicatoralias.ToList());
        }

        //
        // GET: /ModIndicator/IndicatorAlias/Details/5

        public ViewResult Details(Guid id)
        {
            IndicatorAlias indicatoralias = db.IndicatorAlias.Find(id);
            return View(indicatoralias);
        }

        //
        // GET: /ModIndicator/IndicatorAlias/Create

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
        // POST: /ModIndicator/IndicatorAlias/Create

        [HttpPost]
        public ActionResult Create(IndicatorAlias indicatoralias)
        {
            if (ModelState.IsValid)
            {
                indicatoralias.indicatorAliasId = Guid.NewGuid();
                db.IndicatorAlias.Add(indicatoralias);
                db.SaveChanges();
                return RedirectToAction("Edit", "IndicatorDetail", new { indicatorId=indicatoralias.indicatorId});  
            }

            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", indicatoralias.indicatorId);
            return View(indicatoralias);
        }
        
        //
        // GET: /ModIndicator/IndicatorAlias/Edit/5
 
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
        // POST: /ModIndicator/IndicatorAlias/Edit/5

        [HttpPost]
        public ActionResult Edit(IndicatorAlias indicatoralias)
        {
            if (ModelState.IsValid)
            {
                db.Entry(indicatoralias).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Edit", "IndicatorDetail", new { indicatorId = indicatoralias.indicatorId }); 
            }
            ViewBag.indicatorId = new SelectList(db.Indicators, "indicatorId", "indicatorName", indicatoralias.indicatorId);
            return View(indicatoralias);
        }

        //
        // GET: /ModIndicator/IndicatorAlias/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            IndicatorAlias indicatoralias = db.IndicatorAlias.Find(id);
            return View(indicatoralias);
        }

        //
        // POST: /ModIndicator/IndicatorAlias/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            IndicatorAlias indicatoralias = db.IndicatorAlias.Find(id);
            db.IndicatorAlias.Remove(indicatoralias);
            db.SaveChanges();
            return RedirectToAction("Edit", "IndicatorDetail", new { indicatorId = indicatoralias.indicatorId });
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}