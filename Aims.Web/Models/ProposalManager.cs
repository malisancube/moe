using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Models
{
    public class ProposalManager
    {
        [Key]
        public Guid proposalManagerId { get; set; }

        [Display(Name = "Person Name")]
        public Guid personId { get; set; }

       // public Guid proposalId { get; set; }

        public virtual Person Persons { get; set; }
      //  public virtual Proposal Proposal { get; set; }
    }
}