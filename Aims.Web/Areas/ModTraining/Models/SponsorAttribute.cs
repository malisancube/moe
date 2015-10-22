namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class SponsorAttribute
    {
        [Key]
        public Guid sponsorAttributeId { get; set; }

        [Display(Name = "Attribute Type")]
        [Required(ErrorMessage = "Attribute Type is mandatory field")]
        public Guid sponsorId { get; set; }

        [Display(Name = "Attribute Type")]
        [Required(ErrorMessage = "Attribute Type is mandatory field")]
        public Guid sponsorAttributeTypeId { get; set; }

        [Display(Name = "Attribute Value")]
        [Required(ErrorMessage = "Attribute Value is mandatory field")]
        public String attributeValue { get; set; }

        public virtual SponsorAttributeType SponsorAttributeTypes { get; set; }
        public virtual Sponsor Sponsors { get; set; }
    }
}