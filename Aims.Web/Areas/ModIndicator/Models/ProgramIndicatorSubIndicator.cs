using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModIndicator.Models;

namespace Aims.Web.Areas.ModIndicator.Models
{
    public class ProgramIndicatorSubIndicator
    {
        [Key]
        [Column("programIndicatorSubIndicatorId")]
        public Guid Id { get; set; }

       
        [Display(Name ="Program Indicator")]
        [Required(ErrorMessage ="Program Indicator is a mandatory field")]
        public Guid programMonitoringIndicatorId { get; set; }

        [Display(Name ="Sub Indicator")]
        [Required(ErrorMessage ="Sub indicator is a mandatory field")]
        public Guid indicatorId { get; set; }


        public virtual ProgramMonitoringIndicator ProgramMonitoringIndicators { get; set; }

        public virtual Indicator SubIndicators { get; set; }
    }
}
