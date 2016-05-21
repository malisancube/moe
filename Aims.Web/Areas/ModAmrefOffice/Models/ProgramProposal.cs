using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModProposal.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.Models
{
    public class ProgramProposal : IEntity
    {
        [Key]
        [Column("programProposalId")]
        public Guid Id { get; set; }

        [Display(Name = "Proposal Title")]
        [Required(ErrorMessage = "Proposal Title is a mandatory field")]
        public Guid proposalId { get; set; }

        [Display(Name = "Program")]
        [Required(ErrorMessage = "Program is a mandatory field")]
        public Guid officeProgramId { get; set; }

        [ForeignKey("officeProgramId")]
        public virtual OfficeProgram OfficePrograms { get; set; }

        [ForeignKey("proposalId")]
        public virtual Proposal Proposals { get; set; }
    }
}