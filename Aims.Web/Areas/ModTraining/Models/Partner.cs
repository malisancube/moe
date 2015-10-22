namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class Partner
    {
        [Key]
        public Guid partnerId { get; set; }

        [Display(Name = "Partner Name")]
        [Required(ErrorMessage = "Partner Name is a mandatory field")]
        public String partnerName { get; set; }
    }
}