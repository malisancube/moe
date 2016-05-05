using System;
using System.Diagnostics;
using System.Linq;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Core;
using Aims.Models;
using Aims.Utility;

namespace Aims.Web.Controllers
{
    public class AimsController : Controller
    {
        [Inject]
        public ICacheClient UserCache { get; set; }

        [Inject]
        public IDependencyResolver Resolver { get; set; }

        [Inject]
        public IEntityRepository<UserRole> UserRoleRepository { get; set; }



        public bool IsAuthorisedFor(Func<ResourceItem, bool> predicate)
        {
            if (predicate.Invoke(ResourceItem.HQ))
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
    }
}