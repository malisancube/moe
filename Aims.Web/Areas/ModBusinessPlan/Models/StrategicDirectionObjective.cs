using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModBusinessPlan.Models
{
    public class StrategicDirectionObjective
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid strategicDirectionObjectiveId { get; set; }

        [Display(Name ="Main Business Area")]
        [Required(ErrorMessage ="Main Business Area is a mandatory field")]
        public Guid businessPlanStrategicDirectionId { get; set; }

        [Display(Name ="Strategic Objective")]
        [Required(ErrorMessage ="Strategic Objective is a mandatory field")]
        public String strategicDirectionObjective { get; set; }

        [Display(Name ="Strategic Objective Code")]
        public String objectiveCode { get; set; }
        public virtual BusinessPlanStrategicDirection BusinessPlanStrategicDirections { get; set; }

    }
}