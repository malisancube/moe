using Aims.Areas.ModProject.Models;

namespace Aims.Web.Controllers
{
    public class ProjectCommand
    {
        private readonly Project _project;

        public ProjectCommand(Project project)
        {
            _project = project;
        }
    }
}