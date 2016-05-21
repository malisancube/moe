using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModIndicator.Models
{
    public class IndicatorDisaggregator
    {
        private AimsDataContext db = new AimsDataContext();

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid indicatorDisaggregatorId { get; set; }

        [Display(Name = "Indicator Name")]
        [Required(ErrorMessage = "Indicator Name is a mandatory field")]
        public Guid indicatorId { get; set; }

        public Guid disaggregatorId { get; set; }

        public int order { get; set; }

        public virtual Indicator Indicators { get; set; }
        public virtual Disaggregator Disaggregators { get; set; }

      
    }
}