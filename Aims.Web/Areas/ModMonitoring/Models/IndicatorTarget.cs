using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Areas.ModMonitoring.Models.APDIndicatorReport
{
    public class IndicatorTarget
    {
        [Display(Name="Indicator Target Id")]
        public Guid indicatorTargetId { get; set; }

        [Display(Name = "Project Title")]
        [Required(ErrorMessage = "project Title is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Indicator Name")]
        [Required(ErrorMessage = "Indicator name is a mandatory field")]
        public string indicator { get; set; }

        [Display(Name = "Financial Year")]
        [Required(ErrorMessage = "Financial year is a manadatory field")]
        public String financialYearId { get; set; }

        [Display(Name = "Quarter")]
        [Required(ErrorMessage = "Quarter is a mandatory field")]
        public int quarter { get; set; }

        [Display(Name = "Men")]
        public float men { get; set; }

        [Display(Name = "Women")]
        public float women { get; set; }

        [Display(Name = "Boys")]
        public float boys { get; set; }

        [Display(Name = "Girls")]
        public float girls { get; set; }

        [Display(Name = "Other")]
        public float other { get; set; }

        [Display(Name = "Type of Measure")]
        [Required(ErrorMessage = "Type of measure is a mandatory field")]
        public string typeOfMeasure { get; set; }


        public virtual Project Projects { get; set; }
     

    }
}