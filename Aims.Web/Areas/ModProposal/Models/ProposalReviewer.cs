using Aims.Areas.ModProposal.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModProposal.Models
{
    public class ProposalReviewer:IEntity
    {
        [Key]
        [Column("proposalReviewerId")]
        public Guid Id { get; set; }

        [Display(Name = "Proposal Title")]
        [Required(ErrorMessage = "proposal Title is a mandatory field")]
        public Guid proposalId { get; set; }

        [Display(Name = "Lead Reviewer")]
        [Required(ErrorMessage = "Lead Reviewer is a mandatory field")]
        public Guid reviewerId { get; set; }

        [Display(Name = "Lead Reader")]
        [Required(ErrorMessage = "Lead Reader is a mandatory field")]
        public Guid readerId { get; set; }

        [Display(Name = "Assigned by")]
        [Required(ErrorMessage = "Person assigning is a mandatory field")]
        public Guid assigner { get; set; }

        [Display(Name = "Date of Assignment")]
        [Required(ErrorMessage = "Date of Assignment is a mandatory field")]
        public DateTime dateAssigned { get; set; }

        [Display(Name = "Comments")]
        public String comments { get; set; }


        [ForeignKey("proposalId")]
        public virtual Proposal Proposals { get; set; }

        [ForeignKey("reviewerId")]
        public virtual Person Reviewer { get; set; }

        [ForeignKey("readerId")]
        public virtual Person Reader { get; set; }

        [ForeignKey("assigner")]
        public virtual Person AssignedBy { get; set; }
    }
}