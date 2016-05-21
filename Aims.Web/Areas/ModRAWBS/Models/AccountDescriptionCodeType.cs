using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModRAWB.Models
{
    public class AccountDescriptionCodeType
    {
        [Key]
        public Guid accountDescriptionCodeTypeId { get; set; }
        [Display(Name="Code Type Name")]
        [Required(ErrorMessage="Code Type Name is a mandatory field")]
        public String accountDescriptionCodeTypeName { get; set; }

    }
}