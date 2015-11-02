using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Web
{
    using Areas.ModProject.Models;
    using Models;

    public interface IProjectSecurity
    {
        bool checkProjectEditRight(string LoginName, Guid projectId);
        Person getPersonfromLoginName(string LoginName);
        List<Project> getCountryAdminProjects(string loginName);
        List<Project> getProjectUserProjects(string loginName);
    }
}
