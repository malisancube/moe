using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Models
{
    public class SuperAdmin
    {
        public Guid superAdminId { get; set; }

        public Guid personId { get; set; }

        public virtual Person Persons { get; set; }
    }
}