using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModMonitoring.Models
{
    public class ResultFrameworkOutput
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid resultFrameworkOutputId { get; set; }

        [Display(Name = "Short term Outcome")]
        [Required(ErrorMessage = "Short term Outcome is a required field")]
        public Guid resultFrameworkShortTermOutcomeId { get; set; }

        [Display(Name = "Output ")]
        [Required(ErrorMessage = "Output is a mandatory field")]
        public String output { get; set; }

        public virtual ResultsFrameworkShortTermOutcome ResultsFrameworkShortTermOutcomes { get; set; }
    }
}