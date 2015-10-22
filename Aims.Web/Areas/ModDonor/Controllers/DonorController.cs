using System;
using System.Collections.Generic;
using System.Data;
using using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;
    using ViewModel;ing Aims.Areas.ModProject.Models;

namespace Aims.Areas.ModDonor.Controllers
{ 
    public class DonorController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        private UserManager usermanager = new UserManager();
        //
        // GET: /ModDonor/Donor/

        public ViewResult Index()
        {
            
            var donors = db.Donors.Include(d => d.DonorCategoryTypes).OrderBy(d=>d.donorName);
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            ViewBag.authorised = authorised;
            return View(donors.ToList());
        }

        //
        // GET: /ModDonor/Donor/Details/5

        public ViewResult Details(Guid id)
        {
            Donor donor = db.Donors.Find(id);
            return View(donor);
        }

        //
        // GET: /ModDonor/Donor/Create

        public ActionResult Create()
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                ViewBag.donorCategoryTypeId = new SelectList(db.DonorCategoryTypes.Where(d => d.categoryStatus == true).OrderBy(d => d.categoryName), "donorCategoryTypeId", "categoryName");
                return View();
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
           
        } 

        //
        // POST: /ModDonor/Donor/Create

        [HttpPost]
        public ActionResult Create(Donor donor)
        {
            if (ModelState.IsValid)
            {
                string donorName = db.Donors.Where(d => d.donorName == donor.donorName).Select(d => d.donorName).FirstOrDefault();
                if (!String.IsNullOrEmpty(donorName))
                {
                    TempData["FailMessage"] = "Failed!! Donor with name [" + donorName + "] Exists";
                    ViewBag.donorCategoryTypeId = new SelectList(db.DonorCategoryTypes.Where(d => d.categoryStatus == true).OrderBy(d => d.categoryName), "donorCategoryTypeId", "categoryName");

                    return View("Create");
                }
                else
                {
                    donor.donorId = Guid.NewGuid();
                    db.Donors.Add(donor);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), donor.donorId);
                    TempData["SuccessMessage"] = "Success!! Donor Added Successfully";
                    return RedirectToAction("Index");  
                }
                 
            }

            ViewBag.donorCategoryTypeId = new SelectList(db.DonorCategoryTypes.Where(d => d.categoryStatus == true), "donorCategoryTypeId", "categoryName", donor.donorCategoryTypeId);
            return View(donor);
        }
        public ActionResult Deactivate(Guid donorId)
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Donor donor = db.Donors.Find(donorId);
                donor.donorActive = false;
                db.Entry(donor).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to deactivate this module";
                return View("Index");
            }
           
        }
        public ActionResult Activate(Guid donorId)
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Donor donor = db.Donors.Find(donorId);
                donor.donorActive = true;
                db.Entry(donor).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["FailMessage"] = "You are not Authorised to activate this module";
                return View("Index");
            }
            
        }
        //
        // GET: /ModDonor/Donor/Edit/5

        public ActionResult MergeDonor()
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                List<Donor> donor = db.Donors.ToList();
                ViewBag.parentDonor = new SelectList(db.Donors, "donorId", "donorName");
                return View(donor);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        
        }

        [HttpPost]
        public ActionResult MergeDonor(Guid parentDonor, List<Guid> childDonors)
        {

            Donor donor = db.Donors.Find(parentDonor);
           
                foreach (var item in childDonors)
                {
                    List<ProposalDonor> pr = db.ProposalDonors.Where(p => p.donorId.Equals(item)).ToList();
                    List<ProjectDonor> pj = db.ProjectDonors.Where(pct => pct.donorId.Equals(item)).ToList();
                    foreach (var propDonor in pr)
                    {
                        if (propDonor.donorId != parentDonor)
                        {
                            propDonor.donorId = parentDonor;
                            db.Entry(propDonor).State = EntityState.Modified;
                            db.SaveChanges();
                        }
                        


                    }

                    foreach (var projDonor in pj)
                    {
                        if (projDonor.donorId != parentDonor)
                        {
                            projDonor.donorId = parentDonor;
                            db.Entry(projDonor).State = EntityState.Modified;
                            db.SaveChanges();
                        }
                        


                    }

                    
                        Donor d = db.Donors.Find(item);
                        db.Donors.Remove(d);
                        db.SaveChanges();
                        
                    
                }
                //int a=0;


                return RedirectToAction("MergeDonor");
           

           // return View();
        
        }
        public ActionResult Edit(Guid id)
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Donor donor = db.Donors.Find(id);
                ViewBag.donorCategoryTypeId = new SelectList(db.DonorCategoryTypes.Where(d => d.categoryStatus == true).OrderBy(d=>d.categoryName), "donorCategoryTypeId", "categoryName", donor.donorCategoryTypeId);
                return View(donor);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
            
        }

        //
        // POST: /ModDonor/Donor/Edit/5

        [HttpPost]
        public ActionResult Edit(Donor donor)
        {
            if (ModelState.IsValid)
            {
                string donorName = db.Donors.Where(d => d.donorName == donor.donorName && d.donorId!=donor.donorId).Select(d => d.donorName).FirstOrDefault();
                if (!String.IsNullOrEmpty(donorName))
                {
                    TempData["FailMessage"] = "Failed!! Donor with name [" + donorName + "] Exists";
                    ViewBag.donorCategoryTypeId = new SelectList(db.DonorCategoryTypes.Where(d => d.categoryStatus == true).OrderBy(d=>d.categoryName), "donorCategoryTypeId", "categoryName", donor.donorCategoryTypeId);
                    return View("Edit");
                }
                else
                {
                    db.Entry(donor).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), donor.donorId);
                    TempData["SuccessMessage"] = "Success!! Donor Updated Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            ViewBag.donorCategoryTypeId = new SelectList(db.DonorCategoryTypes.Where(d => d.categoryStatus == true), "donorCategoryTypeId", "categoryName", donor.donorCategoryTypeId);
            return View(donor);
        }

        //
        // GET: /ModDonor/Donor/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            bool authorised = usermanager.authorizeDonor(HttpContext.User.Identity.Name.ToString());
            if (authorised == true)
            {
                Donor donor = db.Donors.Find(id);
               // ViewBag.donorCategoryTypeId = new SelectList(db.DonorCategoryTypes.Where(d => d.categoryStatus == true).OrderBy(d => d.categoryName), "donorCategoryTypeId", "categoryName", donor.donorCategoryTypeId);
                return View(donor);
            }
            else
            {
                TempData["UnAuthorised"] = "You are not Authorised to access this module";
                return View();
            }
        }

        //
        // POST: /ModDonor/Donor/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            Donor donor = db.Donors.Find(id);
            db.Donors.Remove(donor);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), donor.donorId);
            TempData["SuccessMessage"] = "Success!! Donor Deleted Successfully";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}