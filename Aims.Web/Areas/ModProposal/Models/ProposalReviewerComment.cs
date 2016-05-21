using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;
using Aims.Areas.ModProposal.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Web.Areas.ModProposal.Models
{
    public class ProposalReviewerComment:IEntity
    {
        public Guid Id { get; set; }

        [Display(Name = "Proposal")]
        [Required(ErrorMessage = "Proposal is a mandatory field")]
        public Guid proposalReviewerId { get; set; }

        [Display(Name = "Date Review comments were submitted")]
        [Required(ErrorMessage = "Date of review comment submission is a mandatory field")]
        public DateTime dateCommented { get; set; }

        [Display(Name = "Comments")]
        public String comment { get; set; }

        [Display(Name = "Review Posted By")]
        [Required(ErrorMessage = "Person posting the review is a mandatory field")]
        public Guid personId { get; set; }

        [Display(Name = "Sign off")]
        public bool signedOff { get; set; }

        [Display(Name = "Mark as submitted to Donor")]
        public bool submittedToDonor { get; set; }

        [Display(Name = "Date Submitted to Donor")]
        [Required(ErrorMessage = "Date of Submission to Donor is a mandatory field")]
        public DateTime dateSubmittedToDonor { get; set; }

        [ForeignKey("proposalReviewerId")]
        public virtual ProposalReviewer ProposalReviewers { get; set; }

        [ForeignKey("personId")]
        public virtual Person Reviewer { get; set; }

    }
}