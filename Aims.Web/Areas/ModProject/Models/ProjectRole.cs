using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Web.Areas.ModProject.Models
{
    public class ProjectRole
    {
        [Key]
        public Guid projectRoleId { get; set; }

        [Display(Name ="Role Name")]
        [Required(ErrorMessage ="Role is a mandatory field")]
        public String role { get; set; }

        [Display(Name ="Is this role active?")]
        public bool active { get; set; }
    }
}