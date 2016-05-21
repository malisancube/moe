namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectAttribute : IEntity
    {
        [Key]
        [Column("projectAttributeId")]
        public Guid Id { get; set; }

        [Display(Name = "Project Name")]
        [Required(ErrorMessage = "Project Name is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Project Attribute Type")]
        [Required(ErrorMessage = "Project Attribute Type is a mandatory field")]
        public Guid projectAttributeTypeId { get; set; }

        [Display(Name = "Attribute Value")]
        [Required(ErrorMessage = "Attribute Value is a mandatory field")]
        public String attributeValue { get; set; }

        public virtual Project Projects { get; set; }

        public virtual ProjectAttributeType ProjectAttributeTypes { get; set; }
    }
}