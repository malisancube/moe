using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModTraining.Models
{
    public class SponsorAddress
    {
        public Guid sponsorAddressId { get; set; }

        [Display(Name = "Sponsor Name")]
        [Required(ErrorMessage = "Sponsor Name is a mandatory field")]
        public Guid sponsorId { get; set; }

        [Display(Name="Sponsor Address Type")]
        [Required(ErrorMessage="Sponsor Address Type is a mandatory field")]
        public Guid contactTypeId { get; set; }

        [Display(Name="Address")]
        [Required(ErrorMessage="Address is a mandatory field")]
        public String sponsorAddressName { get; set; }

        public virtual ContactType ContactTypes { get; set; }
        public virtual Sponsor Sponsors { get; set; }
    }
}