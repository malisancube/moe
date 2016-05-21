using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModIndicator.Models
{
    public class DataFrequency
    {
        public Guid dataFrequencyId { get; set; }

        [Display(Name = "Data Frequency")]
        [Required(ErrorMessage = "Data Frequency Name is a mandatory field")]
        public String frequencyName { get; set; }

        [Display(Name = "Frequency in Months")]
        [Required(ErrorMessage = "Data Frequency is a mandatory field")]
        public int durationNumber { get; set; }
    }
}