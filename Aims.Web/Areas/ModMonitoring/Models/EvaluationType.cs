using Aims.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;


namespace Aims.Web.Areas.ModMonitoring.Models
{
    public class EvaluationType
    {
        [Key]
        [Column("evaluationTypeId")]
        public Guid   id { get; set; }

        [Display(Name ="Evaluation Type")]
        [Required(ErrorMessage ="Evaluation Type is a mandatory field")]
        public String evaluationTypeName { get; set; }

    }
}