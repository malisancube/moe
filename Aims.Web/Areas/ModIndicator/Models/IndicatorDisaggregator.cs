using System;
using System.Collections.Generic;
using System.Linq;
usingusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models; Aims.Areas.ModIndicator.Models
{
    public class IndicatorDisaggregator
    {
        private AimsDataContext db = new AimsDataContext();

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid indicatorDisaggregatorId { get; set; }

        [Display(Name="Indicator Name")]
        [Required(ErrorMessage="Indicator Name is a mandatory field")]
        public Guid indicatorId { get; set; }
   
        public Guid disaggregatorId { get; set; }  

        public virtual Indicator Indicators { get; set; }
        public virtual Disaggregator Disaggregators { get; set; }

      
    }
}