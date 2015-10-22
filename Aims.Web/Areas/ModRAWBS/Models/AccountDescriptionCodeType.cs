namespace Aims.Areas.ModRAWB.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class AccountDescriptionCodeType
    {
        [Key]
        public Guid accountDescriptionCodeTypeId { get; set; }

        [Display(Name = "Code Type Name")]
        [Required(ErrorMessage = "Code Type Name is a mandatory field")]
        public String accountDescriptionCodeTypeName { get; set; }
    }
}