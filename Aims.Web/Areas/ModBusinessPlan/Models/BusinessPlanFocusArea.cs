using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;

namespace Aims.Areas.ModBusinessPlan.Models
{
    public class BusinessPlanFocusArea
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        public Guid businessPlanFocusAreaId { get; set; }

        [Display(Name="Business Plan")]
        [Required(ErrorMessage="Business Plan is a mandatory field")]
        public Guid businessPlanId { get; set; }

        [Display(Name = "Focus Area")]
        [Required(ErrorMessage = "Focus Area is a mandatory field")]
        public String FocusAreaName { get; set; }

       
        public Guid focusAreaId { get; set; }

        public Guid setFocusAreaId()
        {
            focusAreaId = db.FocusAreas.Where(f => f.focusAreaName == FocusAreaName).First().focusAreaId;
            return focusAreaId;
        }
        public IEnumerable<BusinessPlanObjective> objectiveList
        {
            get
            {
                var ob = db.BusinessPlanObjectives.Where(o=>o.Objectives.focusAreaId==focusAreaId);
                return ob;
            }
        }
        
        public virtual BusinessPlan BusinessPlans { get; set; }
        public virtual FocusArea FocusAreas { get; set; }
    }
}