using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class SponsorAttributeType
    {
        [Key]
        public Guid sponsorAttributeTypeId { get; set; }
        [Display(Name="Attribute Name")]
        [Required(ErrorMessage="Attribute Name is a mandatory field")]
        public String attributeTyepeName { get; set; }
     
    }
}