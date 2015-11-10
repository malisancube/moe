namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectSubRecepient : IEntity
    {
        [Key]
        [Column("projectSubRecepientId")]
        public Guid Id { get; set; }

        [Display(Name = "Project title")]
        [Required(ErrorMessage = "Project Title is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Sub Recepient")]
        [Required(ErrorMessage = "Sub Recepient Name is a mandatory field")]
        public String subRecepientName { get; set; }

        [Display(Name = "Amount Alloted")]
        [Required(ErrorMessage = "Amount Alloted is a mandatory field")]
        public int budgetAllocation { get; set; }

        [Display(Name = "Is the partnership active?")]
        public bool status { get; set; }

        public virtual Project Projects { get; set; }
    }

    public class ProjectCoRecepient : IEntity
    {
        [Key]
        public Guid Id { get; set; }

        public string Name { get; set; }

        public TypeOfRecepient TypeOfRecepient { get; set; }

        public double AmountReceived { get; set; }

        public string Currency { get; set; }

        [Display(Name = "Project title")]
        [Required(ErrorMessage = "Project Title is a mandatory field")]
        public Guid ProjectId { get; set; }

        public virtual Project Project { get; set; }
    }

    public enum TypeOfRecepient
    {
        SubRecepient
    }
}