using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class ContactType
    {
        [Key]
        public Guid contactTypeId { get; set; }

        [Display(Name = "Name of contact type")]
        [Required(ErrorMessage = "Contact type is a mandatory field")]
        public String contactTypeName { get; set; }

        [Display(Name = "Contact Active")]
        public bool contactActive { get;set;}
    }
}