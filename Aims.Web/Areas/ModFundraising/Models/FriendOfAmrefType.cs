namespace Aims.Areas.ModFundraising.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class FriendOfAmrefType
    {
        [Key]
        public Guid friendOfAmrefTypeId { get; set; }

        [Display(Name = "Friend of Amref Type Name")]
        [Required(ErrorMessage = "This field is a mandatory field")]
        public String friendOfAmrefTypeName { get; set; }

        [Display(Name = "Friend of Amref Type Active")]
        public bool friendTypeActive { get; set; }
    }
}