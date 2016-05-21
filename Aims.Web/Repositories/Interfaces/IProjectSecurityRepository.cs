namespace Aims.Web
{
    using System;
    using System.Collections.Generic;
    using Aims.Areas.ModProject.Models;
    using Models;
    using Aims.Models;

    public interface IProjectSecurityRepository
    {
        bool CheckProjectEditRight(string loginName, Guid projectId);
        Person GetPersonfromLoginName(string loginName);
        List<Project> GetCountryAdminProjects(string loginName);
        List<Project> GetProjectUserProjects(string loginName);
    }
}