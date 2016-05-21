using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModProposal.Models
{
    public class ProposalFeedback
    {
        [Key]
        public Guid proposalFeedbackId { get; set; }

        [Display(Name="Proposal Title")]
        [Required(ErrorMessage="Proposal Title ")]
        public Guid proposalId { get; set; }

        [Display(Name="Proposal Feedback Name")]
        [Required(ErrorMessage = "Proposal feedback name is required")]
        public String proposalFeedbackName { get; set; }

        public virtual Proposal Proposals { get; set; }
    }
}