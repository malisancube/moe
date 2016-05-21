namespace Aims.Web.Areas.ModMonitoring.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectEvaluation : IEntity
    {
        [Key]
        [Column("projectEvaluationId")]
        public Guid Id { get; set; }

        [Display(Name = "Project Title")]
        [Required(ErrorMessage = "Project Title is a mandatory field")]
        public Guid projectId { get; set; }


        [Display(Name = "Title of Evaluation")]
        [Required(ErrorMessage = "Title of the Evaluation is a mandatory field")]
        public String EvaluationTitle { get; set; }

        [Display(Name = "Description of the Evaluation")]
        [Required(ErrorMessage = "Description of the evaluation is a mandatory field")]
        public String EvaluationDescription { get; set; }

        [Display(Name = "Evaluation Type")]
        [Required(ErrorMessage = "Evaluation Type is a mandatory field")]
        public Guid evaluationTypeId { get; set; }

        [Display(Name = "Evaluation Start Date")]
        [Required(ErrorMessage = "Evaluation Start Date is a mandatory field")]
        public DateTime evaluationStartDate { get; set; }

        [Display(Name = "Evaluation end Date")]
        [Required(ErrorMessage = "Evaluation End Date is a mandatory field")]
        public DateTime evaluationEndDate { get; set; }

        [Display(Name = "Is the Evaluation Done?")]
        public bool accomplished { get; set; }

        public virtual EvaluationType EvaluationTypes { get; set; }
    }
}