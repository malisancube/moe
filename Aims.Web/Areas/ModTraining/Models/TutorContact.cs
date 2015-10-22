namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class TutorContact
    {
        [Key]
        public Guid tutorContactId { get; set; }

        [Display(Name = "Contact Type")]
        [Required(ErrorMessage = "Contact Type is required")]
        public Guid tutorContactTypeId { get; set; }

        [Display(Name = "Contact Value")]
        [Required(ErrorMessage = "Contact Value is required")]
        public String contactValue { get; set; }

        public virtual TutorContactType TutorContactTypes { get; set; }
    }
}