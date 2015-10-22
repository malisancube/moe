using System;
using System.Collections.Generic;
using System.Linq;
usiusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using ModLocation.Models;namespace Aims.Areas.ModProject.Models
{
    public class ProjectLocation
    {
        private AimsDataContext db = new AimsDataContext();
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid projectLocationId { get; set; }

        public Guid projectId { get; set; }

        [Display(Name = "Location")]
        [Required(ErrorMessage = "Location is a mandatory field")]
        public Guid locationId { get; set; }

        public virtual Location Locations { get; set; }
        public virtual Project Project { get; set; }
    }
}