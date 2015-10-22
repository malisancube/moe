namespace Aims.Web.Areas.ModProposal
{
    using System.Web.Mvc;

    public class ModProposalAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get { return "ModProposal"; }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ModProposal_default",
                "ModProposal/{controller}/{action}/{id}",
                new {controller = "Home", action = "Index", id = UrlParameter.Optional}
                // new[] { "Aims.Areas.ModProject.Controllers" }
                );
        }
    }
}