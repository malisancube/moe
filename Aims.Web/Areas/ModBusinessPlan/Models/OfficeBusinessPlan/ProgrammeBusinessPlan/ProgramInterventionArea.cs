using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModBusinessPlan.Models.OfficeBusinessPlan.ProgrammeBusinessPlan
{
    public class ProgramInterventionArea
    {
        public Guid programInterventionAreaId { get; set; }

        [Display(Name="Office Intervention Area")]
        [Required(ErrorMessage="Office Intervention Area is a mandatory field")]
        public Guid OfficeInterventionAreaId { get; set; }

        [Display(Name="Program-Specific Intervention Area")]
        public String programInterventionArea { get; set; }

        public virtual OfficeInterventionArea OfficeInterventionAreas { get; set; }
        
    }
}