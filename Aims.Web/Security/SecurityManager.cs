using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using Aims.Core;
using Aims.Models;
using Aims.Web.Controllers;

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

        public IList<ResourceItem> UserRoles(Person person)
        {
            return _userRoleRepository
                .AllIncluding(r => r.ResourceItem)
                .Where(r => r.Person == person)
                .Select(r => r.ResourceItem).ToList();
        }

        public IList<ResourceItem> UserRoles(IPrincipal user)
        {
            return _userRoleRepository
                .AllIncluding(r => r.ResourceItem)
                .Where(r => r.Person.FullName == user.Identity.Name)
                .Select(r => r.ResourceItem).ToList();
        }

        public bool UserHasRole(IPrincipal user, string role)
        {
            return _userRoleRepository
                .AllIncluding(r => r.ResourceItem, r => r.Person)
                .Any(r => r.Person.FullName == user.Identity.Name);
        }

        public bool UserHasRole(Person person, string role)
        {
            return _userRoleRepository.AllIncluding(r => r.ResourceItem)
                .Any(r => r.Person == person);
        }

        public bool UserHasRole(Person person, string role, RoleObject objectType, Guid objectId)
        {
            return _userRoleRepository.AllIncluding(r => r.ResourceItem)
                .Any(r => r.Person == person);
        }
    }

    //if(SecurityContext.AuthorizedFor(i =>  i.Object == i.Proposal && i.ObjectId == proposalId))
    //{
    //}




}