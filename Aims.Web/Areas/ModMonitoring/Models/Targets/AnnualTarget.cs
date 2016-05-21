using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModMonitoring.Models.ProjectReportTool;
using Aims.Areas.ModMonitoring.Models.IndicatorReports;
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Areas.ModMonitoring.Models.Targets
{
    public class AnnualTarget
    {
        [Key]
        public Guid annualTargetId { get; set; }
       
        [Display(Name="Project Details")]
        public Guid projectIndicatorReportTemplateId { get; set; }


        [Display(Name = "Financial Year")]
        [Required(ErrorMessage = "Financial Year is a mandatory field")]
        public Guid fincancialYearId { get; set; }

        [Display(Name = "Mark this target as closed")]
        public bool targetClosed { get; set; }



        public  virtual ProjectIndicatorReportTemplate ProjectIndicatorReportTemplate { get; set; }
 
        public virtual FinancialYear FinancialYears { get; set; }
    }
}