using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModBusinessPlan.Models
{
    public class KeyInterventionArea
    {
        public Guid keyInterventionAreaId { get; set; }
        [Display(Name="Key Result Area")]
        [Required(ErrorMessage="Key Result Area is a mandatory Field")]
        public Guid focusAreaId { get; set; }

        [Display(Name ="Intervention Area Code")]
        public String keyInterventionCode { get; set; }

        [Display(Name="Key Intervention Area")]
        [Required(ErrorMessage="Key Intervention Area is a mandatory field")]
        public String keyInterventionAreaName { get; set; }

        public virtual FocusArea FocusAreas { get; set; }
    }
}