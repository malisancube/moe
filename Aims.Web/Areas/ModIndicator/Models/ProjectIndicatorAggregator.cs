using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModIndicator.Models;

namespace Aims.Web.Areas.ModIndicator.Models
{
    public class ProjectIndicatorAggregator
    {
        [Key]
        public Guid projectIndicatorAggregatorId { get; set; }

        [Display(Name ="Project Indicator")]
        [Required(ErrorMessage ="Project Indicator is a mandatory field")]
        public Guid projectIndicatorId { get; set; }

        [Display(Name ="Aggregator")]
        [Required(ErrorMessage ="Aggregator is a mandatory field")]
        public Guid aggregatorId { get; set; }


        public virtual ProjectIndicator ProjectIndicators { get; set; }
        public virtual Aggregator Aggregators { get; set; }
    }
}