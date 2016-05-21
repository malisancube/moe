using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;

namespace Aims.Areas.ModBusinessPlan.Models
{
    public class BusinessPlanObjective
    {
        private AimsDataContext db = new AimsDataContext();

        [Key]
        public Guid businessPlanObjectiveId { get; set; }

        [Display(Name = "Business Plan")]
        [Required(ErrorMessage = "Business Plan is a mandatory field")]
        public Guid businessPlanId { get; set; }

        [Display(Name="Objective Name")]
        [Required(ErrorMessage = "Objective Name is a mandatory field")]
        public String ObjectiveName { get; set; }

        [Display(Name = "Objective Name")]
        public Guid objectiveId {get;set;}
        public Guid setObjectiveId()
        {
            objectiveId=db.Objectives.Where(o => o.objectiveName == ObjectiveName).First().objectiveId;
            return objectiveId;
        }
        
        public virtual BusinessPlan BusinessPlans { get; set; }
        public virtual Objective Objectives { get; set; }
    }
}