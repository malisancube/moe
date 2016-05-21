using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
 
namespace Aims.Areas.ModIndicator.Models
{
    public class ProjectIndicatorActual
    {
        public Guid projectIndicatorActualId { get; set; }
        public Guid IndicatorId { get; set; }
        
        [Display(Name="Actual Value")]
        public int actualValue { get; set; }

        public virtual ProjectIndicatorTarget ProjectIndicatorTargets { get; set; }
    }
}