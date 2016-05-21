using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModReport.Models;
using Aims.Areas.ModAmrefOffice.Models;

namespace Aims.Areas.ModProject.Controllers
{
  //  [AimsAuthorize]
    public class HomeController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        //
        // GET: /Project/Home/

        public ActionResult Index()
        {
            //List<Project> project = db.Projects.ToList();
            //List<AmrefOffice> supportOffices=(from pso in db.ProjectSupportOffices select pso.AmrefOffices).ToList();
            //supportOffices.Distinct();
            //List<ProjectCounter> projectBySupportOffice = new List<ProjectCounter>();
            //List<String> currency = (from c in db.Projects select c.currencyType).ToList();
            //currency.Distinct();
            //foreach (var item in supportOffices)
            //{
            //    foreach (var c in currency)
            //    {
            //        ProjectCounter p = new ProjectCounter();
            //        p.objecProperty = item.amrefOfficeName;
            //        p.currency = c;
            //        p.propertyCount = db.ProjectSupportOffices.Where(s => s.Id.Equals(item.Id)).Count();
            //        List<Double> pso = db.ProjectSupportOffices.Where(s => s.AmrefOffices.Id.Equals(item.Id)).Select(s => s.Projects.totalBudget).ToList();
            //        p.budget = pso.Sum();
            //        projectBySupportOffice.Add(p);
            //    }
               
            //}
            //return View(projectBySupportOffice);
            return View();
        }

        [AllowAnonymous]
        public ActionResult Settings()
        {
            return View();
        }

    }
}
