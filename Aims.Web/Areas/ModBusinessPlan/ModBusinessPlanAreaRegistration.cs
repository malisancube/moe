using System.Web.Mvc;

namespace AIMS.Areas.ModBusinessPlan
{
    public class ModBusinessPlanAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ModBusinessPlan";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModBusinessPlan_default",
                "ModBusinessPlan/{controller}/{action}/{id}",
                new { controller = "BusinessPlan", action = "Index", id = UrlParameter.Optional },
                new[] { "Aims.Areas.ModBusinessPlan.Controllers" }
            );
        }
    }
}
