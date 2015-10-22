using System;
using System.Collections.Generic;
using System.Linq;
usingusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using ModProject.Models;
namespace Aims.Areas.ModIndicator.Models
{
    public class ProjectIndicator
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid projectIndicatorId { get; set; }

        [Display(Name = "Indicator")]
        [Required(ErrorMessage = "The indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        [Display(Name = "Indicator type")]
        [Required(ErrorMessage = "The indicator type is a mandatory field")]
        public Guid indicatorTypeId { get; set; }

        [Display(Name = "Project")]
        [Required(ErrorMessage = "The project is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Indicator Aggregator")]
        [Required(ErrorMessage = "Indicator Disaggregator is a required field")]
        public Guid aggregatorId { get; set; }


        public virtual Indicator Indicators { get; set; }
        public virtual IndicatorType IndicatorTypes { get; set; }
        public virtual Project Projects { get; set; }
        public virtual Aggregator Aggregators { get; set; }

    }
}