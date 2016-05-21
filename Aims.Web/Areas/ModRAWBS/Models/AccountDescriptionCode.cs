using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModRAWB.Models
{
    public class AccountDescriptionCode
    {
        [Key]
        public Guid accountDescriptionCodeId { get; set; }
        [Display(Name="Account Description Code Type")]
        [Required(ErrorMessage="Account Description Code Type is a mandatory field")]
        public Guid accountDescriptionCodeType { get; set; }
        [Display(Name="Account Description")]
        [Required(ErrorMessage="Account Description is a mandatory field")]
        public Guid accountDescriptionId { get; set; }
        [Display(Name = "Code Value")]
        [Required(ErrorMessage = "Code Value is a mandatory field")]
        public String codeValue { get; set; }

        public virtual AccountDescription AccountDescriptions { get; set; }
        public virtual AccountDescriptionCodeType AccountDescriptionCodeTypes { get; set; }
    }
}