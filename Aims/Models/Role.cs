using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Models
{
    public class Role
    {
        public Guid roleId { get; set; }

        [Display(Name = "Name of Role")]
        [Required(ErrorMessage = "Name of role is a mandatory field")]
        public String roleName { get; set; }
        
        [Display(Name = "Does the role have rights to Add new?")]
        public bool createRight { get; set; }

        [Display(Name = "Does the role have rights to Edit?")]
        public bool editRight { get; set; }

        [Display(Name = "Does the role have rights to Delete?")]
        public bool deleteRight { get; set; }

       }
}