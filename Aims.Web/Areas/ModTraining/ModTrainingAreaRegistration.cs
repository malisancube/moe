using System.Web.Mvc;

namespace AIMS.Areas.ModTraining
{
    public class ModTrainingAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ModTraining";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModTraining_default",
                "ModTraining/{controller}/{action}/{id}",
                new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                new[] { "Aims.Areas.ModTraining.Controllers" }
            );
        }
    }
}
