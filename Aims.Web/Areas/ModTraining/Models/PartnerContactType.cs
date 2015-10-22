namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class PartnerContactType
    {
        [Key]
        public Guid partnerContactTypeId { get; set; }

        [Display(Name = "Partner Contact Type Name")]
        [Required(ErrorMessage = "Partner Contact Type Name is a mandatory field")]
        public String partnerContactTypeName { get; set; }
    }
}