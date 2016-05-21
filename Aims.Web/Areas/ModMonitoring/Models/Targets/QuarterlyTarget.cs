using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.IndicatorReports;
using Aims.Areas.ModMonitoring.Models.ProjectReportTool;

namespace Aims.Areas.ModMonitoring.Models.Targets
{
    public class QuarterlyTarget
    {
        [Key]
        public Guid quarterlyTargetId { get; set; }
        [Display(Name = "Project Detail")]
        public Guid projectIndicatorReportTemplateId { get; set; }



        [Display(Name = "Financial Year")]
        [Required(ErrorMessage = "Financial Year is a mandatory field")]
        public Guid fincancialYearId { get; set; }

       

        [Display(Name = "Quarter")]
        [Required(ErrorMessage = "Quarter is a mandatory field")]
        public int quarter { get; set; }

        [Display(Name = "Mark this target as closed")]
        public bool targetClosed { get; set; }


        public virtual FinancialYear FinancialYears { get; set; }
        public virtual ProjectIndicatorReportTemplate ProjectIndicatorReportTemplate { get; set; }


       
    }
}