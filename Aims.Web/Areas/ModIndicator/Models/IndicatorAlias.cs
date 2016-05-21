using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModIndicator.Models
{
    public class IndicatorAlias
    {
        public Guid indicatorAliasId { get; set; }

        [Display(Name = "Indicator")]
        [Required(ErrorMessage = "The name of the indicator is a mandatory field")]
        public String indicatorName { get; set; }

        [Display(Name = "Description")]
        [Required(ErrorMessage = "Indicator description is a mandatory field")]
        public String indicatorDescription { get; set; }

        [Display(Name = "Parent indicator")]
        [Required(ErrorMessage = "Parent indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        public virtual Indicator Indicators { get; set; }
    }
}