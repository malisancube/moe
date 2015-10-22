namespace Aims.Areas.ModBusinessPlan.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class KeyInterventionArea
    {
        public Guid keyInterventionAreaId { get; set; }

        [Display(Name = "Key Result Area")]
        [Required(ErrorMessage = "Key Result Area is a mandatory Field")]
        public Guid focusAreaId { get; set; }

        [Display(Name = "Key Intervention Area")]
        [Required(ErrorMessage = "Key Intervention Area is a mandatory field")]
        public String keyInterventionAreaName { get; set; }
    }
}