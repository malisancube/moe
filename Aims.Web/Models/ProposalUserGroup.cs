using Aims.Areas.ModProposal.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Models
{
    public class ProposalUserGroup
    {
        public Guid proposalUserGroupId { get; set; }

        [Display(Name = "User Name")]
        [Required(ErrorMessage = "User Name is a mandatory field")]
        public String emailAddress { get; set; }

        [Display(Name = "Project Name")]
        [Required(ErrorMessage = "Project Name is a mandatory field")]
        public Guid proposalId { get; set; }

        [Display(Name = "User group")]
        [Required(ErrorMessage = "user Group is a mandatory field")]
        public Guid groupRoleId { get; set; }

        public bool approved { get; set; }

        public virtual Proposal Proposals { get; set; }
        public virtual GroupRole GroupRoles { get; set; }
    }
}