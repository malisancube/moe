namespace Aims.Areas.ModFundraising.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class OrganisationContact
    {
        public Guid organisationContactId { get; set; }

        [Display(Name = "Organisation")]
        [Required(ErrorMessage = "Name of the organisation is a mandatory field")]
        public Guid organisationId { get; set; }

        [Display(Name = "Address Type")]
        [Required(ErrorMessage = "Address type is a mandatory field")]
        public Guid contactTypeId { get; set; }

        [Display(Name = "Address")]
        [Required(ErrorMessage = "Address is a mandatory field")]
        public String contact { get; set; }

        public virtual Organisation Organisations { get; set; }
        //public virtual ContactType ContactTypes { get; set; }
    }
}