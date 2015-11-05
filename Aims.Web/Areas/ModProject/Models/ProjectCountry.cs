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
    public class ProjectCountry
    {
        private AimsDataContext db = new AimsDataContext();
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid projectCountryId { get; set; }

        [Display(Name="Project")]
        [Required(ErrorMessage="Project is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Country")]
        [Required(ErrorMessage = "Country is a mandatory field")]
        public Guid countryId { get; set; }

        public virtual Project Projects { get; set; }

        public virtual Country Countrys { get; set; }
    }
}