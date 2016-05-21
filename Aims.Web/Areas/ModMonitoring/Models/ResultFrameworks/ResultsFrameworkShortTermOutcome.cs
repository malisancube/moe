using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModMonitoring.Models
{
    public class ResultsFrameworkShortTermOutcome
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid resultsFrameworkShortTermOutcomeId { get; set; }

        [Display(Name = "Intermediate Outcome")]
        [Required(ErrorMessage = "Intermediate outcome is a required field")]
        public Guid resultFrameworkIntermediateOutcomeId { get; set; }

        [Display(Name = "Short Term Outcome")]
        [Required(ErrorMessage = "Short term outcome is a mandatory field")]
        public String shortTermOutcome { get; set; }

        public virtual ResultFrameworkIntermediateOutcome   ResultsFrameworkIntermediateOutcomes { get; set; }
    }
}