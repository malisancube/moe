using System.Web.Mvc;

namespace AIMS.Areas.ModAdmin
{
    public class ModAdminAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ModAdmin";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModAdmin_default",
                "ModAdmin/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
