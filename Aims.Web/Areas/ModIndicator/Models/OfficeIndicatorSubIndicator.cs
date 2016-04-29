using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModAmrefOffice.Models;

namespace Aims.Web.Areas.ModIndicator.Models
{
  public  class OfficeIndicatorSubIndicator
    {
        [Key]
        [Column("officeIndicatorSubIndicatorId")]
        public Guid Id { get; set; }

        [Display(Name ="Amref Office")]
        [Required(ErrorMessage ="Amref Office is a mandatory field")]
        public Guid amrefOfficeId { get; set; }

        [Display(Name ="Key Indicator")]
        [Required(ErrorMessage ="Key Indicator is a mandatory field")]
        public Guid indicatorSubIndicatorId { get; set; }

        public virtual AmrefOffice AmrefOffices { get; set; }
        public virtual IndicatorSubIndicator IndicatorSubIndicators { get; set; }
    }
}
