using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModFundraising.Models
{
    public class FriendOfAmrefContactType
    {
        [Key]
        public Guid friendOfAmrefContactTypeId { get; set; }

        [Display(Name = "Friend of Amref Contact Type Name")]
        [Required(ErrorMessage = "This field is a mandatory field")]
        public String friendOfAmrefContactTypeName { get; set; }
    }
}