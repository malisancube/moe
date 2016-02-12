using System;
using System.Collections.Generic;
using System.Linq;
using Aims.Core;
using Aims.Models;

namespace Aims.Web
{
    public class SecurityManager : ISecurityManager
    {
        private readonly IEntityRepository<UserRole> _userRoleRepository;

        public SecurityManager(IEntityRepository<UserRole> userRoleRepository)
        {
            _userRoleRepository = userRoleRepository;
        }

        public bool Authenticate(string userName, string password)
        {
            throw new NotImplementedException();
        }

        public IList<Role> UserRoles(Person person)
        {
            return _userRoleRepository
                .AllIncluding(r => r.Role)
                .Where(r => r.Person == person)
                .Select(r => r.Role).ToList();
        }
        public bool UserHasRole(Person person, string role)
        {
            return _userRoleRepository.AllIncluding(r => r.Role)
                .Any(r => r.Person == person  &&  r.Role.roleName == role);
        }

        public bool UserHasRole(Person person, string role, RoleObject objectType, Guid objectId)
        {
            return _userRoleRepository.AllIncluding(r => r.Role)
                .Any(r => r.Person == person && r.Role.roleName == role);
        }
    }
}