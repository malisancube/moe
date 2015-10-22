using System;
using System.Collections.Generic;
using System.Linq;
usiusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using ModLocation.Models;mespace Aims.Areas.ModProject.Models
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