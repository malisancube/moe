namespace Aims.Areas.ModIndicator.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using ModAmrefOffice.Models;

    public class OfficeProgramIndicator
    {
        public Guid officeProgramIndicatorId { get; set; }

        [Display(Name = "Program")]
        [Required(ErrorMessage = "Program is a mandatory field")]
        public Guid officeProgramId { get; set; }

        [Display(Name = "Indicator")]
        [Required(ErrorMessage = "Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        public virtual OfficeProgram OfficePrograms { get; set; }
        public virtual Indicator Indicators { get; set; }
    }
}