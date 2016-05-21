using Aims.Areas.ModBusinessPlan.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModBusinessPlan.Models
{
    public class BusinessPlanKeyResult
    {
        [Key]

        public Guid businessPlanKeyResultId { get; set; }
        [Display(Name ="Strategic Objective")]
        [Required(ErrorMessage ="Strategic Objective is a mandatory field")]
        public Guid strategicDirectionObjectiveId { get; set; }

        [Display(Name = "Key Result")]
        [Required(ErrorMessage = "Key Result is a mandatory fiel")]
        public String keyResult { get; set; }

        [Display(Name = "Key Result Code")]
        public String keyResultCode { get; set; }

        public virtual StrategicDirectionObjective StrategicDirectionObjectives { get; set; }
    }
}