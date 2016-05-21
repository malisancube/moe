using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModLocation.Models;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;
namespace Aims.Areas.ModProposal.Models
{
    public class ProposalLocation
    {
        private AimsDataContext db = new AimsDataContext();
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid proposalLocationId { get; set; }

        [Display(Name="Proposal Title")]
        [Required(ErrorMessage="The proposal title is a mandatory field")]
        public Guid proposalId { get; set; }
        public Guid locationId { get; set; }
 
        public virtual Location locations { get; set; }
        public virtual Proposal Proposals { get; set; }
    }
}