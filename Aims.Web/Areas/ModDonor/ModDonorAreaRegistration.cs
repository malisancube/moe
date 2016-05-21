using System.Web.Mvc;

namespace AIMS.Areas.ModDonor
{
    public class ModDonorAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ModDonor";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModDonor_default",
                "ModDonor/{controller}/{action}/{id}",
               new { controller = "Donor", action = "Index", id = UrlParameter.Optional },
                new[] { "Aims.Areas.ModDonor.Controllers" }
            );
        }
    }
}
