using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Aims.Models;
using Aims.Areas.ModIndicator.Models;

namespace Aims.Areas.ModMonitoring.Models.Targets
{
    public class TargetIndicator
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        public Guid targetIndicatorId { get; set; }

        [Display(Name = "Indicator")]
        [Required(ErrorMessage = "Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        [Display(Name = "Target Description")]
        [Required(ErrorMessage = "Target Description is a mandatory field")]
        public Guid targetId { get; set; }

        public virtual Target Targets { get; set; }
        public virtual Indicator Indicators { get; set; }

      // // public List<IndicatorValue> IndicatorValues
      //  {
      //      get
      //      {
      ////          var iv = db.IndicatorValues.Where(i => i.targetIndicatorId == targetIndicatorId);
      //          return iv.ToList();
      //      }
      //  }
    }
}