using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using System.Reflection;
namespace Aims.Areas.ModProject.Controllers
{ 
    public class ProjectAnnualBudgetController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();

        //
        // GET: /ModProject/ProjectAnnualBudget/

        public ViewResult Index()
        {
            var projectannualbudgets = db.ProjectAnnualBudgets.Include(p => p.Projects).Include(p => p.FinancialYears);
            return View(projectannualbudgets.ToList());
        }

        //
        // GET: /ModProject/ProjectAnnualBudget/Details/5

        public ViewResult Details(Guid id)
        {
            ProjectAnnualBudget projectannualbudget = db.ProjectAnnualBudgets.Find(id);
            return View(projectannualbudget);
        }

        //
        // GET: /ModProject/ProjectAnnualBudget/Create

        public ActionResult Create()
        {
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectShortTitle");
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName");
            return View();
        } 

        //
        // POST: /ModProject/ProjectAnnualBudget/Create

        [HttpPost]
        public ActionResult Create(ProjectAnnualBudget projectannualbudget)
        {
            if (ModelState.IsValid)
            {
                double totalbudget = db.Projects.Find(projectannualbudget.projectId).totalBudget;
                List<float> annualbudgets = db.ProjectAnnualBudgets.Where(p => p.projectId == projectannualbudget.projectId).Select(p => p.amount).ToList();
                
                string name = db.ProjectAnnualBudgets.Where(p => p.fincancialYearId == projectannualbudget.fincancialYearId && p.projectId==projectannualbudget.projectId).Select(p => p.FinancialYears.financialYearName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Project Annual Budget for Financial Year [" + name + "] Exists.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectannualbudget.projectId });
                }
                if ((annualbudgets.Sum()+projectannualbudget.amount) > totalbudget)
                {
                    TempData["FailMessage"] = "Failed!! Project Total Annual Budgets cannot exceed Total Project Budget.";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectannualbudget.projectId });
                }
                else
                {
                    projectannualbudget.projectAnnualBudgetId = Guid.NewGuid();
                    projectannualbudget.currencyType = db.Projects.Find(projectannualbudget.projectId).currencyType;
                    db.ProjectAnnualBudgets.Add(projectannualbudget);
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectannualbudget.projectAnnualBudgetId);
                    TempData["SuccessMessage"] = "Success!!  Project Annual Budget Added Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectannualbudget.projectId });
                }
                
            }

            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectShortTitle", projectannualbudget.projectId);
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName", projectannualbudget.fincancialYearId);
            return View(projectannualbudget);
        }
        
        //
        // GET: /ModProject/ProjectAnnualBudget/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProjectAnnualBudget projectannualbudget = db.ProjectAnnualBudgets.Find(id);
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectShortTitle", projectannualbudget.projectId);
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName", projectannualbudget.fincancialYearId);
            return View(projectannualbudget);
        }

        //
        // POST: /ModProject/ProjectAnnualBudget/Edit/5

        [HttpPost]
        public ActionResult Edit(ProjectAnnualBudget projectannualbudget)
        {
            if (ModelState.IsValid)
            {
               
           
                    db.Entry(projectannualbudget).State = EntityState.Modified;
                    db.SaveChanges();
                    al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectannualbudget.projectAnnualBudgetId);
                    TempData["SuccessMessage"] = "Success!!  Project Annual Budget Updated Successfully";
                    return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectannualbudget.projectId }); 
                
                 
            }
            ViewBag.projectId = new SelectList(db.Projects, "projectId", "projectShortTitle", projectannualbudget.projectId);
            ViewBag.fincancialYearId = new SelectList(db.FinancialYears, "fincancialYearId", "financialYearName", projectannualbudget.fincancialYearId);
            return View(projectannualbudget);
        }

        //
        // GET: /ModProject/ProjectAnnualBudget/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProjectAnnualBudget projectannualbudget = db.ProjectAnnualBudgets.Find(id);
            return View(projectannualbudget);
        }

        //
        // POST: /ModProject/ProjectAnnualBudget/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProjectAnnualBudget projectannualbudget = db.ProjectAnnualBudgets.Find(id);
            db.ProjectAnnualBudgets.Remove(projectannualbudget);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), projectannualbudget.projectAnnualBudgetId);
            return RedirectToAction("Edit", "ProjectDetail", new { projectId = projectannualbudget.projectId });  
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}