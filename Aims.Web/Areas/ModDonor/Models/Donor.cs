using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModDonor.Models;

namespace Aims.Areas.ModDonor.Models
{
    public class Donor
    {
        public Guid donorId { get; set; }
        [Display(Name="Donor Name")]
        [Required(ErrorMessage="The name of the Donor is a mandatory field")]
        public String donorName { get; set; }

        [Display(Name="Name Abbreviation")]
        public String donorAbbrev { get; set; }
       
        [Display(Name="Donor Category")]
        [Required(ErrorMessage = "Donor Category is a mandatory field")]
        public Guid donorCategoryTypeId { get; set; }
       
        [Display(Name="Is Donor Active")]
        public bool donorActive { get; set; }

        public virtual DonorCategoryType DonorCategoryTypes { get; set; }
    }
}