using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModProject.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Models;

namespace Aims.Areas.ModIndicator.Models
{
    public class ProjectIndicator : IEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Key]
        [Column("projectIndicatorId")]
        public Guid Id { get; set; }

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
        public Guid? aggregatorId { get; set; }

        [Display(Name = "First Disaggregator")]
        public Guid? disaggregator1 { get; set; }

        [Display(Name = "Second Disaggregator")]
        public Guid? disaggregator2 { get; set; }

        public bool cumulative { get; set; }

        public bool reducing { get; set; }

        //Sub-indicator to be captured if the indicator is a sub-indicator in IndicatorSubIndicator class.

        public virtual Indicator Indicators { get; set; }
        public virtual IndicatorType IndicatorTypes { get; set; }
        public virtual Project Projects { get; set; }
        public virtual Aggregator Aggregators { get; set; }

        public virtual Disaggregator firstDisaggregator { get; set; }
        public virtual Disaggregator secondDisaggregator { get; set; }

    }
}