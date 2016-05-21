using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModLocation.Models;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModProject.Models
{
    public class ProjectLocation : IEntity
    {
        private AimsDataContext db = new AimsDataContext();
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("projectLocationId")]
        public Guid Id { get; set; }

        public Guid projectId { get; set; }

        [Display(Name = "Location")]
        [Required(ErrorMessage = "Location is a mandatory field")]
        public Guid locationId { get; set; }

        public virtual Location Locations { get; set; }

        public virtual Project Project { get; set; }
    }
}