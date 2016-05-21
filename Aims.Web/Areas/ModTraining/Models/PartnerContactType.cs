using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModTraining.Models
{
    public class PartnerContactType
    {
        [Key]
        public Guid partnerContactTypeId { get; set; }

        [Display(Name="Partner Contact Type Name")]
        [Required(ErrorMessage="Partner Contact Type Name is a mandatory field")]
        public String partnerContactTypeName { get; set; }
    }
}