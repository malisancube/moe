using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModRAWB.Models
{
    public class AccountCategoryCodeType
    {
        [Key]
        public Guid accountCategoryCodeTypeId { get; set; }
        
        [Display(Name="Account Category Code Type")]
        [Required(ErrorMessage="The account category code type's name is a mandatory field")]
        public String accountCategoryCodeTypeName { get; set; }
    }
}