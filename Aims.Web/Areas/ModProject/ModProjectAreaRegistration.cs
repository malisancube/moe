namespace Aims.Web.Areas.ModProject
{
    using System.Web.Mvc;

    public class ModProjectAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get { return "ModProject"; }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModProject_default",
                "ModProject/{controller}/{action}/{id}",
                new {action = "Index", id = UrlParameter.Optional}
                );
        }
    }
}