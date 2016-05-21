using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Models
{
    public class UserGroup
    {
        public Guid userGroupId { get; set; }

        [Display(Name="Name of User Group")]
        [Required(ErrorMessage="Name of user group is a mandatory field")]
        public String groupName { get; set; }


        //public virtual IList<GroupRole> GroupRoles { get; set; }
    }
}