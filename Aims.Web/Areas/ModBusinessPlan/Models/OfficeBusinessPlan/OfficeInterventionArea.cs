namespace Aims.Areas.ModBusinessPlan.Models.OfficeBusinessPlan.ProgrammeBusinessPlan
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using CountryBusinessPlan;

    public class OfficeInterventionArea
    {
        public Guid officeInterventionAreaId { get; set; }

        [Display(Name = "Main Business Area Objective")]
        [Required(ErrorMessage = "Main Business Area Objective is a mandatory field")]
        public Guid officeStrategicObjectiveId { get; set; }

        [Display(Name = "Key Result Area")]
        [Required(ErrorMessage = "KeyResult Area is a mandatory field")]
        public Guid focusAreaId { get; set; }

        [Display(Name = "Office-Specific Key Result Area")]
        public String officeFocusArea { get; set; }

        public virtual OfficeStrategicOjective OfficeStrategicObjectives { get; set; }
        public virtual FocusArea FocusAreas { get; set; }
    }
}