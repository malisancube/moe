using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Aims.Areas.ModProposal.Models
{
    public class ProposalSubmissionType
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid proposalSubmissionTypeId { get; set; }

        [Display(Name="Proposal Submission Type")]
        [Required(ErrorMessage="Proposal submission type is a mandatory field")]
        public String submissionTypeName { get; set; }

        [Display(Name="Status of Submission type(Check if active)")]
        public bool submissionTypeStatus { get; set; }
    }
}