using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModDonor.Models
{
    public class DonorCategoryType
    {
        [Key]
        public Guid donorCategoryTypeId { get; set; }

        [Display(Name="Donor Category type")]
        [Required(ErrorMessage="The category name is a mandatory field")]
        public String categoryName { get; set; }

        [Display(Name="Category type Status(Check if active)")]
        public bool categoryStatus { get; set; }
    }
}