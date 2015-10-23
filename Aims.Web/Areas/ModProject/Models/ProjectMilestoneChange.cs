using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModProject.Models
{
    public class ProjectMilestoneChange
    {
        public Guid projectMilestoneChangeId { get; set; }

        [Display(Name = "Milestone Statement")]
        [Required(ErrorMessage = "Milestone Statement is a mandatory field")]
        public Guid projectMilestoneId { get; set; }

        [Display(Name = "Changes made")]
        [Required(ErrorMessage = "Changes made is a mandatory field")]
        public String ChangeMade { get; set; }


        [Display(Name = "Reason for Change")]
        [Required(ErrorMessage = "Reason for change is a mandatory field")]
        public String reasonForChange { get; set; }

        public DateTime dateChanged { get; set; }

        [Display(Name = "New Expected date of Completion")]
        [Required(ErrorMessage = "Expected date of completion is a mandatory field")]
        public DateTime newCompletionDate { get; set; }

        public Guid personId { get; set; }
    }
}