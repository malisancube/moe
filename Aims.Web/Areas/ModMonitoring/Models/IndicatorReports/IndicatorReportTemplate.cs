using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModMonitoring.Models.ProjectReportTool;
using Aims.Models;

namespace Aims.Areas.ModMonitoring.Models.IndicatorReports
{
    public class IndicatorReportTemplate
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        public Guid indicatorReportTemplateId { get; set; }
        [Display(Name = "Template Name")]
        [Required(ErrorMessage = "Template name is a mandatory field")]
        public String indicatorReportTemplateName { get; set; }

        [Display(Name = "Reporting frequency")]
        [Required(ErrorMessage = "Reporting frequency is a mandatory field")]
        public String reportingFrequency { get; set; }

        [Display(Name = "Template Status")]
        public bool status { get; set; }

        [Display(Name = "Is this template Global?")]
        public bool global { get; set; }

        [Display(Name = "Published")]
        public bool published { get; set; }

        public IEnumerable<ProjectIndicatorReportTemplate> ProjectIndicatorReportTemplates
        {
            get
            {
                var pirt = db.ProjectIndicatorReportTemplates.Where(pi => pi.indicatorReportTemplateId == indicatorReportTemplateId);
                return pirt;

            }
        }
    }
}