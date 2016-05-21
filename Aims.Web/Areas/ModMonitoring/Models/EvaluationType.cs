namespace Aims.Web.Areas.ModMonitoring.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class EvaluationType : IEntity
    {
        [Key]
        [Column("evaluationTypeId")]
        public Guid Id { get; set; }

        [Display(Name = "Evaluation Type")]
        [Required(ErrorMessage = "Evaluation Type is a mandatory field")]
        public String evaluationTypeName { get; set; }
    }
}