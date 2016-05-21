using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.IndicatorReports;
using Aims.Areas.ModMonitoring.Models.ProjectReportTool;

namespace Aims.Areas.ModMonitoring.Models.Targets
{
    public class WeeklyTarget
    {
        [Key]
        public Guid weeklyTargetId { get; set; }
        [Display(Name="Project Detail")]
        public Guid projectIndicatorReportTemplateId { get; set; }

        [Display(Name = "From(Date)")]
        [Required(ErrorMessage = "The commencement date is a mandatory field")]
        public DateTime dateFrom { get; set; }

        [Display(Name = "To(Date)")]
        [Required(ErrorMessage = "The end date is a mandatory field")]
        public DateTime dateTo { get; set; }

        [Display(Name="Mark this target as closed")]
        public bool targetClosed { get; set; }


        public virtual ProjectIndicatorReportTemplate ProjectIndicatorReportTemplate { get; set; }

        
    }
}