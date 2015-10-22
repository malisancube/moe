using System;
using System.Collections.Generic;
using System.Linq;
usinusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using ModAmrefOffice.Models;espace Aims.Areas.ModProposal.Models
{
    public class ProposalImplementingOffice
    {
        private AimsDataContext db = new AimsDataContext();

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid proposalImplementingOfficeId { get; set; }
        [Display(Name="Proposal Title")]
        [Required(ErrorMessage="Proposal Title is a mandatory field")]
        public Guid proposalId { get; set; }

        [Display(Name = "AmreF Office")]
        [Required(ErrorMessage = "Amref Office is a mandatory field")]
        public Guid amrefOfficeId { get; set; }

        public virtual AmrefOffice AmrefOffices { get; set; }
        public virtual Proposal Proposal { get; set; }
    }
}