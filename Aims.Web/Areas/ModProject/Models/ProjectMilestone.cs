using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModProject.Models
{
    public class ProjectMilestone
    {
        public Guid projectMilestoneId { get; set; }

        [Display(Name = "Project Title")]
        [Required(ErrorMessage = "Project title is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Milestone Statement")]
        [Required(ErrorMessage = "Milestone Statement is a mandatory field")]
        public String milestoneName { get; set; }

        [Display(Name = "Description of the milestone")]
        [Required(ErrorMessage = "Description of the milestone is a mandatory field")]
        public String milestoneDescription { get; set; }

        [Display(Name = "Person Responsible")]
        [Required(ErrorMessage = "Person Responsible is a mandatory field")]
        public Guid projectMemberId { get; set; }

        [Display(Name = "Expected Completion Date")]
        [Required(ErrorMessage = "Expected Completion Date is a mandatory field")]
        public DateTime expectedCompletionDate { get; set; }

        [Display(Name = "Partner Responsible")]
        public Guid projectPartnerId { get; set; }

        public virtual ProjectMember ProjectMembers { get; set; }

        public virtual ProjectPartner ProjectPartners { get; set; }
    }
}