using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


namespace Aims.Models
{
    public class UserRole
    {
        public Guid userRoleId { get; set; }

        [Display(Name="Name of User")]
        [Required(ErrorMessage="User name is a mandatory field")]
        public Guid personId { get; set; }

        [Display(Name="User Role")]
        [Required(ErrorMessage="Role is a mandatory field")]
        public Guid groupRoleId { get; set; }


        public virtual GroupRole GroupRoles { get; set; }
        public virtual Person People { get; set; }
    }
}