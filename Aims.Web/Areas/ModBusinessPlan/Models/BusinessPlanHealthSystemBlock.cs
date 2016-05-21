using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;


namespace Aims.Areas.ModBusinessPlan.Models
{
    public class BusinessPlanHealthSystemBlock
    {
        private AimsDataContext db = new AimsDataContext();

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid businessPlanHealthSystemBlockId { get; set; }
        
        [Display(Name="Business Plan")]
        [Required(ErrorMessage="Business Plan is a mandatory field")]
        public Guid businessPlanId { get; set; }

        [Display(Name = "Health System Block")]
        [Required(ErrorMessage = "Health system block is a mandatory field")]
        public String HealthSystemBlockName { get; set; }

        [Display(Name = "Health System Block")]
        public Guid healthSystemBlockId { get; set; }
        public Guid setHSB()
        {
            healthSystemBlockId = db.HealthSystemBlocks.Where(h => h.healthSystemBlockName == HealthSystemBlockName).First().healthSystemBlockId;
            return healthSystemBlockId;
        }
        public virtual BusinessPlan BusinessPlans { get; set; }
        public virtual HealthSystemBlock HealthSystemBlocks { get; set; }

    }
}