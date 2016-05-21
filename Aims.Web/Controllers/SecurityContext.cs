using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModProposal.Models;
using Aims.Core;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace Aims.Web.Controllers
{
    public sealed class SecurityContext
    {
        private const string UserPattern = @"(?<domain>[a-zA-Z0-9]*)[/\\/](?<firstname>[a-zA-Z0-9]*).(?<lastname>[a-zA-Z0-9]*)";

        private IDependencyResolver _resolver;
        private readonly IPrincipal _user;
        private IEntityRepository<Project> _projectRepository;
        private IEntityRepository<Indicator> _indicatorRepository;
        private IEntityRepository<Person> _personRepository;
        private ICacheClient _cache;

        private SecurityContext()
        {
        }

        private SecurityContext(IDependencyResolver resolver, IPrincipal user)
        {
            _resolver = resolver;
            _user = user;

            InitializeServices();
            //Load();
        }

        public static SecurityContext Create(IDependencyResolver resolver, IPrincipal user)
        {
            return new SecurityContext(resolver, user);
        }

        public void InitializeServices()
        {
            _cache = _resolver.GetService<ICacheClient>();
            _personRepository = _resolver.GetService<IEntityRepository<Person>>();
            _projectRepository = _resolver.GetService<IEntityRepository<Project>>();
            _indicatorRepository = _resolver.GetService<IEntityRepository<Indicator>>();
        }

        public void Load()
        {
            Person person = null;
            var regex = new Regex(UserPattern);
            if (string.IsNullOrWhiteSpace(_user.Identity.Name))
            {
                UserName = "anonymous";
                LoggedIn = false;
            }
            else
            {
                person = _cache.Get<Person>(_user.Identity.Name);

                if (person != null)
                {
                    PersonId = person.Id;
                    return;
                }
                else
                {
                    person = _personRepository.FindBy(f => f.emailAddress == $"{FirstName}.{LastName}@{Domain}").FirstOrDefault();
                    if (person != null)
                    {
                        PersonId = person.Id;
                        Roles = person.Roles.Select(r => $"{r.ResourceItem}").ToList();
                        _cache.Add(_user.Identity.Name, person);
                    }
                }
                var match = regex.Match(_user.Identity.Name);
                Domain = match.Groups["domain"].Value;
                FirstName = match.Groups["firstname"].Value;
                LastName = match.Groups["lastname"].Value;
            }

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
        HQ = 0,
        CEO = 1,
        CPO = 2,
        Country = 3,
        Program = 4,
        Proposal = 5,
        Project = 6,
        BusinessPlan = 7,
        Indicator = 8,
        Donor = 9
    }

}