using System.Diagnostics;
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
        private const string UserPattern = @"(?<domain>[a-zA-Z0-9]*)[/\\/](?<firstname>[a-zA-Z0-9]*).(?<lastname>[a-zA-Z0-9]*)";

        [Inject]
        public IDependencyResolver Resolver { get; set; }

        [Inject]
        public IEntityRepository<UserRole> UserRoleRepository { get; set; }

        public SecurityContext GetSecurityContext()
        {
            var context = SecurityContext.Create(Resolver, this.User);
            var user = User.Identity.Name;
            if (string.IsNullOrEmpty(user))
            {
                context.UserName = "anonymous";
                context.LoggedIn = false;
                return context;
            }

            Debugger.Break();

            var regex = new Regex(UserPattern);
            var match = regex.Match(user);
            context.Domain = match.Groups["domain"].Value;
            context.FirstName = match.Groups["firstname"].Value;
            context.LastName = match.Groups["lastname"].Value;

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

            return true;
        }
    }
}