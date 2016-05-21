using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Web.Areas.ModProject.Models
{
    public class ProjectStrategicObjective
    {
        [Key]
        public Guid projectStrategicObjectiveId { get; set; }
        [Display(Name ="Project Title")]
        [Required(ErrorMessage ="Project Title is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name ="Strategic Objective")]
        [Required(ErrorMessage ="Strategic Objective is a mandatory field")]
        public Guid strategicDirectionObjectiveId { get; set; }


        public virtual Project projects { get; set; }
        public virtual StrategicDirectionObjective StrategicDirectionObjectives { get; set; }
    }
}