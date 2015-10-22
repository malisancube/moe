namespace Aims.Areas.ModRAWB.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class AccountCategoryCodeType
    {
        [Key]
        public Guid accountCategoryCodeTypeId { get; set; }

        [Display(Name = "Account Category Code Type")]
        [Required(ErrorMessage = "The account category code type's name is a mandatory field")]
        public String accountCategoryCodeTypeName { get; set; }
    }
}