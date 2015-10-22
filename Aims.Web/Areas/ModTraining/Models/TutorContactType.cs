namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class TutorContactType
    {
        [Key]
        public Guid tutorContactTypeId { get; set; }

        [Display(Name = "Contact Type Name")]
        [Required(ErrorMessage = "Contact Type Name is required")]
        public String contactTypeName { get; set; }
    }
}