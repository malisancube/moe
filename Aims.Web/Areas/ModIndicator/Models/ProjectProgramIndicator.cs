using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


namespace Aims.Areas.ModIndicator.Models
{
    public class ProjectProgramIndicator
    {
        public Guid projectProgramIndicatorId { get; set; }

        [Display(Name = "Program indicator")]
        [Required(ErrorMessage = "Program indicator is a mandatory field")]
        public Guid officeProgramIndicatorId { get; set; }

        [Display(Name = "Project Indicator")]
        public Guid indicatorId { get; set; }

        [Display(Name = "Is this indicator in use?")]
        public bool active { get; set; }
    }
}