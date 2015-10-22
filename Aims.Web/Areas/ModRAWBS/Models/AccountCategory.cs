namespace Aims.Areas.ModRAWB.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class AccountCategory
    {
        [Key]
        public Guid accountCategoryId { get; set; }

        [Display(Name = "Category Name")]
        [Required(ErrorMessage = "Category Name is a mandatory field")]
        public String categoryName { get; set; }
    }
}