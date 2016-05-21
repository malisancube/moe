using System.Security.Principal;

namespace Aims.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using System.Web;

    public class Person : IPrincipal, IEntity, IIdentity
    {
        [Key]
        [Column("personId")]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Last name is a mandatory field.")]
        [Display(Name = "Last Name")]
        [MaxLength(50)]
        public string LastName { get; set; }

        [Required(ErrorMessage = "First name is a mandatory field.")]
        [Column("FirstName")]
        [Display(Name = "First Name")]
        [MaxLength(50)]
        public string FirstMidName { get; set; }



        [Required(ErrorMessage = "Email")]
        [Column("EmailAddress")]
        [Display(Name = "Email Address")]
        public String emailAddress { get; set; }

        public string FullName { get; set; }


        public virtual ICollection<UserRole> Roles { get; set; }

        public bool IsInRole(string role)
        {
            return Roles.Any(r => r.ResourceItem.ToString() == role);
        }

        public IIdentity Identity { get; }

        public string Name => this.FullName;

        public string AuthenticationType => "windows";

        public bool IsAuthenticated { get; }
    }
}