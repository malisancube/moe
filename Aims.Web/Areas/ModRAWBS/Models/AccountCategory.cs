using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModRAWB.Models
{
    public class AccountCategory
    {
        [Key]
        public Guid accountCategoryId { get; set; }
        
        [Display(Name="Category Name")]
        [Required(ErrorMessage="Category Name is a mandatory field")]
        public String categoryName { get; set; }

        
    }
}