namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectPartner : IEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("projectPartnerId")]
        public Guid Id { get; set; }

        public Guid projectId { get; set; }

        [Display(Name = "Partner's Name")]
        [Required(ErrorMessage = "Partner's name is a required field")]
        public String partnerName { get; set; }

        public virtual Project Projects { get; set; }
    }
}