using System;
using System.Collections.Generic;
using System.Linq;
usingusing System;
    using System.ComponentModel.DataAnnotations;amespace Aims.Areas.ModIndicator.Models
{
    public class AggregatorDisaggregator
    {
        public Guid aggregatorDisaggregatorId { get; set; }

        [Display(Name = "Aggregator")]
        [Required(ErrorMessage = "Aggregator is a required field")]
        public Guid aggregatorId { get; set; }

        [Display(Name = "Disaggregator")]
        [Required(ErrorMessage = "Disaggregator is a required field")]
        public Guid disaggregatorId { get; set; }

        public virtual Aggregator Aggregators { get; set; }
        public virtual Disaggregator Disaggregators { get; set; }
    }
}