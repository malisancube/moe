using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModTraining.Models
{
    public class SponsorAddressType
    {

        public Guid sponsorAddressTypeId { get; set; }
        
        [Display(Name="Sponsor Address Type")]
        [Required(ErrorMessage="Sponsor Address type is a mandatory field")]
        public String addressTypeName { get; set; }
    }
}