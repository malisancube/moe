using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Web.Controllers;

namespace Aims.Models
{
    public class UserRole : IEntity
    {
        [Key]
        [Column("userRoleId")]
        public Guid Id { get; set; }

        [Display(Name="Name of User")]
        [Required(ErrorMessage="User name is a mandatory field")]
        public Guid personId { get; set; }

        public virtual Person Person { get; set; }

        public ResourceItem ResourceItem { get; set; }

        public Guid? TargetObjectId { get; set; }

    }
}