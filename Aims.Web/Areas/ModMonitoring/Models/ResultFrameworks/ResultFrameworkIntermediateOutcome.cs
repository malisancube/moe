using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModMonitoring.Models
{
    public class ResultFrameworkIntermediateOutcome
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid resultFrameworkIntermediateOutcomeId { get; set; }
        
        [Display(Name="Impact")]
        [Required(ErrorMessage="Impact is a required field")]
        public Guid resultFrameworkImpactId { get; set; }

        [Display(Name="Intermediate Outcome")]
        [Required(ErrorMessage="Intermediate outcome is a mandatory field")]
        public String intermediateOutcome { get; set; }

        public virtual ResultsFrameworkImpact ResultsFrameworkImpacts { get; set; }
    }
}