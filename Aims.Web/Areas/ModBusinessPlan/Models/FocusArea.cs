using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;           

namespace Aims.Areas.ModBusinessPlan.Models
{
    public class FocusArea
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        public Guid focusAreaId { get; set; }
       
        [Display(Name = "Key Result Area")]
        [Required(ErrorMessage = "Key Result Area Name is a mandatory field")]
        public String focusAreaName { get; set; }
        
        [Display(Name = "Key Result Area Status(Check if active)")]
        public bool focusAreaStatus { get; set; }
        
        [Display(Name ="Key Result Area Code")]
        [Required(ErrorMessage ="Key Result Area Code is a mandatory field")]
        public String focusAreaCode { get; set; }

        [Display(Name = "Strategic Direction")]
        [Required(ErrorMessage="Strategic Direction is a mandatory field")]
        public Guid StrategicDirectionObjectiveId { get; set; }
       

        public virtual StrategicDirectionObjective StrategicDirectionObjetives { get; set; }

      


    }
}