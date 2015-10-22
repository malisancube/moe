using System;
using System.Collections.Generic;
using System.Linq;
usinusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using ModBusinessPlan.Models;amespace Aims.Areas.ModProposal.Models
{
    public class ProposalStrategicDirection
    {
        private AimsDataContext db = new AimsDataContext();

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid proposalStrategicDirectionId { get; set; }
        
        [Display(Name="Proposal Title")]
        [Required(ErrorMessage="The proposal title is a mandatory field")]
        public Guid proposalId { get; set; }

        [Display(Name = "Strategic Direction")]
        public Guid strategicDirectionId { get; set; }
       
        public virtual Proposal Proposals { get; set; }
        public virtual StrategicDirection StrategicDirections { get; set; }
    }
}