using System;
using System.Collections.Generic;
using System.Linq;
usingusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;pace Aims.Areas.ModIndicator.Models
{
    public class Disaggregator
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid disaggregatorId { get; set; }

        //[Display(Name = "Aggregator")]
        //[Required(ErrorMessage = "Aggregator is a mandatory field")]
        //public Guid aggregatorId { get; set; }

        [Display(Name = "Disaggregator")]
        [Required(ErrorMessage = "Disaggregator Description is a mandatory field")]
        public String disaggregatorDescription { get; set; }

        //public virtual Aggregator Aggregators { get; set; }
    }
}