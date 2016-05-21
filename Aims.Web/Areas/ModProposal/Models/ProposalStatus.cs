using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModProposal.Models
{
    public class ProposalStatus
    {
        [Key]
        public Guid proposalStatusId { get; set; }

        [Display(Name="Proposal Status Name")]
        [Required(ErrorMessage="The name of the proposal Status is a mandatory field")]
        public String proposalStatusName { get; set; }

        [Display(Name = "Status Active")]
        public bool statusActive { get; set; }
    }
}