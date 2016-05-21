using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Models;

namespace Aims.Areas.ModProposal.Models
{
    public class ProposalSubmission
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid proposalSubmissionId { get; set; }

        [Display(Name="Proposal Title")]
        [Required(ErrorMessage="The proposal title is a mandatory field")]
        public Guid  proposalId { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name="Date of submission")]
        [Required(ErrorMessage="The date of submission is a mandatory field")]
        public DateTime submissionDate { get; set; }


        [Display(Name="File name")]
        public String docfilename { get; set; }

        [Display(Name="Version")]
        [Required(ErrorMessage="Document version is a mandatory field")]
        public String documentVersion { get; set; }

        [Display(Name="Proposal Submission Type")]
        [Required(ErrorMessage="The submission type is a mandatory field")]
        public Guid proposalSubmissionTypeId { get; set; }

        public bool reviewerSubmission { get; set; } 

        [Display(Name ="Comments")]
        public String comments { get; set; }

        [Display(Name = "Submitted By")]
        public Guid? personId { get; set; }


        public virtual ProposalSubmissionType ProposalSubmissionTypes { get; set; }
        public virtual Proposal Proposals { get; set; }

        public virtual Person submitter { get; set; }
    }
}