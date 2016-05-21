using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModProposal.Models
{
    public class ProposalObjective
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid proposalObjectiveId { get; set; }

        [Display(Name = "Proposal Title")]
        [Required(ErrorMessage = "The proposal title is a mandatory field")]
        public Guid proposalId { get; set; }

        [Display(Name = "Objective")]
        [Required(ErrorMessage = "The objective is a maandatory field")]
        public String objective { get; set; }

        [Display(Name = "Objective's status(Check if active)")]
        public bool active { get; set; }

        public Proposal Proposals { get; set; }
    }
}