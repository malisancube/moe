namespace Aims.Areas.ModMonitoring.Models.Targets
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using ModBusinessPlan.Models;
    using ProjectReportTool;

    public class AnnualTarget
    {
        [Key]
        public Guid annualTargetId { get; set; }

        [Display(Name = "Project Details")]
        public Guid projectIndicatorReportTemplateId { get; set; }


        [Display(Name = "Financial Year")]
        [Required(ErrorMessage = "Financial Year is a mandatory field")]
        public Guid fincancialYearId { get; set; }

        [Display(Name = "Mark this target as closed")]
        public bool targetClosed { get; set; }


        public virtual ProjectIndicatorReportTemplate ProjectIndicatorReportTemplate { get; set; }

        public virtual FinancialYear FinancialYears { get; set; }
    }
}