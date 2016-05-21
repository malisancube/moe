using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;

namespace Aims.Web.Models
{
    public class PersonNotification
    {
        [Key]
        public Guid personNotificationId { get; set; }


        [Display(Name ="Message Owner")]
        [Required(ErrorMessage ="Message owner is a mandatory field")]
        public Guid personId { get; set; }

        [Display(Name ="Message")]
        [Required(ErrorMessage ="Message is a mandatory field")]
        public String message { get; set; }

        [Display(Name ="Message Type")]
        [Required(ErrorMessage ="Message type is a mandatory field")]
        public Guid messageTypeId { get; set; }

        [Display(Name ="Action Date")]
        [Required(ErrorMessage ="Action Date is a mandatory field")]
        public DateTime actionDate { get; set; }

        public bool escalated { get; set; }

        public bool closed { get; set; }


        public virtual Person Persons { get; set; }
        public virtual MessageType MessageTypes { get; set; }
    }
}