using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Web.Areas.ModBusinessPlan.Models
{
    public class BusinessPlanKeyIntervention
    {
        [Key]
        public Guid businessPlanKeyInterventionId { get; set; }

        [Display(Name = "BusinessPlan Key Result")]
        [Required(ErrorMessage = "BusinessPlan Key Result is a mandatory field")]
        public Guid businessPlanKeyResultId { get; set; }

        [Display(Name = "Key Intervention is a mandatory field")]
        [Required(ErrorMessage = "Key intervention is a mandatory field")]
        public String keyIntervention { get; set; }

        [Display(Name = "Key Intervention Code")]
        public String keyInterventionCode { get; set; }

        public virtual BusinessPlanKeyResult BusinessPlanKeyResults { get; set; }
    }
}