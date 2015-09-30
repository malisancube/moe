using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Aims.Models
{
    public class Person
    {
        [Key]
        public Guid personId { get; set; }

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
    }
}