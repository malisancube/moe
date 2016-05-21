using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Areas.ModProposal.Models;
using Aims.Models;

namespace Aims.Web.Areas.ModProposal.Models
{
    public class ProposalAssistantReviewer
    {
        [Key]
        [Column("proposalAssistantRevieweeId")]
        public Guid Id { get; set; }

        [Display(Name ="Proposal Title")]
        [Required(ErrorMessage ="Proposal Title is a mandatory field")]
        public Guid proposalId { get; set; }

        [Display(Name ="Reviewer Name")]
        [Required(ErrorMessage ="Reviewer Name is a mandatory title")]
        public Guid personId { get; set; }

        [Display(Name ="Deactivate Reviewer")]
        public bool active { get; set; }

        [ForeignKey("proposalId")]
        public virtual Proposal proposals { get; set; }

        [ForeignKey("personId")]
        public virtual Person people { get; set; }
    }
}