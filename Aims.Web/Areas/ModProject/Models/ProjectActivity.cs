namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectActivity 
    {
        [Key]
        [Column("projectActivityId")]
        public Guid Id { get; set; }

        [Display(Name = "Project Title")]
        [Required(ErrorMessage = "Project Title is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name ="Person Responsible")]
        [Required(ErrorMessage ="Person Responsible is a mandatory field")]
        public Guid personId { get; set; }

        [Display(Name = "Activity")]
        [Required(ErrorMessage = "Activity is a mandatory field")]
        public String activity { get; set; }

        [Display(Name = "Expected Completion Date")]
        [Required(ErrorMessage = "Expected Completion Date is a mandatory field")]
        public DateTime expectedCompletionDate { get; set; }

        [Display(Name ="Percentage Complete")]
        public int percentageComplete { get; set; }

        [Display(Name = "Actual Completion Date")]
        public DateTime? actualCompletionDate { get; set; }

        [Display(Name = "Comments")]
        public String comments { get; set; }

        [Display(Name = "Is activity Closed?")]
        public bool done { get; set; }

        public virtual Project Projects { get; set; }
        public virtual Person Persons { get; set; }
    }
}