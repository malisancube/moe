namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using ModAmrefOffice.Models;

    public class ProjectImplementingOffice : IEntity
    {
        [Key]
        [Column("projectImplementingOfficeId")]
        public Guid Id { get; set; }

        [Display(Name = "Project Name")]
        [Required(ErrorMessage = "Project Name is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "AmreF Office")]
        [Required(ErrorMessage = "Amref Office is a mandatory field")]
        public Guid amrefOfficeId { get; set; }

        public virtual Project Projects { get; set; }

        public virtual AmrefOffice AmrefOffices { get; set; }
    }
}