using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Aims.Web.Areas.ModBusinessPlan.Models
{
    public class OfficeBusinessPlan
    {
        public Guid officeBusinessPlanId { get; set; }

        [Display(Name = "Global Business Plan")]
        [Required(ErrorMessage = "Global Business Plan is a mandatory Field")]
        public Guid businessPlanId { get; set; }

        [Display(Name = "Country Business Plan Name")]
        [Required(ErrorMessage = "Country Business plan Name is a mandatory field")]
        public String officeBusinessPlanName { get; set; }

        [Display(Name = "Start Date")]
        [Required(ErrorMessage = "Start Date is a mandatory field")]
        public DateTime startDate { get; set; }

        [Display(Name = "End Date")]
        [Required(ErrorMessage = "End date is a mandatory field")]
        public DateTime endDate { get; set; }

        [Display(Name = "Country business Plan Status")]
        public bool businessPlanstatus { get; set; }
    }
}