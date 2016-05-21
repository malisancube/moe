using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Models;

namespace Aims.Areas.ModIndicator.Models
{
    public class AggregatorDisaggregator:IEntity
    {
        [Key]
        [Column("aggregatorDisaggregatorId")]
        public Guid Id { get; set; }

        [Display(Name = "Aggregator")]
        [Required(ErrorMessage = "Aggregator is a required field")]
        public Guid aggregatorId { get; set; }

        [Display(Name = "Disaggregator")]
        [Required(ErrorMessage = "Disaggregator is a required field")]
        public Guid disaggregatorId { get; set; }

        [Display(Name ="Disaggregator2")]
        public Guid disaggregator2 { get; set; }

        [Display(Name ="Order of appearance")]
        public int order { get; set; }
        public virtual Aggregator Aggregators { get; set; }
        public virtual Disaggregator Disaggregators { get; set; }
    }
}