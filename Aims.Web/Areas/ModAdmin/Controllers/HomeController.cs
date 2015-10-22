//using Microsoft.IdentityModel.Protocols.WSFederation;

//using System.IdentityModel.Services;
//using System.IdentityModel.Services.Configuration;

namespace Aims.Web.Areas.ModAdmin.Controllers
{
    #region References

    using System;
    using System.Linq;
    using System.Web.Mvc;
    using Models;
    using ViewModel;

    #endregion

    public class HomeController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        //
        // GET: /ModAdmin/Home/

        public ActionResult Index()
        {
            var usermanager = new UserManager();
            var logInName = HttpContext.User.Identity.Name;
            usermanager.isUserCreated = usermanager.validateOnLogIn(logInName);
            if (usermanager.isUserCreated == false)
            {
                // Person person = usermanager.createPersonFromLogin(logInName);
                // SuperAdmin superAdmin = db.SuperAdmins.Where(s => s.personId == person.personId).FirstOrDefault();
                Guid personId = usermanager.getPersonIdFromUserName(logInName);
                var sim = db.Simulators.Where(s => s.adminId == personId && s.status).FirstOrDefault();
                // CountryAdmin countryAdmin = db.CountryAdmins.Where(c => c.personId == personId).FirstOrDefault();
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
                //  bool projectAdmin = usermanager.checkProjectUser(personId);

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
    }
}