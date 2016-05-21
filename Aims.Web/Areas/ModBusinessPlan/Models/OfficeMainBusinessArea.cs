using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModBusinessPlan.Models.CountryBusinessPlan
{
    public class OfficeMainBusinessArea
    {
        public Guid officeMainBusinessAreaId { get; set; }

        [Display(Name="Office Business Plan")]
        [Required(ErrorMessage="Office Business plan is a mandatory field")]
        public Guid officeBusinessPlanId { get; set; }
        
        
        [Display(Name="Main Business Area")]
        [Required(ErrorMessage="Main Business Area is a mandatory field")]
        public Guid strategicDirectionId { get; set; }
        

        [Display(Name="Office specific Business Area")]
        public String officeMainBusinessArea { get; set; }

        [Display(Name="Status")]
        public bool status { get; set; }

   //  public virtual OfficeBusinessPlan OfficeBusinessPlans { get; set; }
    }
}