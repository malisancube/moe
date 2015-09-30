using Aims.Areas.ModProject.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace Aims.Models
{
    public class ProjectUserGroup
    {
        public Guid projectUserGroupId { get; set; }

        [Display(Name="User Name")]
        [Required(ErrorMessage="User Name is a mandatory field")]
        public String emailAddress { get; set; }

        [Display(Name="Project Name")]
        [Required(ErrorMessage="Project Name is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name="User group")]
        [Required(ErrorMessage="user Group is a mandatory field")]
        public Guid groupRoleId { get; set; }

        public bool approved { get; set; }

        public virtual Project Projects { get; set; }
        public virtual GroupRole GroupRoles { get; set; }

    }
}