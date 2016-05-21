using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModMonitoring.Models.IndicatorReports;
using System.ComponentModel.DataAnnotations;
using Aims.Models;
using Aims.Areas.ModMonitoring.Models.Targets;

namespace Aims.Areas.ModMonitoring.Models.ProjectReportTool
{
    public class ProjectIndicatorReportTemplate
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        public Guid projectIndicatorReportTemplateId { get; set; }
        [Display(Name="Project Title")]
        [Required(ErrorMessage="Project Name is Required")]
        public Guid projectId { get; set; }
        [Display(Name = "Indicator Report Template")]
        [Required(ErrorMessage = "Indicator Report Template Name is Required")]
        public Guid indicatorReportTemplateId { get; set; }

        public IEnumerable<ProjectIndicatorReportTemplate> indicatorList { get; set; }
        public List<IndicatorReportTemplate> indicatorReportTemplateList = new List<IndicatorReportTemplate>();
        public IEnumerable<IndicatorReportTemplate> templatelist 
        { 
            get 
            {
                var templates = db.IndicatorReportTemplates.Where(irt => irt.published == true);
 

                return templates.ToList();
            } 
        }

        public IEnumerable<ProjectIndicatorReportTemplate> getIndicatorsByProjectId(Guid projectId)
        {
            indicatorList = (from pirt in db.ProjectIndicatorReportTemplates where pirt.projectId.Equals(projectId) select pirt).ToList();
            return indicatorList;
        }
        public List<IndicatorReportTemplate> getIndicatorReportTemplates(Guid projectId)
        {
            indicatorReportTemplateList = db.ProjectIndicatorReportTemplates.Where(p => p.projectId == projectId).Select(p => p.IndicatorReportTemplates).ToList();
           // indicatorReportTemplateList.AddRange(pirt2.Distinct());
            return indicatorReportTemplateList;
        }

        public virtual IndicatorReportTemplate IndicatorReportTemplates { get; set; }
        public virtual Project Projects { get; set; }
        
    }
}