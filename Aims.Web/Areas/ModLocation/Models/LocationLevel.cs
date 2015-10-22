using System;
using System.Collections.Generic;
using System.Linq;
usinusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;space Aims.Areas.ModLocation.Models
{
    public class LocationLevel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid locationLevelId { get; set; }

        [Display(Name="Location type")]
        [Required(ErrorMessage="Location Type is a mandatory field")]
        public Guid locationTypeId { get; set; }

        [Display(Name="Location Level Name")]
        [Required(ErrorMessage="Location Level Name is a mandatory field")]
        public String locationLevelName { get; set; }

        [Display(Name="Location Level Active")]
        public bool locationLevelActive { get; set; }

       public virtual LocationType LocationTypes { get; set; }
    }
}