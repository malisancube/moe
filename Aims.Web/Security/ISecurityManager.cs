using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Web;
using Aims.Models;
using Aims.Web.Controllers;

namespace Aims.Web
{
    public interface ISecurityManager
    {
        bool Authenticate(string userName, string password);
        IList<ResourceItem> UserRoles(Person person);
        bool UserHasRole(Person person, string role);
        bool UserHasRole(Person person, string role, RoleObject objectType, Guid objectId);
        IList<ResourceItem> UserRoles(IPrincipal user);
        bool UserHasRole(IPrincipal user, string role);
    }
}