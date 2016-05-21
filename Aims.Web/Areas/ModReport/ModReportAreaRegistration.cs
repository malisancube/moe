using System.Web.Mvc;

namespace Aims.Areas.ModReport
{
    public class ModReportAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ModReport";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModReport_default",
                "ModReport/{controller}/{action}/{id}",
                new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                new[] { "Aims.Areas.ModReport.Controllers" }
            );
        }
    }
}
