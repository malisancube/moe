using System;
using System.Collections.Generic;

namespace Aims.Web.Controllers
{
    public class SecurityContext
    {
        public bool IsAuthorisedFor(Func<object, bool> func)
        {
            return true;
        }

        public string UserName { get; set; }
        public bool LoggedIn { get; set; }
        public List<string> Roles { get; set; }
        public string Domain { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}