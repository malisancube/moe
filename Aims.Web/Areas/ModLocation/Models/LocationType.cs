using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModLocation.Models
{
    public class LocationType
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid locationTypeId { get; set; }

        [Display(Name="Name of location type")]
        [Required(ErrorMessage="Name of Location type is a mandatory field")]
        public String locationTypeName { get; set; }
        
        [Display(Name="Status(Check if active)")]
        public bool locationTypeStatus { get; set; }
    }
}