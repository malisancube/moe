namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class Tutor
    {
        [Key]
        public Guid tutorId { get; set; }

        [Display(Name = "Last Name")]
        [Required(ErrorMessage = "Last Name")]
        public String lastName { get; set; }

        [Display(Name = "Other Names")]
        [Required(ErrorMessage = "Other Names")]
        public String otherNames { get; set; }

        public string FullName
        {
            get { return lastName + ", " + otherNames; }
        }
    }
}