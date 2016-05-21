using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModLocation.Models
{
    public class Location
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid locationId { get; set; }

        [Display(Name="Location Name")]
        [Required(ErrorMessage="Name of the location is a mandatory field")]
        public String locationName { get; set; }

        [Display(Name="Country")]
        [Required(ErrorMessage="The Country is a mandatory field")]
        public Guid countryId { get; set; }

        [Display(Name="Location Level")]
        [Required(ErrorMessage="The location level is a mandatory field")]
        public Guid locationLevelId { get; set; }

        [Display(Name="Location Active(Check if active)")]
        public bool locationStatus { get; set; }

        public virtual Country Countries { get; set; }
        public virtual LocationLevel LocationLevels { get; set; }
    }
}