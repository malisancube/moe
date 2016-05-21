using System.Web.Mvc;

namespace AIMS.Areas.ModAmrefOffice
{
    public class ModAmrefOfficeAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ModAmrefOffice";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModAmrefOffice_default",
                "ModAmrefOffice/{controller}/{action}/{id}",
                new { controller = "AmrefOffice", action = "Index", id = UrlParameter.Optional },
                new[] { "Aims.Areas.ModAmrefOffice.Controllers" }
            );
        }
    }
}
