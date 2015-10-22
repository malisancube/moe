namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class ContactType
    {
        [Key]
        public Guid contactTypeId { get; set; }

        [Display(Name = "Name of contact type")]
        [Required(ErrorMessage = "Contact type is a mandatory field")]
        public String contactTypeName { get; set; }

        [Display(Name = "Contact Active")]
        public bool contactActive { get; set; }
    }
}