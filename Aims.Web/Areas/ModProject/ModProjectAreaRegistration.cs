using System.Web.Mvc;

namespace AIMS.Areas.ModProject
{
    public class ModProjectAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ModProject";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModProject_default",
                "ModProject/{controller}/{action}/{id}",
                new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                new[] { "Aims.Areas.ModProject.Controllers" }
            );
        }
    }
}
