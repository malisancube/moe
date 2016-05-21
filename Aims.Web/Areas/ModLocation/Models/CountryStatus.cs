using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModLocation.Models
{
    public class CountryStatus
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid countryStatusId { get; set; }

        [Display(Name="Country Status Name")]
        [Required(ErrorMessage="Country status is a mandatory field")]
        public String countryStatusName { get; set; }

        [Display(Name = "Status Active(Check if Status is active)")]
        public bool statusActive { get; set; }
    }
}