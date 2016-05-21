using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;
using Aims.Areas.ModFundraising.Models;

namespace Aims.Areas.ModFundraise.Models
{
    public class FriendOfAmrefOrganisationContactPerson
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        public Guid friendOfAmrefOrganisationContactPersonId { get; set; }

        [Display(Name="Name of organisation")]
        [Required(ErrorMessage="Name of organisation is a mandatory field")]
        public Guid organisationId { get; set; }

        [Display(Name="Friend of Amref in contact")]
        [Required(ErrorMessage="Friend of Amref in contact is a mandatory field")]
        public String FriendOfAmrefName { get; set; }

        public Guid friendOfAmrefId { get; set; }

        [Display(Name = "Amref Focal Person")]
        [Required(ErrorMessage = "Amref Focal Person is a mandatory field")]
        public String PersonName { get; set; }


        public Guid setFriendId()
        {
            friendOfAmrefId = db.FriendOfAmrefs.Where(f => f.friendOfAmrefName == FriendOfAmrefName).First().friendOfAmrefId;
            return friendOfAmrefId;
        }
        public Guid personId { get; set; }
        public Guid setPersonId()
        {
            personId = db.People.Where(p => p.FullName == PersonName).First().Id;
            return personId;
        }

        [Display(Name="Is this contact still active?")]
        public bool contactActive { get; set; }

        public virtual FriendOfAmref FriendsOfAmref { get; set; }
        public virtual Organisation Organisations { get; set; }
    }
}