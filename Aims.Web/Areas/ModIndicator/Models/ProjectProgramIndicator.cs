namespace Aims.Areas.ModIndicator.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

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