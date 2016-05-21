using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


namespace Aims.Web.Models
{
    public class MessageType
    {
        [Key]
        public Guid messageTypeId { get; set; }

        [Display(Name ="Message Type")]
        [Required(ErrorMessage ="Message Type is a mandatory field.")]
        public String messageTypeName { get; set; }

        [Display(Name ="Days before escalation")]
        [Required(ErrorMessage ="Days before escalation is a mandatory field. Enter zero if no escalation is required.")]
        public int escalationDays { get; set; }

        }
}