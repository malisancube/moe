using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Models;
using Aims.Areas.ModFundraise.ViewModels;

namespace Aims.Areas.ModFundraise.Controllers
{
    public class OrganisationDetailController : AimsController
    {
        //
        // GET: /ModFundraise/OrganisationDetail/
        AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();

        public ActionResult Index(Guid organisationId)
        {
            OrganisationDetail od = new OrganisationDetail();
           od.ContactPerson = od.getFoaContactPersonByOrgId(organisationId);
            od.OrganisationContacts = od.getAllOrganisationContactsbyOrgId(organisationId);
            od.OrganisationActivities = od.getAllOrganisationActivityByOrgId(organisationId);
            od.Organisations = db.Organisations.Find(organisationId); 
            
            return View(od);
        }
        public JsonResult LoadUsers(string term)
        {

            var userList = (from user in db.People where user.LastName.StartsWith(term) || user.FirstMidName.StartsWith(term) select new { fullNames = user.LastName + ", " + user.FirstMidName }).Distinct().ToList();

            return this.Json(userList, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadAmrefFriends(string term)
        {
            var friendList = (from fr in db.FriendOfAmrefs where fr.friendOfAmrefName.ToLower().StartsWith(term.ToLower()) select new { friendName = fr.friendOfAmrefName }).ToList();
            return Json(friendList, JsonRequestBehavior.AllowGet);
        }

        //
        // GET: /ModFundraise/OrganisationDetail/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModFundraise/OrganisationDetail/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /ModFundraise/OrganisationDetail/Create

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
        // GET: /ModFundraise/OrganisationDetail/Edit/5
 
        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModFundraise/OrganisationDetail/Edit/5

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
        // GET: /ModFundraise/OrganisationDetail/Delete/5
 
        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModFundraise/OrganisationDetail/Delete/5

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
