using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Aims.Models;

namespace Aims.Areas.ModBusinessPlan.Models
{
    public class Objective
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        public Guid objectiveId { get; set; }

        [Display(Name = "Objective Code")]
        [Required(ErrorMessage = "Objective Code is a mandatory field")]
        public String objectiveCode { get; set; }

        [Display(Name = "Objective Name")]
        [Required(ErrorMessage = "Objective Name is a mandatory field")]
        public String objectiveName { get; set; }

        [Display(Name = "Objective Status(Check if objective is active)")]
        public bool objectiveStatus { get; set; }

        [Display(Name = "Focus Area")]
        [Required(ErrorMessage = "Focus Area is a mandatory field")]
        public String FocusAreaName { get; set; }


        public Guid focusAreaId { get; set; }

        public Guid setFocusAreaId()
        {
            focusAreaId = db.FocusAreas.Where(f => f.focusAreaName == FocusAreaName).First().focusAreaId;
            return focusAreaId;
        }

        public virtual FocusArea FocusAreas { get; set; }
    }
}