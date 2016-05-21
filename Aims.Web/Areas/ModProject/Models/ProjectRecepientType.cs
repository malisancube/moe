namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectRecepientType : IEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("projectRecepientTypeId")]
        public Guid Id { get; set; }

        [Display(Name = "Recepient type Name")]
        [Required(ErrorMessage = "Recepient type name is a mandatory field")]
        public String recepientTypeName { get; set; }

        [Display(Name = "Status")]
        public bool projectRecepientTypeStatus { get; set; }
    }
}