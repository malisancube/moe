using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModMonitoring.Models
{
    public class ResultsFrameworkImpact
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid resultsFrameworkImpactId { get; set; }

        [Display(Name="Results Framework")]
        [Required(ErrorMessage="Results Framework is a mandatory field")]
        public Guid resultsFrameworkId { get; set; }

        [Display(Name="Impact")]
        [Required(ErrorMessage="Impact is a required field")]
        public String impact { get; set; }

        public virtual ResultsFramework ResultsFrameworks { get; set; }
    }
}