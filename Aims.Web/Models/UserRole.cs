using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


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

        [Display(Name="User Role")]
        [Required(ErrorMessage="Role is a mandatory field")]
        public Guid roleId { get; set; }

        public virtual Role Role { get; set; }

        public Guid TargetObjectId { get; set; }

    }
}