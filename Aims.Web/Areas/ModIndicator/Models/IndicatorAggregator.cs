using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;

namespace Aims.Areas.ModIndicator.Models
{
    public class IndicatorAggregator
    {
        private AimsDataContext db = new AimsDataContext();

        [Key]
        public Guid indicatorAggregatorId { get; set; }

        [Display(Name = "Indicator")]
        [Required(ErrorMessage = "Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        [Display(Name = "Aggregator")]
        public Guid aggregatorId { get; set; }

        public virtual Aggregator Aggregators { get; set; }
        public virtual Indicator Indicators { get; set; }
    }
}