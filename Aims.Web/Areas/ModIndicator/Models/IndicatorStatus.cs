using System;
using System.Collections.Generic;
using System.Linq;
usingusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;espace Aims.Areas.ModIndicator.Models
{
    public class IndicatorStatus
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid indicatorStatusId { get; set; }

        [Display(Name = "Indicator Status Name")]
        [Required(ErrorMessage = "The indicator Status name is a required field")]
        public String indicatorStatusName { get; set; }

        public bool indicatorStatusActive { get; set; }

    }
}