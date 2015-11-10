using Aims.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModMonitoring.Models
{
    public class EvaluationResult
    {
        [Key]
        [Column("evaluationResultId")]
        public Guid id { get; set; }

        [Display(Name ="Evaluation Title")]
        [Required(ErrorMessage ="Evaluation Title is a mandatory field")]
        public Guid projectEvaluationId { get; set; }


        [Display(Name ="Summary of the Evaluation Result")]
        [Required(ErrorMessage ="Summary of Evaluation Result is a mandatory field")]
        public String resultSummary { get; set; }


        //Name of uploaded evaluation Report
        public String evaluationReport { get; set; }

        public virtual ProjectEvaluation ProjectEvaluations { get; set; }
    
    }
}