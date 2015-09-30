using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.Models;
namespace Aims.Areas.ModProject.Models
{
    public class ProjectImplementingOffice
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        public Guid projectImplementingOfficeId { get; set; }
        [Display(Name="Project Name")]
        [Required(ErrorMessage="Project Name is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "AmreF Office")]
        [Required(ErrorMessage = "Amref Office is a mandatory field")]
        public Guid amrefOfficeId { get; set; }

        public virtual Project Projects { get; set; }
        public virtual AmrefOffice AmrefOffices { get; set; }
    }
}