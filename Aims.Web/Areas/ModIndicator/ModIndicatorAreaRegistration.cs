using System.Web.Mvc;

namespace Aims.Areas.ModIndicator
{
    public class ModIndicatorAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ModIndicator";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModIndicator_default",
                "ModIndicator/{controller}/{action}/{id}",
                new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                new[] { "Aims.Areas.ModIndicator.Controllers" }
            );
        }
    }
}
