using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Models
{
    public class Role : IEntity
    {
        [Key]
        [Column("roleId")]
        public Guid Id { get; set; }

        [Display(Name = "Name of Role")]
        [Required(ErrorMessage = "Name of role is a mandatory field")]
        public String roleName { get; set; }
        
       }
}