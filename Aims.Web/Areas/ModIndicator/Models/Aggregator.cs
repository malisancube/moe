using System;
using System.Collections.Generic;
using System.Linq;
usingusing System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using Aims.Models;    {
      private  AimsDataContext db = new AimsDataContext();
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid aggregatorId { get; set; }

        [Display(Name = "Aggregator")]
        [Required(ErrorMessage = "Aggregator is a mandatory field")]
        public String aggregatorDescription { get; set; }

        [Display(Name="Aggregator Status")]
        public bool aggregatorStatus { get; set; }

        public virtual IList<Disaggregator> Disaggregators { get; set; }


        public IList<Disaggregator> getDisaggregators()
        {
            Disaggregators = db.Disaggregators.ToList();
            return Disaggregators;
        }
    }

}