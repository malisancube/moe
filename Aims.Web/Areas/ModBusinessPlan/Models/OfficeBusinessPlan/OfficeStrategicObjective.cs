namespace Aims.Areas.ModBusinessPlan.Models.CountryBusinessPlan
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class OfficeStrategicOjective
    {
        public Guid officeStrategicObjectiveId { get; set; }

        [Display(Name = "Office Business Plan")]
        [Required(ErrorMessage = "Office Business plan is a mandatory field")]
        public Guid officeMainBusinessAreaId { get; set; }

        [Display(Name = "Main Business Area Objective")]
        [Required(ErrorMessage = "Main Business Area Objective is a mandatory fields")]
        public Guid strategicDirectionObjectiveId { get; set; }

        [Display(Name = "Office Busines Area Objective")]
        [Required(ErrorMessage = "Office Business Area Objective is a mandatory field")]
        public String objectiveName { get; set; }

        public virtual OfficeMainBusinessArea OfficeMainBusinessAreas { get; set; }
        public virtual StrategicDirectionObjective StrategicDirectionObjectives { get; set; }
    }
}