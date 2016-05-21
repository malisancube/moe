using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModIndicator.Models;

namespace Aims.Areas.ModMonitoring.Models.MonitoringTools
{
    public class ProjectOutputMonitoringToolByMonth
    {
        [Key]
        public Guid outputmonitoringToolId { get; set; }
        [Display(Name="Project")]
        [Required(ErrorMessage="Project Title is a mandatory field")]
        public Guid projectId { get; set; }
        [Display(Name="Output indicator")]
        [Required(ErrorMessage="The Output indicator is a mandatory field")]
        public Guid indicatorId { get; set; }
        [Display(Name="First Month target")]
        public int month1Target { get; set; }
        public int month1Actual { get; set; }
        public int month2Target { get; set; }
        public int month2Actual { get; set; }
        public int month3Target { get; set; }
        public int month3Actual { get; set; }
        public int month4Target { get; set; }
        public int month4Actual { get; set; }
        public int month5Target { get; set; }
        public int month5Actual { get; set; }
        public int month6Target { get; set; }
        public int month6Actual { get; set; }
        public int month7Target { get; set; }
        public int month7Actual { get; set; }
        public int month8Target { get; set; }
        public int month8Actual { get; set; }
        public int month9Target { get; set; }
        public int month9Actual { get; set; }
        public int month10Target { get; set; }
        public int month10Actual { get; set; }
        public int month11Target { get; set; }
        public int month11Actual { get; set; }
        public int month12Target { get; set; }
        public int month12Actual { get; set; }

        public virtual Project Projects { get; set; }
    }
}