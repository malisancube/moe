using System;
using System.Collections.Generic;
using System.Linq;
usinusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using ModDonor.Models;amespace Aims.Areas.ModProposal.Models
{
    public class ProposalDonor
    {
        private AimsDataContext db = new AimsDataContext();
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid proposalDonorId { get; set; }

        [Display(Name="Proposal Title")]
        [Required(ErrorMessage="The proposal title is a mandatory field")]
        public Guid proposalId { get; set; }

        public Guid donorId { get; set; }

        public virtual Proposal Proposals { get; set; }
        public virtual Donor Donors { get; set; }
    }
}