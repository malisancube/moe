using System;
using System.Collections.Generic;
using System.Web;
using Aims.Models;

namespace Aims.Web
{
    public interface ISecurityManager
    {
        bool Authenticate(string userName, string password);
        IList<Role> UserRoles(Person person);
        bool UserHasRole(Person person, string role);
        bool UserHasRole(Person person, string role, RoleObject objectType, Guid objectId);
    }
}