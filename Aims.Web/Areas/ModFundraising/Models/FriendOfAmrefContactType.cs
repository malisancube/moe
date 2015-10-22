namespace Aims.Areas.ModFundraising.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class FriendOfAmrefContactType
    {
        [Key]
        public Guid friendOfAmrefContactTypeId { get; set; }

        [Display(Name = "Friend of Amref Contact Type Name")]
        [Required(ErrorMessage = "This field is a mandatory field")]
        public String friendOfAmrefContactTypeName { get; set; }
    }
}