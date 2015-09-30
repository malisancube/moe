using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModAmrefOffice.Models;

namespace Aims.Areas.ModIndicator.Models
{
    public class OfficeProgramIndicator
    {
        public Guid officeProgramIndicatorId { get; set; }

        [Display(Name = "Program")]
        [Required(ErrorMessage = "Program is a mandatory field")]
        public Guid officeProgramId { get; set; }

        [Display(Name = "Indicator")]
        [Required(ErrorMessage = "Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        public virtual OfficeProgram OfficePrograms  { get; set; }
        public virtual Indicator Indicators { get; set; }
    }
}