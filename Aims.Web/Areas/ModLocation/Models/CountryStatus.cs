namespace Aims.Areas.ModLocation.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class CountryStatus
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid countryStatusId { get; set; }

        [Display(Name = "Country Status Name")]
        [Required(ErrorMessage = "Country status is a mandatory field")]
        public String countryStatusName { get; set; }

        [Display(Name = "Status Active(Check if Status is active)")]
        public bool statusActive { get; set; }
    }
}