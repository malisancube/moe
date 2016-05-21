using Aims.Areas.ModMonitoring.Models.ProjectReportTool;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Aims.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.IndicatorReports;

namespace Aims.Areas.ModMonitoring.Models.Targets
{
    
    public class Target
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        public Guid targetId { get; set; }

        [Display(Name="Target Description")]
        [Required(ErrorMessage="Target Description is a mandatory field")]
        public String targetDescription { get; set; }

        [Display(Name = "Project Indicator Report Template")]
        [Required(ErrorMessage = "Project Indicator Report Template is a mandatory field")]
        public Guid projectIndicatorReportTemplateId { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Start Date")]
        [Required(ErrorMessage = "The Start Date is a mandatory field")]
        public DateTime startDate { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "End Date")]
        [Required(ErrorMessage = "The End Date is a mandatory field")]
        public DateTime endDate { get; set; }

        [Display(Name = "Target Closed")]
        public bool targetClosed { get; set; }

        public virtual ProjectIndicatorReportTemplate ProjectIndicatorReportTemplates { get; set; }

       

    }
}