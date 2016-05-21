using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModIndicator.Models;

namespace Aims.Web.Areas.ModIndicator.Models
{
public    class ProgramMonitoringIndicator
    {
        [Key]
        [Column("programMonitoringIndicatorId")]
        public Guid Id { get; set; }

        [Display(Name ="Office Program")]
        [Required(ErrorMessage ="Office Program is a required field")]
        public Guid officeProgramId { get; set; }

        [Display(Name ="Indicator")]
        [Required(ErrorMessage ="Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        [Display(Name ="Is this indicator being Actively Monitored?")]
        public bool active { get; set; }

        public virtual OfficeProgram OfficePrograms{ get; set; }

        public virtual Indicator Indicators { get; set; }
}
}
