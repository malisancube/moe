using System;
using System.Collections.Generic;
using System.Linq;
usiusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;espace Aims.Areas.ModProject.Models
{
    public class ProjectStatus
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid projectStatusId { get; set; }

        [Display(Name="Project Status Name")]
        [Required(ErrorMessage="The name of the project status is a mandatory field")]
        public String projectStatusName { get; set; }

        [Display(Name="Status Active")]
        public bool statusActive { get; set; }

    }
}