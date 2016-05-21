namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectStatus : IEntity
    {
        [Key]
        [Column("projectStatusId")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        [Display(Name = "Project Status Name")]
        [Required(ErrorMessage = "The name of the project status is a mandatory field")]
        public String projectStatusName { get; set; }

        [Display(Name = "Status Active")]
        public bool statusActive { get; set; }
    }
}