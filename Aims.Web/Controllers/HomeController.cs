using System;
using System.Collections.Generic;
//using System.IdentityModel.Services;
//using System.IdentityModel.Services.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using System.Configuration;
using System.Security.Claims;
using Aims.ViewModel;
using Aims.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModReport.ViewModels;
using DotNet.Highcharts;
using DotNet.Highcharts.Enums;
using DotNet.Highcharts.Options;
using DotNet.Highcharts.Helpers;
using Rotativa;
//using System.Data.Services.Client;
//using Microsoft.WindowsAzure.ActiveDirectory;
//using Microsoft.WindowsAzure.ActiveDirectory.GraphHelper;

namespace Aims.Web.Controllers
{
    using Aims.Areas.ModBusinessPlan.Models;
    using Aims.Areas.ModDonor.Models;
    using Aims.Core;
    using Models;

   // [AimsAuthorize]
    public class HomeController : AimsController
    {
        private readonly IEntityRepository<Project> _projectRepository;
        private AimsDataContext db = new AimsDataContext();

        
        public ActionResult Index(int? noCountry)
        {
            if (noCountry == 1)
            {
                ViewBag.noPresence = "Sorry, the Amref does not have an office in the Country you selected";
            }

            // Security API

            //if(IsAuthorisedFor(() => ResourceItem.Proposal))
            //{

            //}

            //if (IsAuthorisedFor<ResourceItem, Proposal>(() => ResourceItem.Proposal,  Guid.Parse("{6182931B-FC05-41E0-A7C6-1CFB5EA8EE72}")))
            //{

            //}

            //if (CanCreate(() => ResourceItem.Proposal))
            //{

            //}

            GlobalSearch gs = new GlobalSearch();
            gs.projectImplementingOffices = new List<AmrefOffice>();
            gs.projectSupportOffices = new List<AmrefOffice>();
            gs.MainBusinessAreas = new List<StrategicDirection>();
            gs.projectLeads = new List<Person>();
            gs.financialYears = new List<FinancialYear>();
            gs.Donors = new List<Donor>();

           gs.projectImplementingOffices = db.ProjectImplementingOffices.Select(g => g.AmrefOffices).Distinct().ToList();
           gs.projectSupportOffices = db.ProjectSupportOffices.Select(g => g.AmrefOffices).Distinct().ToList();
           gs.projectLeads = db.Projects.Select(p => p.Persons).Distinct().ToList();
           gs.financialYears = db.FinancialYears.ToList();

            var OfficeCode = db.AmrefOffices.Select(o => o.Country).ToList();
            var projectCountry = db.ProjectCountries.Select(o => o.Countrys).ToList();

            var nonOffice = projectCountry.Where(c => !OfficeCode.Any(c2 => c2.countryCode == c.countryCode));

   
            return View(gs);
        }


        public ActionResult Landing()
        {

            return View();
        }

       
        public ActionResult Dashboard()
        {


            return View();
        }

        public ActionResult GlobalSummary()
        {


            return View();
        }

        public ActionResult CountryOfficeDashboard()
        {
            


            return View();
        }

        public ActionResult PageSelect(String id)

        {
            switch (id)
            {
                case "sd":
                    break;
                case "us":
                    break;
                case "nl":
                    break;
                case "de":
                    break;
                case "ca":
                    break;
                case "au":
                    break;
                case "gb":
                    break;
                    
            }
            return View();
        }

        public JsonResult GetProjectsByCountry(Guid amrefOfficeId)
        {
            List<Project> projects = (from pi in db.ProjectImplementingOffices where pi.amrefOfficeId == amrefOfficeId select pi.Projects).ToList();
            var projectData = projects.Select(p => new SelectListItem { Text = p.projectLongTitle.ToString(), Value = p.Id.ToString() });
            return Json(projectData, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ProjectAdmin()
        {

            return View();
        }

        public JsonResult GetAmrefOffices()
        {
            var offices = db.AmrefOffices.ToList();
            var officeData = offices.Select(office => new SelectListItem { Text = office.amrefOfficeName.ToString(), Value = office.Id.ToString() });
            return Json(officeData, JsonRequestBehavior.AllowGet);
        }
        public ActionResult About()
        {
            ViewBag.Message = "Your app description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public void SignOut()
        {
            //WsFederationConfiguration fc =
            //       FederatedAuthentication.FederationConfiguration.WsFederationConfiguration;

            //string request = System.Web.HttpContext.Current.Request.Url.ToString();
            //string wreply = request.Substring(0, request.Length - 7);

            //SignOutRequestMessage soMessage =
            //                new SignOutRequestMessage(new Uri(fc.Issuer), wreply);
            //soMessage.SetParameter("wtrealm", fc.Realm);

            //FederatedAuthentication.SessionAuthenticationModule.SignOut();
            //Response.Redirect(soMessage.WriteQueryString());
        }

    }
}
