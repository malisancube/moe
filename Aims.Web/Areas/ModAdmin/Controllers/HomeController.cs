//using Microsoft.IdentityModel.Protocols.WSFederation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Configuration;
using System.Security.Claims;
using Aims.Models;
using Aims.ViewModel;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModProposal.Models;

namespace AIMS.Areas.ModAdmin.Controllers
{
    public class HomeController : Controller
    {
        private AimsDataContext db = new AimsDataContext();
        //
        // GET: /ModAdmin/Home/

        public ActionResult Index()
        {

            UserManager usermanager = new UserManager();
            String logInName = HttpContext.User.Identity.Name.ToString();
            usermanager.isUserCreated = usermanager.validateOnLogIn(logInName);
            if (usermanager.isUserCreated == false)
            {
                // Person person = usermanager.createPersonFromLogin(logInName);
                // SuperAdmin superAdmin = db.SuperAdmins.Where(s => s.Id == person.Id).FirstOrDefault();
                Guid personId = usermanager.getPersonIdFromUserName(logInName);
                Simulator sim = db.Simulators.Where(s => s.adminId == personId && s.status == true).FirstOrDefault();
                // CountryAdmin countryAdmin = db.CountryAdmins.Where(c => c.Id == Id).FirstOrDefault();
                bool superAdmin;
                bool hqAdmin;
                bool indicatorManager;
                bool countryAdmin;
                bool trainingAdmin;
                bool courseAdmin;
                bool propManager;
                bool projectManager;
                if (sim != null)
                {
                    superAdmin = usermanager.checkSuperAdmin(sim.personId);
                    hqAdmin = usermanager.checkHQAdmin(sim.personId);
                    indicatorManager = usermanager.checkIndicatorManager(sim.personId);
                    countryAdmin = usermanager.checkCountryAdmin(sim.personId);
                    trainingAdmin = usermanager.checkTrainingAdmin(sim.personId);
                    courseAdmin = usermanager.checkManagementUnitAdmin(sim.personId);
                    propManager = usermanager.checkProposalManager(sim.personId);
                    projectManager = usermanager.checkProjectUser(sim.personId);
                }
                else
                {
                    superAdmin = usermanager.checkSuperAdmin(personId);
                    hqAdmin = usermanager.checkHQAdmin(personId);
                    indicatorManager = usermanager.checkIndicatorManager(personId);
                    countryAdmin = usermanager.checkCountryAdmin(personId);
                    trainingAdmin = usermanager.checkTrainingAdmin(personId);
                    courseAdmin = usermanager.checkManagementUnitAdmin(personId);
                    propManager = usermanager.checkProposalManager(personId);
                    projectManager = usermanager.checkProjectUser(personId);
                }
                //  bool projectAdmin = usermanager.checkProjectUser(Id);

                ViewBag.superAdmin = superAdmin;
                ViewBag.hqAdmin = hqAdmin;
                ViewBag.trainingAdmin = trainingAdmin;
                ViewBag.courseAdmin = courseAdmin;
                ViewBag.propManager = propManager;
                ViewBag.projectManager = projectManager;
                ViewBag.countryAdmin = countryAdmin;



            }
            return View();
        }
        public void SignOut()
        {
            //WsFederationConfiguration fc = FederatedAuthentication.FederationConfiguration.WsFederationConfiguration;

            //string request = System.Web.HttpContext.Current.Request.Url.ToString();
            //string wreply = request.Substring(0, request.Length - 7);

            //SignOutRequestMessage soMessage =  new SignOutRequestMessage(new Uri(fc.Issuer), wreply);
            //soMessage.SetParameter("wtrealm", fc.Realm);

            //FederatedAuthentication.SessionAuthenticationModule.SignOut();
            //Response.Redirect(soMessage.WriteQueryString());
        }


        public ActionResult GlobalCSA()
        {

            return View();
        }


        public ActionResult GlobalProposalSummary()
        {
            List<Proposal> proposals = new List<Proposal>();
            proposals = db.Proposals.ToList();
            return View(proposals);
        }


        public ActionResult GlobalProjectSummary()
        {
            List<Project> projects = new List<Project>();
            projects = db.Projects.ToList();


            return View(projects);
        }

        public ActionResult GlobalResearch()
        {


            return View();
        }
    }
}
