using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModIndicator.Models
{
    public class ProjectIndicatorTarget
    {
        
        public Guid projectIndicatorTargetId { get; set; }
        
        [Display(Name="Indicator")]
        public Guid indicatorId { get; set; }
        
        [Display(Name="Start Date")]
        [Required(ErrorMessage="The start date is a mandatory field")]
        public DateTime startDate { get; set; }

        [Display(Name="End Date")]
        [Required(ErrorMessage="End Date is a mandatory field")]
        public DateTime endDate { get; set; }

        [Display(Name="Projected Value")]
        [Required(ErrorMessage="Projected Value is a mandatory field")]
        public int TargetValue { get; set; }

        [Display(Name="Is this target still in use(Check if true)?")]
        public bool targetActive { get; set; }

        public virtual Indicator Indicators { get; set; }
    }
}