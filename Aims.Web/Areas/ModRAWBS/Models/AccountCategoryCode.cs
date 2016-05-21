using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModRAWB.Models
{
    public class AccountCategoryCode
    {
        [Key]
        public Guid accountCategoryCodeId { get; set; }
        [Display(Name="Account Category Code Type")]
        [Required(ErrorMessage="Account category code type is a mandatory field")]
        public Guid accountCategoryCodeTypeId { get; set; }

        [Display(Name="Account Category")]
        [Required(ErrorMessage="Account Category is a mandatory field")]
        public Guid accountCategoryId { get; set; }
        
        [Display(Name="Code Value")]
        [Required(ErrorMessage="Code Value is a mandatory field")]
        public String codeValue { get; set; }
        public virtual AccountCategory AccountCategories { get; set; }
        public virtual AccountCategoryCodeType AccountCategoryCodeTypes { get; set; }
    }
}