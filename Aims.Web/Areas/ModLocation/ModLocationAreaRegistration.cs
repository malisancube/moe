using System.Web.Mvc;

namespace AIMS.Areas.ModLocation
{
    public class ModLocationAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ModLocation";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModLocation_default",
                "ModLocation/{controller}/{action}/{id}",
                new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                new[] { "Aims.Areas.ModLocation.Controllers" }
            );
        }
    }
}
