using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModFundraising.Models
{
    public class OrganisationActivity
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid organisationActivityId { get; set; }
        
        [Display(Name="Organisation")]
        [Required(ErrorMessage="Organisation is a mandatory field")]
        public Guid organisationId { get; set; }

        [Display(Name = "Amref Contact person")]
        [Required(ErrorMessage = "Amref Contact person is a mandatory field")]
        public String PersonName { get; set; }

        [Display(Name="Friend of Amref contact person")]
        [Required(ErrorMessage="Friend of Amref Contact Person is a mandatory field")]
        public String FriendOfAmrefName { get; set; }

        public Guid friendOfAmrefId { get; set; }

        [Display(Name="Summary of activity")]
        [Required(ErrorMessage="Summary of activity is a mandatory field")]
        public String activitySummary { get; set; }
        
        [Display(Name="Date of activity")]
        [Required(ErrorMessage="Date of activity is a mandatory field")]
        public DateTime dateOfActivity { get; set; }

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
        public virtual FriendOfAmref FriendsOfAmref { get; set; }
        public virtual Organisation Organisations { get; set; }
       // public virtual Person Persons { get; set; } 

    }
}