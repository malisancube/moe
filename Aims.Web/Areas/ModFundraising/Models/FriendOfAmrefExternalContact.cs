namespace Aims.Areas.ModFundraising.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class FriendOfAmrefExternalContact
    {
        public Guid friendOfAmrefExternalContactId { get; set; }

        [Display(Name = "Friend of AMREF")]
        [Required(ErrorMessage = "Friend of AMREF is a mandatory field")]
        public Guid friendOfAmrefId { get; set; }

        [Display(Name = "External contact's name")]
        public String externalContactName { get; set; }

        [Display(Name = "External contact's address")]
        [Required(ErrorMessage = "External contact's address is a mandatory field")]
        public String externalContactAddress { get; set; }


        public virtual FriendOfAmref FriendsOfAmref { get; set; }
    }
}