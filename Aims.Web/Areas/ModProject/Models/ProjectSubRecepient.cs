namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class ProjectSubRecepient
    {
        public Guid projectSubRecepientId { get; set; }

        [Display(Name = "Project title")]
        [Required(ErrorMessage = "Project Title is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Sub Recepient")]
        [Required(ErrorMessage = "Sub Recepient Name is a mandatory field")]
        public String subRecepientName { get; set; }

        [Display(Name = "Amount Alloted")]
        [Required(ErrorMessage = "Amount Alloted is a mandatory field")]
        public int budgetAllocation { get; set; }

        [Display(Name = "Is the partnership active?")]
        public bool status { get; set; }

        public virtual Project Projects { get; set; }
    }
}