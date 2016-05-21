using System.Web.Mvc;

namespace AIMS.Areas.ModMonitoring
{
    public class ModMonitoringAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ModMonitoring";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModMonitoring_default",
                "ModMonitoring/{controller}/{action}/{id}",
               new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                new[] { "Aims.Areas.ModMonitoring.Controllers" }
            );
        }
    }
}
