using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModBusinessPlan.Models.CountryBusinessPlan;

namespace Aims.Areas.ModBusinessPlan.Models.OfficeBusinessPlan.ProgrammeBusinessPlan
{
    public class OfficeInterventionArea
    {
        public Guid officeInterventionAreaId { get; set; }

        [Display(Name="Main Business Area Objective")]
        [Required(ErrorMessage="Main Business Area Objective is a mandatory field")]
        public Guid officeStrategicObjectiveId { get; set; }

        [Display(Name="Key Result Area")]
        [Required(ErrorMessage="KeyResult Area is a mandatory field")]
        public Guid  focusAreaId { get; set; }

        [Display(Name="Office-Specific Key Result Area")]
        public String officeFocusArea { get; set; }

        public virtual OfficeStrategicOjective OfficeStrategicObjectives { get; set; }
        public virtual FocusArea FocusAreas { get; set; }
    }
}