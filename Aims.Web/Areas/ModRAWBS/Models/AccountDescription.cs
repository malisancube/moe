using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModRAWB.Models
{
    public class AccountDescription
    {
        [Key]
        public Guid accountDescriptionId { get; set; }
        [Display(Name="Account Category")]
        [Required(ErrorMessage="Account Category is a mandatory field")]
        public Guid accountCategoryId { get; set; }
        [Display(Name="Description Name")]
        [Required(ErrorMessage="Description Name is a mandatory field")]
        public String accountDescritionName { get; set; }

        public virtual AccountCategory AccountCategories { get; set; }
    }
}