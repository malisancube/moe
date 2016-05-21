
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.IndicatorReports;
using Aims.Areas.ModMonitoring.Models.ProjectReportTool;
using Aims.Areas.ModMonitoring.ViewModel;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModMonitoring.Models.Targets
{
    public class MonthlyTarget
    {
        [Key]
        public Guid monthlyTargetId { get; set; }

        [Display(Name = "Financial Year")]
        //[Required(ErrorMessage = "Financial Year is a mandatory field")]
        public Guid fincancialYearId { get; set; }
        
        [Display(Name="Project")]
        //[Required(ErrorMessage="Project is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name="Indicator")]
        [Required(ErrorMessage="Indicator is a mandatory field")]
        public Guid indicatorId { get; set; } 
        
        
        [Display(Name = "October")]
        public int? October { get; set; }

        [Display(Name = "November")]
        public int? November { get; set; }

        [Display(Name = "December")]
        public int? December { get; set; }

        [Display(Name = "January")]
        public int? January { get; set; }

        [Display(Name = "February")]
        public int? February { get; set; }

        [Display(Name = "March")]
        public int? March { get; set; }

        [Display(Name = "April")]
        public int? April { get; set; }

        [Display(Name = "May")]
        public int? May { get; set; }

        [Display(Name = "June")]
        public int? June { get; set; }

        [Display(Name = "July")]
        public int? July { get; set; }

        [Display(Name = "August")]
        public int? August { get; set; }

        [Display(Name = "September")]
        public int? September { get; set; }

        [Display(Name = "Mark this target as closed")]
        public bool targetClosed { get; set; }
              
        public virtual FinancialYear FinancialYears { get; set; }

        public virtual Project Projects { get; set; }

        public virtual List<Indicator> Indicators { get; set; }

        
    }
}