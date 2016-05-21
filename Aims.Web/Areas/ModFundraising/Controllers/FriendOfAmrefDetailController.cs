using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModFundraise.ViewModels;


namespace Aims.Areas.ModFundraise.Controllers
{
    public class FriendOfAmrefDetailController : AimsController
    {
        //
        // GET: /ModFundraise/FriendOfAmrefDetail/

        public ActionResult Index(Guid friendOfAmrefId)
        {
            FriendOfAmrefDetail fad = new FriendOfAmrefDetail();
            fad.friendOfAmref = fad.getFriendById(friendOfAmrefId);
            fad.friendOfAmrefContacts = fad.getFriendContactById(friendOfAmrefId);
            fad.fundRaisingActions = fad.getFundraisingActionById(friendOfAmrefId);
            fad.friendOrganisationContact = fad.getOrganisationContactPersonById(friendOfAmrefId);
            fad.friendExternalContacts = fad.getExternalContactById(friendOfAmrefId);
            return View(fad);
        }

        //
        // GET: /ModFundraise/FriendOfAmrefDetail/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModFundraise/FriendOfAmrefDetail/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /ModFundraise/FriendOfAmrefDetail/Create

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
        // GET: /ModFundraise/FriendOfAmrefDetail/Edit/5

        public ActionResult Edit(Guid friendOfAmrefId)
        {
            FriendOfAmrefDetail fad = new FriendOfAmrefDetail();
            fad.friendOfAmref = fad.getFriendById(friendOfAmrefId);
            fad.friendOfAmrefContacts = fad.getFriendContactById(friendOfAmrefId);
            fad.fundRaisingActions = fad.getFundraisingActionById(friendOfAmrefId);
            fad.friendOrganisationContact = fad.getOrganisationContactPersonById(friendOfAmrefId);
            fad.friendExternalContacts = fad.getExternalContactById(friendOfAmrefId);
            return View(fad);
        }

        //
        // POST: /ModFundraise/FriendOfAmrefDetail/Edit/5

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
        // GET: /ModFundraise/FriendOfAmrefDetail/Delete/5
 
        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModFundraise/FriendOfAmrefDetail/Delete/5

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
