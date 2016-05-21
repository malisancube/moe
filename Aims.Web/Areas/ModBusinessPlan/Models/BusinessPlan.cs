using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Aims.Areas.ModBusinessPlan.Models
{
    public class BusinessPlan
    {   
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid businessPlanId { get; set; }

        [Display(Name="Business Plan Name")]
        [Required(ErrorMessage="The business plan name is a mandatory field")]
        public String businessPlanName { get; set; }

        [Display(Name="Business plan Start Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessage="The plan start date is a mandatory field")]
        public DateTime startDate { get; set; }

        [Display(Name = "Business plan End Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessage = "The plan End date is a mandatory field")]
        public DateTime endDate { get; set; }

        [Display(Name="Business Plan Status")]
        [Required(ErrorMessage="The status of the business plan is a mandatory field")]
        public Guid businessPlanStatusId { get; set; }

        [Display(Name ="Is businessPlan Closed?")]
        public bool closed { get; set; }
        public virtual BusinessPlanStatus BusinessPlanStatuses { get; set; }
    }
}