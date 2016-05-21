using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using Aims.ViewModel;

namespace Aims.Areas.ModBusinessPlan.Controllers
{ 
    public class FocusAreaController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager usermanager = new UserManager();

        //
        // GET: /ModBusinessPlan/FocusArea/

        public ViewResult Index()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            var focusareas = db.FocusAreas.Include(f => f.StrategicDirectionObjetives);
            return View(focusareas.ToList());
        }

        //
        // GET: /ModBusinessPlan/FocusArea/Details/5

        public ViewResult Details(Guid id)
        {
            FocusArea focusarea = db.FocusAreas.Find(id);
            return View(focusarea);
        }
        public JsonResult LoadStrategicDirections(string term)
        {
            var sdlist = (from sd in db.StrategicDirections where sd.strategicDirectionName.ToLower().Contains(term.ToLower()) || sd.StrategicDirectionNumber.Contains(term) && sd.strategicDirectionStatus == true select new { sdName = sd.strategicDirectionName, sdValue = sd.strategicDirectionId }).Distinct().ToList();
            return Json(sdlist, JsonRequestBehavior.AllowGet);
        }
        //
        // GET: /ModBusinessPlan/FocusArea/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections.Where(sd => sd.strategicDirectionStatus == true).OrderBy(s => s.StrategicDirectionNumber), "strategicDirectionId", "strategicDirectionName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to add a focus area";
                return View();
            }
            
        } 

        //
        // POST: /ModBusinessPlan/FocusArea/Create

        [HttpPost]
        public ActionResult Create(FocusArea focusarea)
        {
            if (ModelState.IsValid)
            {
                string faName = db.FocusAreas.Where(f => f.focusAreaName == focusarea.focusAreaName).Select(f => f.focusAreaName).FirstOrDefault();
               // string sdName = db.StrategicDirections.Where(s => s.strategicDirectionName == focusarea.StrategicDirectionName).Select(s => s.strategicDirectionName).FirstOrDefault();
               // string activeSD = db.StrategicDirections.Where(sd => sd.strategicDirectionName == focusarea.StrategicDirectionName && sd.strategicDirectionStatus == false).Select(sd => sd.strategicDirectionName).FirstOrDefault();
                //if (String.IsNullOrEmpty(sdName))
                //{
                //    TempData["FailMessage"] = "Failed!! Please select a valid Strategic Direction";
                //    return View("Create");
                //}
                if (!String.IsNullOrEmpty(faName))
                {
                    TempData["FailMessage"] = "Failed!! Focus Area with Name [" + faName + "] Exists.";
                    return View("Create");
                }
                //if (!String.IsNullOrEmpty(faName))
                //{
                //    TempData["WarningMessage"] = "The Strategic Direction [" + activeSD + "] is Unavailable.";
                //    return View("Create");
                //}
                else
                {
                    focusarea.focusAreaId = Guid.NewGuid();
                   // focusarea.strategicDirectionId = focusarea.setSDId();
                    db.FocusAreas.Add(focusarea);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Focus Area Added Successfully";
                    return RedirectToAction("Index");  
                }
               
            }

            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections.Where(sd=>sd.strategicDirectionStatus==true), "strategicDirectionId", "strategicDirectionName", focusarea.StrategicDirectionObjetives.BusinessPlanStrategicDirections.strategicDirectionId);
            return View(focusarea);
        }
        public ActionResult Deactivate(Guid focusAreaId)
        {
            FocusArea focusarea = db.FocusAreas.Find(focusAreaId);
            focusarea.focusAreaStatus = false;
            db.Entry(focusarea).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Activate(Guid focusAreaId)
        {
            FocusArea focusarea = db.FocusAreas.Find(focusAreaId);
            focusarea.focusAreaStatus = true;
            db.Entry(focusarea).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        //
        // GET: /ModBusinessPlan/FocusArea/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                FocusArea focusarea = db.FocusAreas.Find(id);
                ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections.Where(sd => sd.strategicDirectionStatus == true), "strategicDirectionId", "strategicDirectionName", focusarea.StrategicDirectionObjetives.BusinessPlanStrategicDirections.strategicDirectionId);
                return View(focusarea);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to edit a focus area";
                return View();
            }
            
        }

        //
        // POST: /ModBusinessPlan/FocusArea/Edit/5

        [HttpPost]
        public ActionResult Edit(FocusArea focusarea)
        {
            if (ModelState.IsValid)
            {
                string faName = db.FocusAreas.Where(f => f.focusAreaName == focusarea.focusAreaName && f.focusAreaId!=focusarea.focusAreaId).Select(f => f.focusAreaName).FirstOrDefault();
               // string sdName = db.StrategicDirections.Where(s => s.strategicDirectionName == focusarea.StrategicDirectionName).Select(s => s.strategicDirectionName).FirstOrDefault();
               // string activeSD = db.StrategicDirections.Where(sd => sd.strategicDirectionName == focusarea.StrategicDirectionName && sd.strategicDirectionStatus == false).Select(sd => sd.strategicDirectionName).FirstOrDefault();
                //if (String.IsNullOrEmpty(sdName))
                //{
                //    TempData["FailMessage"] = "Failed!! Please select a valid Strategic Direction";
                //    return View("Edit");
                //}
                if (!String.IsNullOrEmpty(faName))
                {
                    TempData["FailMessage"] = "Failed!! Focus Area with Name [" + faName + "] Exists.";
                    return View("Edit");
                }
                //if (!String.IsNullOrEmpty(faName))
                //{
                //    TempData["WarningMessage"] = "The Strategic Direction [" + activeSD + "] is Unavailable.";
                //    return View("Edit");
                //}
                else
                {
                   // focusarea.strategicDirectionId = focusarea.setSDId();
                    db.Entry(focusarea).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Success!! Focus Area Updated Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections.Where(sd=>sd.strategicDirectionStatus==true), "strategicDirectionId", "strategicDirectionName", focusarea.StrategicDirectionObjetives.BusinessPlanStrategicDirections.strategicDirectionId);
            return View(focusarea);
        }

        //
        // GET: /ModBusinessPlan/FocusArea/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeHQAdmin(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                FocusArea focusarea = db.FocusAreas.Find(id);
                ViewBag.strategicDirectionId = new SelectList(db.StrategicDirections.Where(sd => sd.strategicDirectionStatus == true), "strategicDirectionId", "strategicDirectionName", focusarea.StrategicDirectionObjetives.BusinessPlanStrategicDirections.strategicDirectionId);
                return View(focusarea);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to delete a focus area";
                return View();
            }
            
        }

        //
        // POST: /ModBusinessPlan/FocusArea/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            FocusArea focusarea = db.FocusAreas.Find(id);
            db.FocusAreas.Remove(focusarea);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Focus Area Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}