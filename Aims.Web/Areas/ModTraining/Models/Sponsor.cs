namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class Sponsor
    {
        [Key]
        public Guid sponsorId { get; set; }

        [Display(Name = "Sponsor Name")]
        [Required(ErrorMessage = "Sponsor Name is a mandatory field")]
        public String sponsorName { get; set; }

        [Display(Name = "Contact person")]
        [Required(ErrorMessage = "Contact person is a mandatory field")]
        public String contactPerson { get; set; }
    }
}