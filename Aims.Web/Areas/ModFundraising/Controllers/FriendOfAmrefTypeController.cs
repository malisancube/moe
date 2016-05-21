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
    public class FriendOfAmrefTypeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModFundraise/FriendOfAmrefType/

        public ViewResult Index()
        {
            return View(db.FriendOfAmrefTypes.ToList());
        }

        //
        // GET: /ModFundraise/FriendOfAmrefType/Details/5

        public ViewResult Details(Guid id)
        {
            FriendOfAmrefType friendofamreftype = db.FriendOfAmrefTypes.Find(id);
            return View(friendofamreftype);
        }

        //
        // GET: /ModFundraise/FriendOfAmrefType/Create

        public ActionResult Create()
        {
            return View();
        } 

        //
        // POST: /ModFundraise/FriendOfAmrefType/Create

        [HttpPost]
        public ActionResult Create(FriendOfAmrefType friendofamreftype)
        {
            if (ModelState.IsValid)
            {
                string name = db.FriendOfAmrefTypes.Where(f => f.friendOfAmrefTypeName == friendofamreftype.friendOfAmrefTypeName).Select(f => f.friendOfAmrefTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Friend of Amref Type with name [" + name + "] Exists";
                    return View("Create");
                }
                else
                {
                    friendofamreftype.friendOfAmrefTypeId = Guid.NewGuid();
                    db.FriendOfAmrefTypes.Add(friendofamreftype);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(),HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), friendofamreftype.friendOfAmrefTypeId);
                    TempData["SuccessMessage"] = "Success!!  Friend of Amref Type Added Successfully";
                    return RedirectToAction("Index");  
                }
               
            }

            return View(friendofamreftype);
        }
        
        //
        // GET: /ModFundraise/FriendOfAmrefType/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            FriendOfAmrefType friendofamreftype = db.FriendOfAmrefTypes.Find(id);
            return View(friendofamreftype);
        }

        //
        // POST: /ModFundraise/FriendOfAmrefType/Edit/5

        [HttpPost]
        public ActionResult Edit(FriendOfAmrefType friendofamreftype)
        {
            if (ModelState.IsValid)
            {
                string name = db.FriendOfAmrefTypes.Where(f => f.friendOfAmrefTypeName == friendofamreftype.friendOfAmrefTypeName && f.friendOfAmrefTypeId!=friendofamreftype.friendOfAmrefTypeId).Select(f => f.friendOfAmrefTypeName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Friend of Amref Type with name [" + name + "] Exists";
                    return View("Edit");
                }
                else
                {
                    db.Entry(friendofamreftype).State = EntityState.Modified;
                    db.SaveChanges();
                
                    TempData["SuccessMessage"] = "Success!!  Friend of Amref Type Updated Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            return View(friendofamreftype);
        }

        //
        // GET: /ModFundraise/FriendOfAmrefType/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            FriendOfAmrefType friendofamreftype = db.FriendOfAmrefTypes.Find(id);
            return View(friendofamreftype);
        }

        //
        // POST: /ModFundraise/FriendOfAmrefType/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            FriendOfAmrefType friendofamreftype = db.FriendOfAmrefTypes.Find(id);
            db.FriendOfAmrefTypes.Remove(friendofamreftype);
            db.SaveChanges();
           
            TempData["SuccessMessage"] = "Success!!  Friend of Amref Type Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}