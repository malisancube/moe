using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModProposal.Models;
using Aims.Core;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Web.Mvc;

namespace Aims.Web.Controllers
{
    public sealed class SecurityContext
    {
        private IDependencyResolver _resolver;
        private IEntityRepository<Project> _projectRepository;
        private IEntityRepository<Indicator> _indicatorRepository;
        private IEntityRepository<Person> _personRepository;

        private SecurityContext()
        {
            //Make security context immutable
        }

        private SecurityContext(IDependencyResolver resolver, IPrincipal user)
        {
            _resolver = resolver;
            _personRepository = _resolver.GetService<IEntityRepository<Person>>();
            _projectRepository = _resolver.GetService<IEntityRepository<Project>>();
            _indicatorRepository = _resolver.GetService<IEntityRepository<Indicator>>();
        }

        public static SecurityContext Create(IDependencyResolver resolver, IPrincipal user)
        {
            return new SecurityContext(resolver, user);
            //Initialize();
        }

        public void Initialize()
        {
            var person = _personRepository.GetById(PersonId);
            PersonId = person.Id;
            FirstName = person.FirstMidName;
            LastName = person.LastName;
            //Roles = person.Roles.Select(r => $"{r.ResourceItem}");
        }

        public bool IsAuthorisedFor(Func<ResourceItem, bool> predicate)
        {
            if(predicate.Invoke(ResourceItem.HQ))
            {

            }
            return true;
        }

        public bool IsAuthorisedFor<T>(Func<ResourceItem, bool> predicate, Func<T, bool> item)
        {

            return true;
        }

        public bool CanCreate(Func<ResourceItem, bool> predicate)
        {

            return true;
        }


        public Guid PersonId { get; set; }
        public string UserName { get; set; }
        public bool LoggedIn { get; set; }
        public List<string> Roles { get; set; }
        public string Domain { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }


    public enum ResourceItem
    {
        HQ,
        Country,
        Program,
        Proposal,
        Project,
        BusinessPlan,
        Indicator,
        Donor
    }

}