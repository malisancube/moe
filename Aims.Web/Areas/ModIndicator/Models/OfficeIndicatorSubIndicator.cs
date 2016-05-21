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
  public  class OfficeIndicatorSubIndicator
    {
        [Key]
        [Column("officeIndicatorSubIndicatorId")]
        public Guid Id { get; set; }

       
        [Display(Name ="Key Indicator")]
        [Required(ErrorMessage ="Key Indicator is a mandatory field")]
        public Guid officeMonitoringIndicatorId { get; set; }

        [Display(Name ="Sub-Indicator")]
        [Required(ErrorMessage ="Sub-Indicator is a mandatory field")]
        public Guid subIndicatorId { get; set; }


       public virtual OfficeMonitoringIndicator  OfficeMonitoringIndicators { get; set; }
        public virtual List<Indicator> SubIndicators { get; set; }
    }
}
