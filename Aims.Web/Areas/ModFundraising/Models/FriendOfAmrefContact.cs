namespace Aims.Areas.ModFundraising.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class FriendOfAmrefContact
    {
        [Key]
        public Guid friendOfAmrefContactId { get; set; }

        [Display(Name = "Friend of Amref")]
        [Required(ErrorMessage = "This field is a mandatory field")]
        public Guid friendOfAmrefId { get; set; }

        [Display(Name = "Friend of Amref Contact Type")]
        [Required(ErrorMessage = "This field is a mandatory field")]
        public Guid contactTypeId { get; set; }

        [Display(Name = "Friend of Amref Address")]
        [Required(ErrorMessage = "This field is a mandatory field")]
        public String friendOfAmrefAddress { get; set; }

        public virtual FriendOfAmref FriendsOfAmref { get; set; }
        // public virtual ContactType ContactTypes { get; set; }
    }
}