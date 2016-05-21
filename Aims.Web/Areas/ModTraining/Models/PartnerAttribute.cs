using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class PartnerAttribute
    {
        [Key]
        public Guid partnerAttributeId { get; set; }

        [Display(Name = "Partner Name")]
        [Required(ErrorMessage = "Partner Name is a mandatory field")]
        public Guid partnerId { get; set; }

        [Display(Name = "Partner Attribute Type")]
        [Required(ErrorMessage = "Partner Attribute Type is a mandatory field")]
        public Guid partnerAttributeTypeId { get; set; }

        [Display(Name = "Attribute Value")]
        [Required(ErrorMessage = "Attribute Value is a mandatory field")]
        public String attributeValue { get; set; }

        public virtual Partner Partners { get; set; }
        public virtual PartnerAttributeType PartnerAttributeTypes { get; set; }
    }
}