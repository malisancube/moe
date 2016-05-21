using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModProposal.Models;

namespace Aims.Web.Areas.ModProposal.Models
{
    public class ProposalCorecepient
    {
        public Guid proposalCorecepientId { get; set; }

        [Display(Name ="Proposal Title")]
        [Required(ErrorMessage ="Proposal Title is a mandatory field")]
        public Guid proposalId { get; set; }

        [Display(Name ="Name of Co-recepient")]
        [Required(ErrorMessage ="Name of Co-recepient is a mandatory field")]
        public String corecepientName { get; set; }
        
        public virtual Proposal proposals { get; set; }
    }
}