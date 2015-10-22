namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class PartnerContact
    {
        [Key]
        public Guid partnerContactId { get; set; }

        [Display(Name = "Partner Name")]
        [Required(ErrorMessage = "Partner Name is a mandatory field")]
        public Guid partnerId { get; set; }

        [Display(Name = "Partner Contact Type")]
        [Required(ErrorMessage = "Partner Contact Type is a mandatory field")]
        public Guid contactTypeId { get; set; }

        [Display(Name = "Partner Contact Value")]
        [Required(ErrorMessage = "Partner Contact Value is a mandatory field")]
        public String partnerContactValue { get; set; }

        public virtual Partner Partners { get; set; }
        public virtual ContactType ContactTypes { get; set; }
    }
}