namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class SponsorAddressType
    {
        public Guid sponsorAddressTypeId { get; set; }

        [Display(Name = "Sponsor Address Type")]
        [Required(ErrorMessage = "Sponsor Address type is a mandatory field")]
        public String addressTypeName { get; set; }
    }
}