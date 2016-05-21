namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using ModDonor.Models;

    public class ProjectDonor : IEntity
    {
        private AimsDataContext db = new AimsDataContext();

        [Key]
        [Column("projectDonorId")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        [Display(Name = "Project")]
        [Required(ErrorMessage = "The project name is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Donor")]
        [Required(ErrorMessage = "The Donor is a mandatory field")]
        public Guid donorId { get; set; }

        public virtual Donor Donors { get; set; }

        public virtual Project Project { get; set; }
    }
}