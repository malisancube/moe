using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Aims.Models;

namespace Aims.Areas.ModFundraising.Models
{
    public class FrAction
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        public Guid actionId { get; set; }

        [Display(Name = "Action Description")]
        [Required(ErrorMessage = "Action Description is a mandatory field")]
        public String actionDescription { get; set; }

        [DisplayFormat(DataFormatString = "{0:d}", ApplyFormatInEditMode = true)]
        [Display(Name = "Date Due")]
        [Required(ErrorMessage = "Date Due is a mandatory field")]
        public DateTime dateDue { get; set; }

        [Display(Name = "Friend of Amref")]
        [Required(ErrorMessage = "This field is a mandatory field")]
        public Guid friendOfAmrefId { get; set; }

        [Display(Name = "Outcome in Cash")]
        [Required(ErrorMessage = "This field is a mandatory field")]
        public bool outcomeInCash { get; set; }

        [Display(Name = "Outcome in Kind")]
        [Required(ErrorMessage = "This field is a mandatory field")]
        public bool outcomeInKind { get; set; }

        [Display(Name = "Remarks")]
        [Required(ErrorMessage = "This field is a mandatory field")]
        public String remarks { get; set; }

        [Display(Name = "Action Done")]
        [Required(ErrorMessage = "This field is a mandatory field")]
        public bool actionDone { get; set; }

        public virtual FriendOfAmref FriendsOfAmref { get; set; }
    }
}