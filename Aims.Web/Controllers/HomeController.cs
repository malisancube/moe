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
    using Aims.Areas.ModProposal.Models;
    using Aims.Core;
    using Models;

    [HttpBasicAuthorize]
    public class HomeController : AimsController
    {
        private readonly IEntityRepository<Project> _projectRepository;
        private AimsDataContext db = new AimsDataContext();

        public HomeController(IEntityRepository<Project> projectRepository )
        {
            _projectRepository = projectRepository;
        }

        public ActionResult Index(int? noCountry)
        {
            if (noCountry == 1)
            {
                ViewBag.noPresence = "Sorry, the Amref does not have an office in the Country you selected";
            }

            var securityContext = GetSecurityContext();
            if(securityContext.IsAuthorisedFor(t => t == ResourceItem.HQ))
            {

            }

            if (securityContext.IsAuthorisedFor<Proposal>(
                t => t == ResourceItem.HQ,
                t => t.proposalId == Guid.Parse("")))
            {

            }

            if (securityContext.CanCreate(t => t == ResourceItem.HQ))
            {

            }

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

           // ViewBag.beneficiaryCountry=db.Project

            /*    //Utility t = new Utility();
                //t.createFolder("Projects","Test Folder");
                UserManager usermanager = new UserManager();
                String logInName = HttpContext.User.Identity.Name.ToString();
                Guid personId = usermanager.getPersonIdFromUserName(logInName);


                    // ViewBag.Message = "It seems that this is the first time you are visiting AIMS";
                    if (usermanager.checkUserGuest(logInName))
                    {
                        Person person = usermanager.createPersonFromLogin(logInName);
                        ViewBag.fullNames = person.FullName;
                        ViewBag.emailAddress = person.emailAddress;
                        ViewBag.userGroupId = new SelectList(db.UserGroup, "userGroupId", "groupName");
                        ViewBag.amrefOfficeId = new SelectList(db.ProjectImplementingOffices.Select(p => p.AmrefOffices).Where(a => a.amrefOfficeStatus == true).OrderBy(a => a.amrefOfficeName).Distinct(), "Id", "amrefOfficeName");

                        ViewBag.projects = db.Projects.ToList();
                        ViewBag.Message = "You are a guest";
                        ViewBag.User = "Guest";
                    }
                    ProgrammeReport pr = new ProgrammeReport();
                    pr.projectBySDCount = pr.getProjectSDCount().OrderBy(s=>s.itemName).ToList();
                    pr.projectByHSBCount = pr.getProjectHSBCount().OrderBy(b => b.itemName).ToList();
                    pr.CountryOfficeProjectCount = pr.getCountryOfficeProjectCount().OrderBy(c => c.itemName).ToList();
                    pr.SupportOfficeProjectCount = pr.getSupportOfficeProjectCount().OrderBy(s => s.itemName).ToList();

                //modify data type to make it of array type
                    var xDataMonths = pr.projectBySDCount.Select(i => i.itemName).ToArray();
                    var yDataCounts = pr.projectBySDCount.Select(i => new object[] { i.itemNumber }).ToArray();

                    //instanciate an object of the Highcharts type
                    pr.projectBySdCharts = new Highcharts("sdchart")
                        //define the type of chart 
                                .SetLegend(new Legend { Enabled = false })

                                .InitChart(new Chart { DefaultSeriesType = ChartTypes.Bar })

                        //overall Title of the chart 
                                .SetTitle(new Title { Text = "Project Distribution by Strategic Direction" })
                        //small label below the main Title
                                .SetSubtitle(new Subtitle { Text = "Strategic Direction" })
                        //load the X values
                                .SetXAxis(new XAxis { Categories = xDataMonths })

                        //set the Y title
                                .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                                .SetTooltip(new Tooltip
                                {
                                    Enabled = true,
                                    Formatter = @"function() { return '<b>'+ this.series.name +'</b><br/>'+ this.x +': '+ this.y; }"
                                })
                                .SetPlotOptions(new PlotOptions
                                {
                                    Line = new PlotOptionsLine
                                    {
                                        DataLabels = new PlotOptionsLineDataLabels
                                        {
                                            Enabled = true,
                                            Rotation = -90,
                                        },
                                        EnableMouseTracking = false

                                    }
                                })
                        //load the Y values 
                                .SetSeries(new[]
                        {
                            new Series {Name = "Projects", Data = new Data(yDataCounts),Color = System.Drawing.Color.Red},
                                //you can add more y data to create a second line
                                // new Series { Name = "Other Name", Data = new Data(OtherData) }
                        });




                    var xHsb = pr.projectByHSBCount.Select(i => i.itemName).ToArray();
                    var yhsbCounts = pr.projectByHSBCount.Select(i => new object[] { i.itemNumber }).ToArray();

                    //instanciate an object of the Highcharts type
                    pr.projectByHSBCharts = new Highcharts("hsbchart")
                        //define the type of chart 
                                .InitChart(new Chart { DefaultSeriesType = ChartTypes.Bar })
                        //overall Title of the chart 
                                .SetTitle(new Title { Text = "Project Distribution by Health System Blocks" })
                        //small label below the main Title
                                .SetSubtitle(new Subtitle { Text = "Health System Block" })
                        //load the X values
                                .SetXAxis(new XAxis { Categories = xHsb })
                        //set the Y title
                                .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                                .SetTooltip(new Tooltip
                                {
                                    Enabled = true,
                                    Formatter = @"function() { return '<b>'+ this.series.name +'</b><br/>'+ this.x +': '+ this.y; }"
                                })
                                .SetPlotOptions(new PlotOptions
                                {
                                    Line = new PlotOptionsLine
                                    {
                                        DataLabels = new PlotOptionsLineDataLabels
                                        {
                                            Enabled = true
                                        },
                                        EnableMouseTracking = false
                                    }
                                })
                        //load the Y values 
                                .SetSeries(new[]
                        {
                            new Series {Name = "Projects", Data = new Data(yhsbCounts),Color = System.Drawing.Color.Red},
                                //you can add more y data to create a second line
                                // new Series { Name = "Other Name", Data = new Data(OtherData) }
                        });




                //Country office project count
                    var xCO= pr.CountryOfficeProjectCount.Select(i => i.itemName).ToArray();
                    var yCOCounts = pr.CountryOfficeProjectCount.Select(i => new object[] { i.itemNumber }).ToArray();

                    //instanciate an object of the Highcharts type
                    pr.CountryOfficeProjectCountChart = new Highcharts("COchart")
                        //define the type of chart 
                                .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column})
                        //overall Title of the chart 
                                .SetTitle(new Title { Text = "Project Distribution by Country Office" })
                        //small label below the main Title
                                .SetSubtitle(new Subtitle { Text = "Country Office" })
                        //load the X values
                                .SetXAxis(new XAxis { Categories = xCO })
                        //set the Y title
                                .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                                .SetTooltip(new Tooltip
                                {
                                    Enabled = true,
                                    Formatter = @"function() { return '<b>'+ this.series.name +'</b><br/>'+ this.x +': '+ this.y; }"
                                })
                                .SetPlotOptions(new PlotOptions
                                {
                                    Line = new PlotOptionsLine
                                    {
                                        DataLabels = new PlotOptionsLineDataLabels
                                        {
                                            Enabled = true
                                        },
                                        EnableMouseTracking = true
                                    }
                                })
                        //load the Y values 
                                .SetSeries(new[]
                        {
                            new Series {Name = "Projects", Data = new Data(yCOCounts),Color = System.Drawing.Color.Red},
                                //you can add more y data to create a second line
                                // new Series { Name = "Other Name", Data = new Data(OtherData) }
                        });


                    //Supporting office project count
                    var xSO = pr.SupportOfficeProjectCount.Select(i => i.itemName).ToArray();
                    var ySOCounts = pr.SupportOfficeProjectCount.Select(i => new object[] { i.itemNumber }).ToArray();

                    //instanciate an object of the Highcharts type
                    pr.SupportOfficeProjectCountChart = new Highcharts("SOchart")
                        //define the type of chart 
                                .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                        //overall Title of the chart 
                                .SetTitle(new Title { Text = "Project Distribution by Supporting Office" })
                        //small label below the main Title
                                .SetSubtitle(new Subtitle { Text = "Supporting Office" })
                        //load the X values
                                .SetXAxis(new XAxis { Categories = xSO })
                        //set the Y title
                                .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                                .SetTooltip(new Tooltip
                                {
                                    Enabled = true,
                                    Formatter = @"function() { return '<b>'+ this.series.name +'</b><br/>'+ this.x +': '+ this.y; }"
                                })
                                .SetPlotOptions(new PlotOptions
                                {
                                    Line = new PlotOptionsLine
                                    {
                                        DataLabels = new PlotOptionsLineDataLabels
                                        {
                                            Enabled = true
                                        },
                                        EnableMouseTracking = true
                                    }
                                })
                        //load the Y values 
                                .SetSeries(new[]
                        {
                            new Series {Name = "Projects", Data = new Data(ySOCounts),Color = System.Drawing.Color.Red},
                                //you can add more y data to create a second line
                                // new Series { Name = "Other Name", Data = new Data(OtherData) }
                        });




                return View(pr);*/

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
