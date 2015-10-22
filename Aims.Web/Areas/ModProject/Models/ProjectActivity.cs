using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


namespace Aims.Areas.ModProject.Models
{
    public class ProjectActivity
    {
        public Guid projectActivityId { get; set; }

        [Display(Name="Project Title")]
        [Required(ErrorMessage="Project Title is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Activity")]
        [Required(ErrorMessage = "Activity is a mandatory field")]
        public String activity { get; set; }

        [Display(Name = "Expected Completion Date")]
        [Required(ErrorMessage = "Expected Completion Date is a mandatory field")]
        public DateTime expectedCompletionDate { get; set; }

        [Display(Name = "Actual Completion Date")]
        public DateTime actualCompletionDate { get; set; }

        [Display(Name = "Comments")]
        public String comments { get; set; }

        [Display(Name = "Is activity Closed?")]
        public bool done { get; set; }

        public virtual Project Projects { get; set; }
    }
}