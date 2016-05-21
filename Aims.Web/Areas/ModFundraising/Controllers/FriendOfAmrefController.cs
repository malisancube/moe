using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModFundraise.Models;
using Aims.Models;
using System.Reflection;
using Aims.Areas.ModFundraising.Models;

namespace Aims.Areas.ModFundraise.Controllers
{ 
    public class FriendOfAmrefController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModFundraise/FriendOfAmref/

        public ViewResult Index()
        {
            var friendofamrefs = db.FriendOfAmrefs.Include(f => f.Countries).Include(f => f.FriendOfAmrefTypes);
            return View(friendofamrefs.ToList());
        }

        public JsonResult LoadUsers(string term)
        {

            var userList = (from user in db.People where user.LastName.StartsWith(term) || user.FirstMidName.StartsWith(term) select new { fullNames = user.LastName + ", " + user.FirstMidName }).Distinct().ToList();
           
            return this.Json(userList, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadCountries(string term)
        {
            var countrylist = (from country in db.Countries where country.countryName.ToLower().Contains(term.ToLower()) && country.countryActive == true select new { countryName = country.countryName }).ToList();
            return Json(countrylist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetFriendTypes()
        {
            var friendlist = db.FriendOfAmrefTypes.Where(fr => fr.friendTypeActive == true).ToList();
            var frienddata = friendlist.Select(fd => new SelectListItem { Text = fd.friendOfAmrefTypeName, Value = fd.friendOfAmrefTypeId.ToString() });
            return Json(frienddata, JsonRequestBehavior.AllowGet);
        }
        //
        // GET: /ModFundraise/FriendOfAmref/Details/5

        public ViewResult Details(Guid id)
        {
            FriendOfAmref friendofamref = db.FriendOfAmrefs.Find(id);
            return View(friendofamref);
        }

        //
        // GET: /ModFundraise/FriendOfAmref/Create

        public ActionResult Create()
        {
            ViewBag.countryId = new SelectList(db.Countries, "Id", "countryName");
            ViewBag.friendOfAmrefTypeId = new SelectList(db.FriendOfAmrefTypes, "friendOfAmrefTypeId", "friendOfAmrefTypeName");
            return View();
        } 

        //
        // POST: /ModFundraise/FriendOfAmref/Create

        [HttpPost]
        public ActionResult Create(FriendOfAmref friendofamref)
        {
            if (ModelState.IsValid)
            {
                string name = db.FriendOfAmrefs.Where(f => f.friendOfAmrefName == friendofamref.friendOfAmrefName && f.CountryName == friendofamref.CountryName).Select(f => f.friendOfAmrefName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Friend of Amref with name [" + name + "] from this country ["+friendofamref.CountryName+"]";
                    ViewBag.friendOfAmrefTypeId = new SelectList(db.FriendOfAmrefTypes, "friendOfAmrefTypeId", "friendOfAmrefTypeName");
                    return View("Create");
                }
                else
                {
                    friendofamref.friendOfAmrefId = Guid.NewGuid();
                    friendofamref.personId = friendofamref.setPersonId();
                    friendofamref.countryId = friendofamref.setCountryId();
                    db.FriendOfAmrefs.Add(friendofamref);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), friendofamref.friendOfAmrefId);
                    TempData["SuccessMessage"] = "Success!!  Friend of Amref Added Successfully";
                    return RedirectToAction("Edit", "FriendOfAmrefDetail", new { friendOfAmrefId = friendofamref.friendOfAmrefId });  
                }
                
            }

            ViewBag.countryId = new SelectList(db.Countries, "Id", "countryName", friendofamref.countryId);
            ViewBag.friendOfAmrefTypeId = new SelectList(db.FriendOfAmrefTypes, "friendOfAmrefTypeId", "friendOfAmrefTypeName", friendofamref.friendOfAmrefTypeId);
            return View(friendofamref);
        }
        
        //
        // GET: /ModFundraise/FriendOfAmref/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            FriendOfAmref friendofamref = db.FriendOfAmrefs.Find(id);
            ViewBag.countryId = new SelectList(db.Countries, "Id", "countryName", friendofamref.countryId);
            ViewBag.friendOfAmrefTypeId = new SelectList(db.FriendOfAmrefTypes, "friendOfAmrefTypeId", "friendOfAmrefTypeName", friendofamref.friendOfAmrefTypeId);
            return View(friendofamref);
        }

        //
        // POST: /ModFundraise/FriendOfAmref/Edit/5

        [HttpPost]
        public ActionResult Edit(FriendOfAmref friendofamref)
        {
            if (ModelState.IsValid)
            {
                string name = db.FriendOfAmrefs.Where(f => f.friendOfAmrefName == friendofamref.friendOfAmrefName && f.CountryName == friendofamref.CountryName && f.friendOfAmrefId!=friendofamref.friendOfAmrefId).Select(f => f.friendOfAmrefName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Friend of Amref with name [" + name + "] from this country [" + friendofamref.CountryName + "]";
                    ViewBag.friendOfAmrefTypeId = new SelectList(db.FriendOfAmrefTypes, "friendOfAmrefTypeId", "friendOfAmrefTypeName");
                    return View("Edit");
                }
                else
                {
                    friendofamref.personId = friendofamref.setPersonId();
                    friendofamref.countryId = friendofamref.setCountryId();
                    db.Entry(friendofamref).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), friendofamref.friendOfAmrefId);
                    TempData["SuccessMessage"] = "Success!!  Friend of Amref Updated Successfully";
                    return RedirectToAction("Edit", "FriendOfAmrefDetail", new { friendOfAmrefId = friendofamref.friendOfAmrefId });  
                }
                
            }
            ViewBag.countryId = new SelectList(db.Countries, "Id", "countryName", friendofamref.countryId);
            ViewBag.friendOfAmrefTypeId = new SelectList(db.FriendOfAmrefTypes, "friendOfAmrefTypeId", "friendOfAmrefTypeName", friendofamref.friendOfAmrefTypeId);
            return View(friendofamref);
        }

        //
        // GET: /ModFundraise/FriendOfAmref/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            FriendOfAmref friendofamref = db.FriendOfAmrefs.Find(id);
            return View(friendofamref);
        }

        //
        // POST: /ModFundraise/FriendOfAmref/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            FriendOfAmref friendofamref = db.FriendOfAmrefs.Find(id);
            db.FriendOfAmrefs.Remove(friendofamref);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), friendofamref.friendOfAmrefId);
            TempData["SuccessMessage"] = "Success!!  Friend of Amref Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}