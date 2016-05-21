using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModBusinessPlan.Models
{
    public class BusinessPlanStatus
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid businessPlanstatusId { get; set; }

        [Display(Name="Business plan status Name")]
        [Required(ErrorMessage="The name of the business plan status is a required field")]
        public String statusName { get; set; }

        [Display(Name="Status Active(Check if Active)")]
        public bool statusActive { get; set; }
    }
}