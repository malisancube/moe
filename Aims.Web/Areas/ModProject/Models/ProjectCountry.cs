namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using ModLocation.Models;

    public class ProjectCountry : IEntity
    {
        private AimsDataContext db = new AimsDataContext();

        [Column("projectCountryId")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        [Display(Name = "Project")]
        [Required(ErrorMessage = "Project is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Country")]
        [Required(ErrorMessage = "Country is a mandatory field")]
        public Guid countryId { get; set; }

        public virtual Project Projects { get; set; }

        public virtual Country Countrys { get; set; }
    }
}