namespace Aims.Web.Areas.ModDonor
{
    using System.Web.Mvc;

    public class ModDonorAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get { return "ModDonor"; }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModDonor_default",
                "ModDonor/{controller}/{action}/{id}",
                new {controller = "Donor", action = "Index", id = UrlParameter.Optional},
                new[] {"Aims.Areas.ModDonor.Controllers"}
                );
        }
    }
}