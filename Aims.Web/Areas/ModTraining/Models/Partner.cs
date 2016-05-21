using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class Partner
    {
        [Key]
        public Guid partnerId { get; set; }
        [Display(Name="Partner Name")]
        [Required(ErrorMessage="Partner Name is a mandatory field")]
        public String partnerName { get; set; }

    }
}