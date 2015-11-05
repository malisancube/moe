using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModProject.Models
{
    public class ProjectMember
    {
        public Guid projectMemberId { get; set; }
        
        [Display(Name="Project Name")]
        [Required(ErrorMessage="The Project Name is a mandatory field")]
        public Guid projectId { get; set; }
        
        [Display(Name="Project Staff Name")]
        [Required(ErrorMessage="The Project Staff Name is a mandatory field")]
        public Guid personId { get; set; }
        
        [Display(Name="Role of Staff Member")]
        [Required(ErrorMessage = "Role of Staff Member is a mandatory field")]
        public Guid userRoleId { get; set; }

        [Display(Name="Photo")]
        public String photo { get; set; }

        [Display(Name="Is this role Active?")]
        public bool active { get; set; }

        public virtual Project Projects { get; set; }

        public virtual Person People { get; set; }

        public virtual UserRole UserRole { get; set; }
    }

}