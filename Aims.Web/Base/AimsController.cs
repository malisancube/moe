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

        public SecurityContext GetSecurityContext()
        {
            IPrincipal person = null;
            var valid = TryCreatePrincipal("oliver.mwalo@amref.org", "123456", out person);
            var context = SecurityContext.Create(Resolver, this.User);

            //Debugger.Break();



            //var roles = UserRoleRepository
            //    .AllIncluding(p => p.Role)
            //    .Where(p => p.Person.emailAddress == user)
            //    .Select(p => new
            //    {
            //        RoleName = p.Role.roleName,
            //        ObjectId = p.TargetObjectId
            //    })
            //    .ToList();

            //context.Roles = roles
            //    .Select(p => p.RoleName)
            //    .Distinct().ToList();



            return context;
        }

        protected bool TryCreatePrincipal(string emailAddress, string password, out IPrincipal principal)
        {
            principal = null;

            var userRepository = Resolver.GetService<IEntityRepository<Person>>();
            if (userRepository == null)
            {
                return false;
            }
            var user = userRepository.FindBy(u => u.emailAddress == emailAddress).First();
            var roles = new string[]
            {
                ResourceItem.HQ.ToString().ToLower()
            };
            principal = new GenericPrincipal(user, roles);
            return true;
        }
    }
}