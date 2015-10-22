using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Models
{
    public class GroupRole
    {
        public Guid groupRoleId { get; set; }


        [Display(Name = "User Group")]
        [Required(ErrorMessage = "User group is a mandatory field")]
        public Guid userGroupId { get; set; }

        [Display(Name = "Role")]
        [Required(ErrorMessage="Role is a mandatory field")]
        public Guid roleId { get; set; }

        public virtual IList<UserGroup> UserGroups { get; set; }
        public virtual IList<Role> Roles { get; set; }
    }
}