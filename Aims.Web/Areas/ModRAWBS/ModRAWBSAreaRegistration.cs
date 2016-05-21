using System.Web.Mvc;

namespace AIMS.Areas.ModRAWBS
{
    public class ModRAWBSAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ModRAWBS";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModRAWBS_default",
                "ModRAWBS/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
