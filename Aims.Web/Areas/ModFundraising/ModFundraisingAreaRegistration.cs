using System.Web.Mvc;

namespace AIMS.Areas.ModFundraising
{
    public class ModFundraisingAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ModFundraising";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModFundraising_default",
                "ModFundraising/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
