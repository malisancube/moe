using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModProposal.Models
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