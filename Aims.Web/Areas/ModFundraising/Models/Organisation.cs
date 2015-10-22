namespace Aims.Areas.ModFundraising.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class Organisation
    {
        [Key]
        public Guid organisationId { get; set; }

        [Display(Name = "Name of organisation")]
        [Required(ErrorMessage = "Name of organisation is a mandatory field")]
        public String organisationName { get; set; }

        [Display(Name = "Is the organisation Active/Still in contact with AMREF?")]
        public bool organisationActive { get; set; }
    }
}